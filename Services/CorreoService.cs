using System.Net;
using System.Net.Mail;

namespace Evaluaciones.Services;

/// Envía correos por SMTP (Outlook / Microsoft 365) con la sección Correo de appsettings.json.
public class CorreoService(IConfiguration cfg, ILogger<CorreoService> log)
{
    public bool Configurado => !string.IsNullOrWhiteSpace(cfg["Correo:Servidor"]) && !string.IsNullOrWhiteSpace(cfg["Correo:Usuario"]);

    /// Correo con formato (registro, restablecer contraseña). Si falla, lanza un error con el motivo en español.
    public async Task EnviarHtmlAsync(string para, string nombre, string asunto, string html)
    {
        if (!Configurado)
            throw new InvalidOperationException("El envío de correos todavía no está configurado. Avisa al administrador (appsettings.json, sección Correo).");
        var usuario = cfg["Correo:Usuario"]!;
        try
        {
            using var smtp = new SmtpClient(cfg["Correo:Servidor"], cfg.GetValue("Correo:Puerto", 587))
            { EnableSsl = true, DeliveryMethod = SmtpDeliveryMethod.Network, Timeout = 25000, Credentials = new NetworkCredential(usuario, cfg["Correo:Contrasena"]) };
            using var m = new MailMessage(new MailAddress(cfg["Correo:Remitente"] ?? usuario, "Intradesystem RH"), new MailAddress(para, nombre))
            { Subject = asunto, Body = html, IsBodyHtml = true };
            await smtp.SendMailAsync(m);
        }
        catch (Exception ex)
        {
            log.LogError(ex, "No se pudo enviar el correo \"{Asunto}\" a {Para}.", asunto, para);
            var t = ex.ToString();
            var aviso =
                t.Contains("SmtpClientAuthentication is disabled", StringComparison.OrdinalIgnoreCase)
                    ? "El envío desde aplicaciones (SMTP AUTH) está desactivado en Microsoft 365 para esta cuenta. TI debe activarlo."
                : t.Contains("basic authentication is disabled", StringComparison.OrdinalIgnoreCase)
                    ? "Microsoft 365 ya no acepta usuario y contraseña para enviar correos (autenticación básica desactivada)."
                : t.Contains("5.7.57") || t.Contains("5.7.139") || t.Contains("535") || t.Contains("5.7.3")
                    ? "Microsoft rechazó el inicio de sesión de la cuenta que envía los correos. Casi siempre es la contraseña guardada en la app (no coincide con la del correo), o la cuenta usa verificación en dos pasos y necesita una contraseña de aplicación."
                : t.Contains("5.1.1") || t.Contains("5.4.1") || t.Contains("550")
                    ? "El servidor rechazó la dirección de destino: revisa que el correo exista."
                : "No se pudo enviar el correo. Intenta de nuevo en un momento.";
            var clave = cfg["Correo:Contrasena"] ?? "";
            throw new InvalidOperationException($"{aviso}\nRespuesta del servidor: {(ex as SmtpException)?.Message ?? ex.GetBaseException().Message}\n[Configuración usada: {cfg["Correo:Servidor"]}:{cfg.GetValue("Correo:Puerto", 587)}, usuario {usuario}, contraseña de {clave.Length} caracteres]", ex);
        }
    }

    /// Un mismo correo para muchas personas, en copia oculta (en grupos de 100 para no pasar los límites de Microsoft 365).
    public async Task EnviarHtmlOcultoAsync(IEnumerable<string> correos, string asunto, string html)
    {
        if (!Configurado) throw new InvalidOperationException("El envío de correos todavía no está configurado.");
        var usuario = cfg["Correo:Usuario"]!;
        var remitente = cfg["Correo:Remitente"] ?? usuario;
        foreach (var grupo in correos.Where(c => !string.IsNullOrWhiteSpace(c)).Distinct(StringComparer.OrdinalIgnoreCase).Chunk(100))
        {
            using var smtp = new SmtpClient(cfg["Correo:Servidor"], cfg.GetValue("Correo:Puerto", 587))
            { EnableSsl = true, DeliveryMethod = SmtpDeliveryMethod.Network, Timeout = 60000, Credentials = new NetworkCredential(usuario, cfg["Correo:Contrasena"]) };
            using var m = new MailMessage { From = new MailAddress(remitente, "Intradesystem RH"), Subject = asunto, Body = html, IsBodyHtml = true };
            m.To.Add(new MailAddress(remitente, "Intradesystem RH"));
            foreach (var c in grupo) m.Bcc.Add(c);
            await smtp.SendMailAsync(m);
        }
    }

    /// Aviso de texto simple (notificaciones). No lanza error: si falla solo queda en el log.
    public async Task EnviarAsync(string para, string asunto, string cuerpo)
    {
        try { await EnviarHtmlAsync(para, para, asunto, "<pre style=\"font-family:Segoe UI,Arial,sans-serif;font-size:15px;white-space:pre-wrap\">" + WebUtility.HtmlEncode(cuerpo) + "</pre>"); }
        catch (Exception ex) { log.LogWarning("Aviso \"{Asunto}\" a {Para} no enviado: {Motivo}", asunto, para, ex.Message); }
    }
}
