using Evaluaciones.Data;
using Evaluaciones.Models;
using Microsoft.EntityFrameworkCore;

namespace Evaluaciones.Services;

/// Cuando alguien regresa después del tiempo que pidió, avisa a RH, Dirección y Presidencia para que dictaminen
/// si aplican una sanción o lo dejan pasar. El empleado no recibe aviso de esto.
public class RetardoService(IDbContextFactory<AppDbContext> f, NotificacionService notis)
{
    public static readonly string[] Dictaminan = { Roles.RH, Roles.Direccion, Roles.Presidencia };

    /// Rol que autorizó la salida (las capturadas en la hoja del día sin solicitud son de RH).
    public static string RolResponsable(SalidaPersonal s) => string.IsNullOrEmpty(s.AprobadorRol) ? Roles.RH : s.AprobadorRol;

    /// Quién atiende retardos y avisos de una salida: el rol que la autorizó, más Presidencia (ve todo) y el Administrador.
    public static bool Atiende(string rol, SalidaPersonal s) => rol == Roles.Presidencia || rol == Roles.Administrador || rol == RolResponsable(s);

    public static async Task<List<Usuario>> ResponsablesAsync(AppDbContext db, SalidaPersonal s, params int?[] excluir)
    {
        var resp = RolResponsable(s);
        return await db.Usuarios.AsNoTracking()
            .Where(x => x.Activo && (x.Rol == resp || x.Rol == Roles.Presidencia) && !excluir.Contains(x.Id)).ToListAsync();
    }
    public const string Enlace = "/salidas/retardos";

    /// Se llama después de guardar una salida: si quedó como "Excedió" y no se había avisado, avisa una sola vez.
    /// Si el horario se corrigió y ya no hay retardo, quita el pendiente.
    public async Task RevisarAsync(int salidaId)
    {
        SalidaPersonal? s; List<Usuario> destinatarios = new();
        await using (var db = await f.CreateDbContextAsync())
        {
            s = await db.Salidas.FirstOrDefaultAsync(x => x.Id == salidaId);
            if (s is null) return;
            if (s.Estado == "Excedió" && s.EstatusSolicitud == "Aprobada" && s.RetardoEstado == "")
            {
                s.RetardoEstado = "Pendiente"; s.RetardoFecha = DateTime.Now;
                await db.SaveChangesAsync();
                destinatarios = await ResponsablesAsync(db, s, s.SolicitanteId);
            }
            else if (s.Estado != "Excedió" && s.RetardoEstado == "Pendiente")
            {
                s.RetardoEstado = ""; s.RetardoFecha = null;
                await db.SaveChangesAsync();
                return;
            }
            else return;
        }
        await notis.NotificarAsync(destinatarios, "Regreso tarde: dictamina si hay sanción",
            $"{s.Colaborador} regresó {s.DiferenciaMin} min después de lo que pidió (pidió {s.TiempoSolicitadoMin} min y estuvo fuera {s.TiempoFueraMin} min; salió a las {s.HoraSalida:HH:mm}, regresó a las {s.HoraRegreso:HH:mm}). Decidan si se aplica una sanción o se deja pasar.",
            Enlace);
    }

    /// Cuántos retardos esperan dictamen (para el contador de la hoja).
    public async Task<int> PendientesAsync(string rol)
    {
        await using var db = await f.CreateDbContextAsync();
        var p = await db.Salidas.AsNoTracking().Where(x => x.RetardoEstado == "Pendiente").ToListAsync();
        return p.Count(x => Atiende(rol, x));
    }

    /// Guarda el dictamen y avisa a los demás que dictaminan.
    public async Task DictaminarAsync(int salidaId, bool sancion, string notas, Yo yo)
    {
        
        SalidaPersonal s; List<Usuario> otros = new();
        await using (var db = await f.CreateDbContextAsync())
        {
            s = await db.Salidas.FirstOrDefaultAsync(x => x.Id == salidaId && x.RetardoEstado == "Pendiente")
                ?? throw new InvalidOperationException("Ese retardo ya fue dictaminado.");
            if (!Atiende(yo.Rol, s)) throw new InvalidOperationException("Este retardo lo dictamina " + (RolResponsable(s) == Roles.Direccion ? "Dirección" : RolResponsable(s)) + " o Presidencia.");
            if (s.SolicitanteId == yo.Id) throw new InvalidOperationException("No puedes dictaminar tu propio retardo.");
            s.RetardoEstado = sancion ? "Sanción" : "Sin sanción";
            s.RetardoNotas = (notas ?? "").Trim(); s.RetardoResueltoPorId = yo.Id; s.RetardoResueltoFecha = DateTime.Now;
            await db.SaveChangesAsync();
            otros = await ResponsablesAsync(db, s, yo.Id, s.SolicitanteId);
        }
        await notis.NotificarAsync(otros, "Retardo dictaminado",
            $"{yo.Nombre} dictaminó el retardo de {s.Colaborador}: {(sancion ? "se aplica sanción" : "se deja pasar")}.{(s.RetardoNotas != "" ? " Notas: " + s.RetardoNotas : "")}",
            Enlace);
    }
}
