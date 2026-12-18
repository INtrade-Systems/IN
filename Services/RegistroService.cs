using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using Evaluaciones.Data;
using Evaluaciones.Models;
using Microsoft.EntityFrameworkCore;

namespace Evaluaciones.Services;

/// Avisa a las pantallas que esperan cuando alguien abre el enlace del correo (aunque sea en otra computadora).
public class ReceptorConfirmacion
{
    public event Action<string>? Confirmada;
    public void Avisar(string correo) => Confirmada?.Invoke(correo);
}

/// Registro de cuentas nuevas (rol Empleado) con confirmación por correo, y restablecer contraseña.
/// El código (8 letras/números) se manda por correo junto con un botón; solo se guarda su huella.
public class RegistroService(IDbContextFactory<AppDbContext> f, CorreoService correo, ReceptorConfirmacion receptor, IConfiguration cfg)
{
    static readonly TimeSpan VigenciaConfirmar = TimeSpan.FromHours(24), VigenciaRestablecer = TimeSpan.FromMinutes(30);
    const string Alfabeto = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // sin 0/O ni 1/I

    static string NuevoCodigo() => string.Concat(Enumerable.Range(0, 8).Select(_ => Alfabeto[RandomNumberGenerator.GetInt32(Alfabeto.Length)]));
    static string Limpiar(string? c) => new((c ?? "").ToUpperInvariant().Where(char.IsLetterOrDigit).ToArray());
    public static string Normalizar(string? c) => (c ?? "").Trim().ToLowerInvariant();
    string Dir => (cfg["App:UrlBase"] ?? "http://localhost:5099").TrimEnd('/');

    public static void ValidarCorreo(string c)
    {
        var ok = c.EndsWith(Roles.DominioCorreo) && c.Length > Roles.DominioCorreo.Length && !c.Contains(' ');
        if (ok) { try { _ = new MailAddress(c); } catch { ok = false; } }
        if (!ok) throw new InvalidOperationException("El correo debe ser de la empresa y terminar en " + Roles.DominioCorreo + ".");
    }
    public static void ValidarClave(string p)
    {
        if (p.Length < 8) throw new InvalidOperationException("La contraseña debe tener al menos 8 caracteres.");
    }

    // ---- Registro. Nada queda en la tabla de usuarios hasta que se confirma el correo; el correo se envía antes
    // de guardar el pendiente, así que si el envío falla no se guarda nada.
    public async Task Registrar(string nombre, string area, string correoTxt, string clave, string repetir)
    {
        nombre = string.Join(' ', (nombre ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries));
        if (nombre.Length < 3 || !nombre.Contains(' ')) throw new InvalidOperationException("Escribe tu nombre y apellido.");
        if (nombre.Length > 150) throw new InvalidOperationException("El nombre es demasiado largo.");
        var c = Normalizar(correoTxt);
        ValidarCorreo(c); ValidarClave(clave ?? "");
        if (clave != repetir) throw new InvalidOperationException("Las contraseñas no coinciden.");
        await using var db = await f.CreateDbContextAsync();
        var u = await db.Usuarios.FirstOrDefaultAsync(x => x.Correo == c);
        if (u is { Activo: true }) throw new InvalidOperationException("Ese correo ya tiene cuenta. Inicia sesión.");
        if (u is not null) throw new InvalidOperationException("Ese correo no tiene acceso. Pide al administrador que lo active.");
        var codigo = NuevoCodigo();
        await EnviarConfirmacion(c, nombre, codigo);
        var p = await db.RegistrosPendientes.FirstOrDefaultAsync(x => x.Correo == c);
        if (p is null) { p = new RegistroPendiente { Correo = c }; db.RegistrosPendientes.Add(p); }
        p.Nombre = nombre; p.AreaPuesto = (area ?? "").Trim(); p.PasswordHash = Seguridad.Hash(clave!);
        p.CodigoHash = Seguridad.Hash(codigo); p.Vence = DateTime.Now.Add(VigenciaConfirmar);
        await db.SaveChangesAsync();
    }

    Task EnviarConfirmacion(string c, string nombre, string codigo) =>
        correo.EnviarHtmlAsync(c, nombre, "Habilita tu cuenta de Recursos Humanos", Html(nombre, codigo,
            $"{Dir}/confirmar?c={Uri.EscapeDataString(c)}&k={Uri.EscapeDataString(codigo)}",
            "Para terminar tu registro, habilita tu cuenta con este botón. Entrarás como empleado.", "Habilitar mi cuenta",
            "El código vence en 24 horas. Si tú no te registraste, ignora este correo."));

    /// Nuevo código para quien aún no confirma ("Reenviar correo").
    public async Task Reenviar(string correoTxt)
    {
        var c = Normalizar(correoTxt);
        await using var db = await f.CreateDbContextAsync();
        var p = await db.RegistrosPendientes.FirstOrDefaultAsync(x => x.Correo == c)
            ?? throw new InvalidOperationException("No hay un registro pendiente con ese correo. Regístrate de nuevo.");
        var codigo = NuevoCodigo();
        await EnviarConfirmacion(c, p.Nombre, codigo);
        p.CodigoHash = Seguridad.Hash(codigo); p.Vence = DateTime.Now.Add(VigenciaConfirmar);
        await db.SaveChangesAsync();
    }

    /// true si quedó habilitada (o ya lo estaba). Aquí es donde se crea el usuario, como Empleado.
    public async Task<bool> Confirmar(string correoTxt, string? codigo)
    {
        var c = Normalizar(correoTxt); var k = Limpiar(codigo);
        await using var db = await f.CreateDbContextAsync();
        if (await db.Usuarios.AnyAsync(x => x.Correo == c && x.Activo)) return true;
        var p = await db.RegistrosPendientes.FirstOrDefaultAsync(x => x.Correo == c);
        if (p is null || p.Vence < DateTime.Now || !Seguridad.Verificar(k, p.CodigoHash)) return false;
        db.Usuarios.Add(new Usuario { Correo = c, Nombre = p.Nombre, AreaPuesto = p.AreaPuesto, Rol = Roles.Empleado, PasswordHash = p.PasswordHash, Activo = true });
        db.RegistrosPendientes.Remove(p);
        await db.SaveChangesAsync();
        receptor.Avisar(c);
        return true;
    }

    public async Task<bool> EstaConfirmada(string correoTxt)
    {
        var c = Normalizar(correoTxt);
        await using var db = await f.CreateDbContextAsync();
        return await db.Usuarios.AnyAsync(x => x.Correo == c && x.Activo);
    }

    // ---- ¿Olvidaste tu contraseña?
    /// Si la cuenta existe manda el código; la respuesta es la misma exista o no (no revela qué correos tienen cuenta).
    public async Task PedirRestablecer(string correoTxt)
    {
        var c = Normalizar(correoTxt); ValidarCorreo(c);
        var codigo = NuevoCodigo(); string nombre;
        await using (var db = await f.CreateDbContextAsync())
        {
            var u = await db.Usuarios.FirstOrDefaultAsync(x => x.Correo == c && x.Activo);
            if (u is null) return;
            nombre = u.Nombre;
            u.CodigoRestablecer = Seguridad.Hash(codigo); u.RestablecerVence = DateTime.Now.Add(VigenciaRestablecer);
            await db.SaveChangesAsync();
        }
        await correo.EnviarHtmlAsync(c, nombre, "Elige una contraseña nueva", Html(nombre, codigo,
            $"{Dir}/restablecer?c={Uri.EscapeDataString(c)}&k={Uri.EscapeDataString(codigo)}",
            "Recibimos una solicitud para cambiar la contraseña de tu cuenta. Elige una nueva con este botón.", "Elegir contraseña nueva",
            "El código vence en 30 minutos. Si tú no lo pediste, ignora este correo: tu contraseña sigue igual."));
    }

    public async Task Restablecer(string correoTxt, string? codigo, string nueva, string repetir)
    {
        ValidarClave(nueva ?? "");
        if (nueva != repetir) throw new InvalidOperationException("Las contraseñas no coinciden.");
        var c = Normalizar(correoTxt); var k = Limpiar(codigo);
        await using var db = await f.CreateDbContextAsync();
        var u = await db.Usuarios.FirstOrDefaultAsync(x => x.Correo == c && x.Activo);
        if (u is null || u.RestablecerVence < DateTime.Now || u.CodigoRestablecer is null || !Seguridad.Verificar(k, u.CodigoRestablecer))
            throw new InvalidOperationException("El código no es correcto o ya venció. Pide otro.");
        u.PasswordHash = Seguridad.Hash(nueva!); u.CodigoRestablecer = null; u.RestablecerVence = null; u.IntentosFallidos = 0; u.BloqueadoHasta = null;
        await db.SaveChangesAsync();
    }

    // ---- Correo con botón y código
    static string Html(string nombre, string codigo, string enlace, string intro, string boton, string vence)
    {
        string H(string s) => WebUtility.HtmlEncode(s);
        return $$"""
<!doctype html><html lang="es"><head><meta charset="utf-8"><title>Recursos Humanos</title></head>
<body style="margin:0;background:#f6f8fc;font-family:Segoe UI,Arial,sans-serif;color:#15233d">
<table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="padding:32px 12px"><tr><td align="center">
<table role="presentation" width="520" cellpadding="0" cellspacing="0" style="max-width:520px;background:#fff;border:1px solid #e2e8f2;border-radius:16px;padding:32px">
<tr><td style="font-size:22px;font-weight:800"><span style="color:#0960b6">IN</span>trade Recursos Humanos</td></tr>
<tr><td style="padding-top:18px;font-size:16px">Hola, <b>{{H(nombre)}}</b>:</td></tr>
<tr><td style="padding-top:8px;font-size:15px;line-height:1.5;color:#3b4a63">{{H(intro)}}</td></tr>
<tr><td align="center" style="padding:26px 0"><a href="{{H(enlace)}}" style="background:#0960b6;color:#fff;text-decoration:none;font-weight:700;font-size:16px;padding:14px 28px;border-radius:10px;display:inline-block">{{H(boton)}}</a></td></tr>
<tr><td style="font-size:13px;line-height:1.5;color:#66748b">Si lo abriste en otro equipo o el botón no funciona, escribe este código en la pantalla de la aplicación:</td></tr>
<tr><td align="center" style="padding:14px 0 4px;font-size:26px;font-weight:800;letter-spacing:4px;color:#0960b6;font-family:Consolas,monospace">{{H(codigo[..4] + "-" + codigo[4..])}}</td></tr>
<tr><td style="padding-top:14px;font-size:12px;color:#66748b">{{H(vence)}}</td></tr>
</table></td></tr></table></body></html>
""";
    }
}
