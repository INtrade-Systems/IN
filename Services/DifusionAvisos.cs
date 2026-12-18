using System.Net;
using System.Text;
using System.Text.Json;
using Evaluaciones.Data;
using Evaluaciones.Models;
using Microsoft.EntityFrameworkCore;

namespace Evaluaciones.Services;

/// <summary>
/// Al publicar un aviso lo manda a todos los usuarios activos por correo (Outlook, en copia oculta)
/// y por Microsoft Teams (chat personal a cada uno, a través de un flujo de trabajo de Teams cuyo
/// enlace va en la configuración "Teams:WebhookAvisos"). Corre en segundo plano: si algo falla
/// el aviso queda publicado igual y el error queda en el log.
/// </summary>
public class DifusionAvisos(IServiceScopeFactory scopes, IDbContextFactory<AppDbContext> factory, IHttpClientFactory http, IConfiguration cfg, ILogger<DifusionAvisos> log)
{
    public bool TeamsConfigurado => !string.IsNullOrWhiteSpace(cfg["Teams:WebhookAvisos"]);

    public void Enviar(Aviso a) => _ = Task.Run(async () =>
    {
        List<string> correos;
        try
        {
            await using var db = await factory.CreateDbContextAsync();
            correos = await db.Usuarios.AsNoTracking().Where(u => u.Activo && u.Correo != "").Select(u => u.Correo).ToListAsync();
        }
        catch (Exception ex) { log.LogError(ex, "No se pudo leer la lista de usuarios para difundir el aviso {Id}.", a.Id); return; }
        if (correos.Count == 0) return;
        var enlace = (cfg["App:UrlBase"] ?? "http://localhost:5099").TrimEnd('/') + "/";

        try
        {
            using var scope = scopes.CreateScope();
            var correo = scope.ServiceProvider.GetRequiredService<CorreoService>();
            if (correo.Configurado) await correo.EnviarHtmlOcultoAsync(correos, "Aviso: " + a.Titulo, Html(a, enlace));
        }
        catch (Exception ex) { log.LogError(ex, "No se pudo enviar por correo el aviso {Id}.", a.Id); }

        if (!TeamsConfigurado) return;
        try
        {
            var cuerpo = new
            {
                titulo = a.Titulo,
                mensaje = a.Texto,
                autor = a.AutorNombre,
                fecha = a.Fecha.ToString("dd/MM/yyyy HH:mm"),
                enlace,
                destinatarios = correos.Select(c => new { correo = c }),
                tarjeta = Tarjeta(a, enlace),
            };
            var json = JsonSerializer.Serialize(cuerpo);
            using var r = await http.CreateClient().PostAsync(cfg["Teams:WebhookAvisos"], new StringContent(json, Encoding.UTF8, "application/json"));
            if (!r.IsSuccessStatusCode) log.LogError("Teams respondió {Codigo} al enviar el aviso {Id}.", (int)r.StatusCode, a.Id);
        }
        catch (Exception ex) { log.LogError(ex, "No se pudo enviar a Teams el aviso {Id}.", a.Id); }
    });

    static string Html(Aviso a, string enlace) =>
        $"""
        <div style="font-family:Segoe UI,Arial,sans-serif;font-size:15px;color:#1d2a38;max-width:600px">
          <div style="background:#0960B6;color:#fff;padding:14px 18px;border-radius:8px 8px 0 0;font-size:17px"><b><span style="color:#FF6900">IN</span>trade</b> · Recursos Humanos</div>
          <div style="border:1px solid #D5E2F1;border-top:0;padding:18px;border-radius:0 0 8px 8px">
            <h2 style="margin:0 0 10px;color:#0960B6;font-size:19px">{WebUtility.HtmlEncode(a.Titulo)}</h2>
            <p style="white-space:pre-wrap;margin:0 0 14px">{WebUtility.HtmlEncode(a.Texto)}</p>
            <p style="color:#6E7476;font-size:13px;margin:0 0 14px">Publicado por {WebUtility.HtmlEncode(a.AutorNombre)} el {a.Fecha:dd/MM/yyyy HH:mm}</p>
            <a href="{enlace}" style="display:inline-block;background:#0960B6;color:#fff;text-decoration:none;padding:9px 16px;border-radius:6px">Abrir el portal de RH</a>
          </div>
        </div>
        """;

    /// Tarjeta adaptable para Teams (la usa el flujo de trabajo tal cual).
    static object Tarjeta(Aviso a, string enlace) => new Dictionary<string, object>
    {
        ["type"] = "AdaptiveCard",
        ["$schema"] = "http://adaptivecards.io/schemas/adaptive-card.json",
        ["version"] = "1.4",
        ["body"] = new object[]
        {
            new { type = "TextBlock", text = "Aviso de Recursos Humanos", size = "Small", color = "Accent", weight = "Bolder" },
            new { type = "TextBlock", text = a.Titulo, size = "Large", weight = "Bolder", wrap = true },
            new { type = "TextBlock", text = a.Texto, wrap = true },
            new { type = "TextBlock", text = $"Publicado por {a.AutorNombre} · {a.Fecha:dd/MM/yyyy HH:mm}", isSubtle = true, size = "Small", wrap = true },
        },
        ["actions"] = new object[] { new { type = "Action.OpenUrl", title = "Abrir el portal de RH", url = enlace } },
    };
}
