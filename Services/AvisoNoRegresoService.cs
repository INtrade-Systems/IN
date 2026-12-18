using Evaluaciones.Data;
using Evaluaciones.Models;
using Microsoft.EntityFrameworkCore;

namespace Evaluaciones.Services;

/// Cada minuto revisa las salidas de hoy: si ya pasó la hora estimada de regreso y nadie marcó el regreso,
/// avisa una sola vez a RH.
public class AvisoNoRegresoService(IDbContextFactory<AppDbContext> f, IServiceScopeFactory scopes, IConfiguration cfg, ILogger<AvisoNoRegresoService> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        await Task.Delay(TimeSpan.FromSeconds(30), ct).ContinueWith(_ => { });
        while (!ct.IsCancellationRequested)
        {
            try { await RevisarAsync(); }
            catch (Exception ex) { log.LogError(ex, "Fallo el aviso de no regreso"); }
            await Task.Delay(TimeSpan.FromMinutes(1), ct).ContinueWith(_ => { });
        }
    }

    async Task RevisarAsync()
    {
        var ahora = DateTime.Now; var hora = TimeOnly.FromDateTime(ahora);
        List<SalidaPersonal> vencidas;
        await using (var db = await f.CreateDbContextAsync())
        {
            var hoy = ahora.Date;
            var abiertas = await db.Salidas.Where(x => x.Fecha == hoy && x.EstatusSolicitud == "Aprobada" && x.HoraSalida != null && x.HoraRegreso == null && x.NoRegresoAvisado == null).ToListAsync();
            vencidas = abiertas.Where(x =>
            {
                var limite = x.HoraEstimadaRegreso ?? (x.TiempoSolicitadoMin is int m ? x.HoraSalida!.Value.AddMinutes(m) : (TimeOnly?)null);
                return limite is TimeOnly l && hora > l && hora >= x.HoraSalida;
            }).ToList();
            if (vencidas.Count == 0) return;
            foreach (var v in vencidas) v.NoRegresoAvisado = ahora;
            await db.SaveChangesAsync();
        }
        using var scope = scopes.CreateScope();
        var notis = scope.ServiceProvider.GetRequiredService<NotificacionService>();
        foreach (var v in vencidas)
        {
            var limite = v.HoraEstimadaRegreso ?? v.HoraSalida!.Value.AddMinutes(v.TiempoSolicitadoMin ?? 0);
            List<Usuario> resp;
            await using (var db2 = await f.CreateDbContextAsync()) resp = await RetardoService.ResponsablesAsync(db2, v, v.SolicitanteId);
            await notis.NotificarAsync(resp, "Salida sin regreso: ya se pasó de su hora",
                $"{v.Colaborador} salió a las {v.HoraSalida:HH:mm} ({v.Motivo}) y debía regresar a las {limite:HH:mm}. Aún no se registra su regreso.", "/salidas");
        }
    }
}
