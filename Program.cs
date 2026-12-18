using Evaluaciones.Components;
using System.Security.Claims;
using Evaluaciones.Models;
using Evaluaciones.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddProvider(new Evaluaciones.Services.ArchivoErroresProvider(Path.Combine(builder.Environment.ContentRootPath, "App_Data", "logs")));

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(o =>
        o.DisconnectedCircuitRetentionPeriod = TimeSpan.FromMinutes(builder.Configuration.GetValue("Circuito:RetencionMinutos", 30)))
    .AddHubOptions(o =>
    {
        o.KeepAliveInterval = TimeSpan.FromSeconds(15);
        o.ClientTimeoutInterval = TimeSpan.FromMinutes(2);   // tolera pestañas congeladas o PC en suspensión
    });

builder.Services.AddDbContextFactory<Evaluaciones.Data.AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Evaluaciones")));
builder.Services.AddSingleton<Evaluaciones.Services.IColaboradorProvider, Evaluaciones.Services.JsonColaboradorProvider>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.Cookie.Name = ".Evaluaciones.Sesion";
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Lax;
        o.LoginPath = "/login";
        o.AccessDeniedPath = "/";
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
        o.SlidingExpiration = true;
        if (builder.Configuration.GetValue("Seguridad:ForzarHttps", false)) o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    });
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<CorreoService>();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<DifusionAvisos>();
builder.Services.AddScoped<NotificacionService>();
builder.Services.AddSingleton<ReceptorConfirmacion>();
builder.Services.AddSingleton<RespaldoService>();
builder.Services.AddHostedService<AvisoNoRegresoService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<RespaldoService>());
builder.Services.AddScoped<RegistroService>();
builder.Services.AddScoped<FormatosService>();
builder.Services.AddScoped<RetardoService>();

builder.WebHost.ConfigureKestrel(o => o.AddServerHeader = false);   // no anunciar el servidor

var app = builder.Build();

Evaluaciones.Data.Inicializador.Preparar(app.Services);

// Cabeceras de seguridad para todas las respuestas.
var forzarHttps = app.Configuration.GetValue("Seguridad:ForzarHttps", false);
app.Use(async (ctx, next) =>
{
    var h = ctx.Response.Headers;
    h["X-Content-Type-Options"] = "nosniff";
    h["X-Frame-Options"] = "SAMEORIGIN";
    h["Referrer-Policy"] = "strict-origin-when-cross-origin";
    h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=()";
    if (!app.Environment.IsDevelopment())
        h["Content-Security-Policy"] = "default-src 'self'; img-src 'self' data: blob:; style-src 'self' 'unsafe-inline'; script-src 'self' 'unsafe-inline'; connect-src 'self' ws: wss:; font-src 'self' data:; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'self'";
    await next();
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
if (forzarHttps) { app.UseHsts(); app.UseHttpsRedirection(); }   // actívalo con Seguridad:ForzarHttps=true cuando el servidor tenga certificado
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();

// Descarga del PDF de una evaluación terminada.
// ---- Inicio y cierre de sesión (cookie). Solo correos @intradesystem.com.
app.MapPost("/auth/login", async (HttpContext ctx, IDbContextFactory<Evaluaciones.Data.AppDbContext> f) =>
{
    var form = await ctx.Request.ReadFormAsync();
    var correo = form["correo"].ToString().Trim().ToLowerInvariant();
    var pass = form["password"].ToString();
    var regresar = form["regresar"].ToString();
    await using var db = await f.CreateDbContextAsync();
    var u = await db.Usuarios.FirstOrDefaultAsync(x => x.Correo == correo);
    if (u is null)
    {   // ¿se registró pero aún no confirma su correo?
        var p = await db.RegistrosPendientes.FirstOrDefaultAsync(x => x.Correo == correo);
        if (p is not null && Seguridad.Verificar(pass, p.PasswordHash)) return Results.Redirect("/cuenta/pendiente?c=" + Uri.EscapeDataString(correo));
        return Results.Redirect("/login?error=1");
    }
    const int MaxIntentos = 5, MinBloqueo = 15;
    if (u.BloqueadoHasta is DateTime hasta && hasta > DateTime.Now)
        return Results.Redirect("/login?error=3&m=" + (int)Math.Ceiling((hasta - DateTime.Now).TotalMinutes));
    if (!Seguridad.Verificar(pass, u.PasswordHash))
    {
        u.IntentosFallidos = (u.BloqueadoHasta is not null ? 0 : u.IntentosFallidos) + 1;
        u.BloqueadoHasta = null;
        if (u.IntentosFallidos >= MaxIntentos)
        {
            u.BloqueadoHasta = DateTime.Now.AddMinutes(MinBloqueo); u.IntentosFallidos = 0;
            await db.SaveChangesAsync();
            return Results.Redirect("/login?error=3&m=" + MinBloqueo);
        }
        await db.SaveChangesAsync();
        return Results.Redirect("/login?error=1&q=" + (MaxIntentos - u.IntentosFallidos));
    }
    if (u.IntentosFallidos != 0 || u.BloqueadoHasta is not null) { u.IntentosFallidos = 0; u.BloqueadoHasta = null; await db.SaveChangesAsync(); }
    if (!u.Activo) return Results.Redirect("/login?error=2");
    await Firmar(ctx, u);
    var local = regresar.StartsWith('/') && !regresar.StartsWith("//") && !regresar.StartsWith("/\\");
    return Results.Redirect(local ? regresar : "/");
});

app.MapGet("/salidas/reportes/excel", async (string? mes, IDbContextFactory<Evaluaciones.Data.AppDbContext> f) =>
{
    mes = string.IsNullOrWhiteSpace(mes) ? DateTime.Today.ToString("yyyy-MM") : mes;
    var filas = await ReporteSalidas.SalidasAsync(f, mes);
    var res = ReporteSalidas.Resumir(filas);
    using var wb = new ClosedXML.Excel.XLWorkbook();
    var h1 = wb.AddWorksheet("Resumen por persona");
    string[] c1 = { "Colaborador", "Salidas", "Min solicitados", "Min fuera", "Retardos", "Min excedidos", "Sanciones", "Sin sanción", "Por dictaminar", "Sin regreso" };
    for (var i = 0; i < c1.Length; i++) h1.Cell(1, i + 1).Value = c1[i];
    var r = 2;
    foreach (var x in res)
    {
        object[] v = { x.Colaborador, x.Salidas, x.MinSolicitados, x.MinFuera, x.Retardos, x.MinExcedidos, x.Sanciones, x.SinSancion, x.PorDictaminar, x.SinRegreso };
        for (var i = 0; i < v.Length; i++) h1.Cell(r, i + 1).Value = ClosedXML.Excel.XLCellValue.FromObject(v[i]);
        r++;
    }
    h1.Cell(r, 1).Value = "TOTAL";
    for (var i = 2; i <= c1.Length; i++) h1.Cell(r, i).FormulaA1 = $"SUM({h1.Cell(2, i).Address}:{h1.Cell(r - 1, i).Address})";
    h1.Row(1).Style.Font.Bold = true; h1.Row(r).Style.Font.Bold = true;
    h1.Row(1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#0960B6"); h1.Row(1).Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
    h1.SheetView.FreezeRows(1); h1.Columns().AdjustToContents();
    var h2 = wb.AddWorksheet("Detalle");
    string[] c2 = { "Folio", "Fecha", "Colaborador", "Motivo", "Salida", "Regreso", "Solicitado (min)", "Fuera (min)", "Diferencia (min)", "Estado", "Dictamen", "Notas del dictamen" };
    for (var i = 0; i < c2.Length; i++) h2.Cell(1, i + 1).Value = c2[i];
    r = 2;
    foreach (var s in filas)
    {
        h2.Cell(r, 1).Value = s.Id; h2.Cell(r, 2).Value = s.Fecha; h2.Cell(r, 3).Value = s.Colaborador; h2.Cell(r, 4).Value = s.Motivo;
        h2.Cell(r, 5).Value = s.HoraSalida?.ToString("HH:mm") ?? ""; h2.Cell(r, 6).Value = s.HoraRegreso?.ToString("HH:mm") ?? "";
        h2.Cell(r, 7).Value = s.TiempoSolicitadoMin; h2.Cell(r, 8).Value = s.MinutosFuera; h2.Cell(r, 9).Value = s.DiferenciaMin;
        h2.Cell(r, 10).Value = s.Estado; h2.Cell(r, 11).Value = s.RetardoEstado; h2.Cell(r, 12).Value = s.RetardoNotas;
        h2.Cell(r, 2).Style.DateFormat.Format = "dd/MM/yyyy"; r++;
    }
    h2.Row(1).Style.Font.Bold = true; h2.Row(1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#0960B6"); h2.Row(1).Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
    h2.SheetView.FreezeRows(1); h2.Columns().AdjustToContents();
    using var ms = new MemoryStream(); wb.SaveAs(ms);
    return Results.File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Salidas_{mes}.xlsx");
}).RequireAuthorization(p => p.RequireRole(Roles.RH, Roles.Direccion, Roles.Presidencia, Roles.Administrador));

app.MapGet("/salidas/dia/{fecha}/excel", async (string fecha, IDbContextFactory<Evaluaciones.Data.AppDbContext> f) =>
{
    if (!DateTime.TryParseExact(fecha, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var dia))
        return Results.BadRequest("Fecha no válida.");
    await using var db = await f.CreateDbContextAsync();
    var filas = await db.Salidas.AsNoTracking().Where(x => x.Fecha == dia.Date && x.EstatusSolicitud == "Aprobada").OrderBy(x => x.Id).ToListAsync();
    using var wb = new ClosedXML.Excel.XLWorkbook();
    var h = wb.AddWorksheet("Bitácora " + dia.ToString("dd-MM-yyyy"));
    string[] c = { "Folio", "Colaborador", "Área / puesto", "Motivo", "Detalle / destino", "Hora de salida", "Regreso estimado", "Solicitado (min)", "Hora de regreso", "Fuera (min)", "Diferencia (min)", "Estado", "Observaciones" };
    for (var i = 0; i < c.Length; i++) h.Cell(1, i + 1).Value = c[i];
    var ahora = DateTime.Now; var r = 2;
    foreach (var s in filas)
    {
        object?[] v = { r - 1, s.Colaborador, s.AreaPuesto, s.Motivo, s.Detalle, s.HoraSalida?.ToString("HH:mm") ?? "", s.HoraEstimadaRegreso?.ToString("HH:mm") ?? "",
                        s.TiempoSolicitadoMin, s.HoraRegreso?.ToString("HH:mm") ?? "", s.MinutosFuera, s.DiferenciaMin, s.TextoEstado(ahora), s.Observaciones };
        for (var i = 0; i < v.Length; i++) h.Cell(r, i + 1).Value = ClosedXML.Excel.XLCellValue.FromObject(v[i]);
        r++;
    }
    h.Row(1).Style.Font.Bold = true; h.Row(1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#0960B6"); h.Row(1).Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
    h.SheetView.FreezeRows(1); h.Columns().AdjustToContents();
    using var ms = new MemoryStream(); wb.SaveAs(ms);
    return Results.File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Bitacora_salidas_{dia:yyyy-MM-dd}.xlsx");
}).RequireAuthorization(p => p.RequireRole(Roles.RH, Roles.Direccion, Roles.Presidencia, Roles.Administrador));

// Para monitoreo del servidor: responde 200 si la base de datos contesta.
app.MapGet("/health", async (IDbContextFactory<Evaluaciones.Data.AppDbContext> f) =>
{
    try { await using var db = await f.CreateDbContextAsync(); return await db.Database.CanConnectAsync() ? Results.Text("ok") : Results.StatusCode(503); }
    catch { return Results.StatusCode(503); }
}).AllowAnonymous();

app.MapPost("/auth/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/login");
});

// Solo funciona mientras no exista ningún usuario: crea el primero (rol RH).
app.MapPost("/auth/setup", async (HttpContext ctx, IDbContextFactory<Evaluaciones.Data.AppDbContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    if (await db.Usuarios.AnyAsync()) return Results.Redirect("/login");
    var form = await ctx.Request.ReadFormAsync();
    var correo = form["correo"].ToString().Trim().ToLowerInvariant();
    var nombre = form["nombre"].ToString().Trim();
    var pass = form["password"].ToString();
    if (!correo.EndsWith(Roles.DominioCorreo) || nombre == "" || pass.Length < 8) return Results.Redirect("/configuracion-inicial?error=1");
    var u = new Usuario { Correo = correo, Nombre = nombre, Rol = Roles.RH, PasswordHash = Seguridad.Hash(pass) };
    db.Usuarios.Add(u);
    await db.SaveChangesAsync();
    await Firmar(ctx, u);
    return Results.Redirect("/");
});

app.MapGet("/evaluacion-anual/{id:guid}/pdf", async (Guid id, IDbContextFactory<Evaluaciones.Data.AppDbContext> factory, IWebHostEnvironment env) =>
{
    await using var db = await factory.CreateDbContextAsync();
    var e = await db.Evaluaciones.AsNoTracking().Include(x => x.Factores).Include(x => x.Objetivos).Include(x => x.Firmas).Include(x => x.Archivos)
        .FirstOrDefaultAsync(x => x.Id == id);
    if (e is null) return Results.NotFound();
    if (!e.Terminada) return Results.BadRequest("La evaluación aún no está terminada.");
    e.Factores = e.Factores.OrderBy(f => f.Id).ToList();
    e.Objetivos = e.Objetivos.OrderBy(o => o.Id).ToList();
    e.Firmas = e.Firmas.OrderBy(f => f.Id).ToList();
    e.Archivos = e.Archivos.OrderBy(f => f.Id).ToList();
    var bytes = Evaluaciones.Services.EvaluacionPdf.Generar(e, Path.Combine(env.WebRootPath, "membrete-intrade.png"));
    return Results.File(bytes, "application/pdf", Evaluaciones.Services.EvaluacionPdf.NombreArchivo(e));
}).RequireAuthorization(p => p.RequireRole(Roles.RH, Roles.Direccion, Roles.Presidencia, Roles.Administrador));
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

static async Task Firmar(HttpContext ctx, Usuario u)
{
    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, u.Id.ToString()),
        new(ClaimTypes.Name, u.Nombre),
        new(ClaimTypes.Email, u.Correo),
        new(ClaimTypes.Role, u.Rol),
    };
    var id = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    await ctx.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(id));
}
