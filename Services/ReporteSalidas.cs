using Evaluaciones.Data;
using Evaluaciones.Models;
using Microsoft.EntityFrameworkCore;

namespace Evaluaciones.Services;

public record ResumenPersona(string Colaborador, int Salidas, int MinSolicitados, int MinFuera, int Retardos, int MinExcedidos, int Sanciones, int SinSancion, int PorDictaminar, int SinRegreso);

/// Resumen mensual de la bitácora de salidas (solo salidas aprobadas).
public static class ReporteSalidas
{
    public static (DateTime ini, DateTime fin) Rango(string mes)
    {
        var ok = DateTime.TryParse(mes + "-01", out var d);
        var ini = ok ? new DateTime(d.Year, d.Month, 1) : new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        return (ini, ini.AddMonths(1));
    }

    public static async Task<List<SalidaPersonal>> SalidasAsync(IDbContextFactory<AppDbContext> f, string mes)
    {
        var (ini, fin) = Rango(mes);
        await using var db = await f.CreateDbContextAsync();
        return await db.Salidas.AsNoTracking().Where(x => x.EstatusSolicitud == "Aprobada" && x.HoraSalida != null && x.Fecha >= ini && x.Fecha < fin)
            .OrderBy(x => x.Colaborador).ThenBy(x => x.Fecha).ThenBy(x => x.Id).ToListAsync();
    }

    public static List<ResumenPersona> Resumir(IEnumerable<SalidaPersonal> filas) =>
        filas.GroupBy(x => x.Colaborador).Select(g => new ResumenPersona(g.Key, g.Count(),
            g.Sum(x => x.TiempoSolicitadoMin ?? 0), g.Sum(x => x.MinutosFuera ?? 0),
            g.Count(x => x.Estado == "Excedió"), g.Where(x => x.Estado == "Excedió").Sum(x => x.DiferenciaMin ?? 0),
            g.Count(x => x.RetardoEstado == "Sanción"), g.Count(x => x.RetardoEstado == "Sin sanción"),
            g.Count(x => x.RetardoEstado == "Pendiente"), g.Count(x => x.HoraRegreso == null)))
        .OrderBy(x => x.Colaborador).ToList();
}
