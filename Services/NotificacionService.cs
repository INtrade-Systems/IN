using Evaluaciones.Data;
using Evaluaciones.Models;
using Microsoft.EntityFrameworkCore;

namespace Evaluaciones.Services;

/// Crea la notificación dentro de la app y manda el mismo aviso por correo.
public class NotificacionService(IDbContextFactory<AppDbContext> factory, CorreoService correo, IConfiguration cfg)
{
    public async Task NotificarAsync(IEnumerable<Usuario> destinatarios, string titulo, string mensaje, string enlace)
    {
        var lista = destinatarios.ToList();
        if (lista.Count == 0) return;
        await using (var db = await factory.CreateDbContextAsync())
        {
            foreach (var u in lista) db.Notificaciones.Add(new Notificacion { UsuarioId = u.Id, Titulo = titulo, Mensaje = mensaje, Enlace = enlace });
            await db.SaveChangesAsync();
        }
        var baseUrl = (cfg["App:UrlBase"] ?? "http://localhost:5099").TrimEnd('/');
        foreach (var u in lista)
            _ = Task.Run(() => correo.EnviarAsync(u.Correo, titulo, $"{mensaje}\n\nAbrir en la app: {baseUrl}{enlace}"));
    }

    public async Task<List<Usuario>> UsuariosConRol(string rol)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Usuarios.AsNoTracking().Where(x => x.Rol == rol && x.Activo).ToListAsync();
    }

    /// Borra las notificaciones del usuario cuyo enlace es la página que acaba de abrir (aunque no haya abierto la notificación).
    public async Task LimpiarPorEnlaceAsync(int usuarioId, string ruta)
    {
        ruta = "/" + ruta.Trim('/');
        await using var db = await factory.CreateDbContextAsync();
        var borrar = await db.Notificaciones.Where(x => x.UsuarioId == usuarioId && x.Enlace == ruta).ToListAsync();
        if (borrar.Count == 0) return;
        db.Notificaciones.RemoveRange(borrar);
        await db.SaveChangesAsync();
    }

    public async Task<int> NoLeidas(int usuarioId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Notificaciones.CountAsync(x => x.UsuarioId == usuarioId && !x.Leida);
    }
}
