using System.Text.Json;
using Evaluaciones.Data;
using Evaluaciones.Models;
using Microsoft.EntityFrameworkCore;

namespace Evaluaciones.Services;

/// Guarda y consulta los formatos de RH (002, 003, 004) respetando quién puede verlos:
/// la autoevaluación (002) la ve cada empleado solo en lo suyo; RH, Dirección y Administrador ven todo.
/// La bitácora de desempeño (003) y el dictamen (004) son solo para RH, Dirección y Administrador.
public class FormatosService(IDbContextFactory<AppDbContext> f)
{
    static readonly JsonSerializerOptions Opc = new() { WriteIndented = false };

    public async Task<string> AreaPuesto(int usuarioId)
    {
        await using var db = await f.CreateDbContextAsync();
        return await db.Usuarios.Where(x => x.Id == usuarioId).Select(x => x.AreaPuesto).FirstOrDefaultAsync() ?? "";
    }

    public static bool PuedeUsar(string tipo, Yo yo) => tipo == TiposFormato.Autoevaluacion || yo.EsAprobador;
    static bool PuedeVer(FormatoRegistro r, Yo yo) => PuedeUsar(r.Tipo, yo) && (yo.EsAprobador || r.UsuarioId == yo.Id || r.EmpleadoId == yo.Id);

    public async Task<List<FormatoRegistro>> Listar(string tipo, Yo yo)
    {
        if (!PuedeUsar(tipo, yo)) return new();
        await using var db = await f.CreateDbContextAsync();
        var q = db.FormatosRegistro.AsNoTracking().Where(x => x.Tipo == tipo);
        if (!yo.EsAprobador) q = q.Where(x => x.UsuarioId == yo.Id || x.EmpleadoId == yo.Id);
        return await q.OrderByDescending(x => x.FechaModificacion).ToListAsync();
    }

    public async Task<(FormatoRegistro Reg, T Datos)?> Obtener<T>(Guid id, string tipo, Yo yo) where T : new()
    {
        await using var db = await f.CreateDbContextAsync();
        var r = await db.FormatosRegistro.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && x.Tipo == tipo);
        if (r is null || !PuedeVer(r, yo)) return null;
        T d; try { d = JsonSerializer.Deserialize<T>(r.Datos, Opc) ?? new T(); } catch { d = new T(); }
        return (r, d);
    }

    public async Task<Guid> Crear(string tipo, Yo yo, object datos, string colaborador, string periodo, Guid? id = null, int? empleadoId = null)
    {
        if (!yo.EsAprobador) empleadoId = yo.Id;   // el empleado solo llena lo suyo
        if (!PuedeUsar(tipo, yo)) throw new InvalidOperationException("Tu rol no puede usar este formato.");
        await using var db = await f.CreateDbContextAsync();
        var r = new FormatoRegistro { Id = id ?? Guid.NewGuid(), Tipo = tipo, UsuarioId = yo.Id, EmpleadoId = empleadoId, Colaborador = colaborador, Periodo = periodo, Datos = JsonSerializer.Serialize(datos, datos.GetType(), Opc) };
        db.FormatosRegistro.Add(r);
        await db.SaveChangesAsync();
        return r.Id;
    }

    public async Task Guardar(Guid id, string tipo, Yo yo, object datos, string colaborador, string periodo, int? empleadoId = null)
    {
        await using var db = await f.CreateDbContextAsync();
        var r = await db.FormatosRegistro.FirstOrDefaultAsync(x => x.Id == id && x.Tipo == tipo);
        if (r is null || !PuedeVer(r, yo)) throw new InvalidOperationException("No tienes permiso para guardar este formato.");
        if (r.Terminado) throw new InvalidOperationException("Este formato ya está terminado; reábrelo para hacer cambios.");
        if (!yo.EsAprobador) empleadoId = yo.Id;
        r.EmpleadoId = empleadoId; r.Colaborador = colaborador; r.Periodo = periodo; r.FechaModificacion = DateTime.Now;
        r.Datos = JsonSerializer.Serialize(datos, datos.GetType(), Opc);
        await db.SaveChangesAsync();
    }

    /// <summary>Marca el formato como terminado o lo reabre (reabrir solo RH, Dirección, Presidencia o Admin).</summary>
    public async Task CambiarEstado(Guid id, string tipo, Yo yo, bool terminar)
    {
        await using var db = await f.CreateDbContextAsync();
        var r = await db.FormatosRegistro.FirstOrDefaultAsync(x => x.Id == id && x.Tipo == tipo);
        if (r is null || !PuedeVer(r, yo)) throw new InvalidOperationException("No tienes permiso para este formato.");
        if (!terminar && !yo.EsAprobador) throw new InvalidOperationException("Solo RH, Dirección o Presidencia pueden reabrirlo.");
        r.Estado = terminar ? EstadosFormato.Terminado : EstadosFormato.EnProceso;
        r.FechaTerminada = terminar ? DateTime.Now : null;
        r.FechaModificacion = DateTime.Now;
        await db.SaveChangesAsync();
    }

    public async Task Eliminar(Guid id, string tipo, Yo yo)
    {
        await using var db = await f.CreateDbContextAsync();
        var r = await db.FormatosRegistro.FirstOrDefaultAsync(x => x.Id == id && x.Tipo == tipo);
        if (r is null || !PuedeVer(r, yo)) return;
        db.FormatosRegistro.Remove(r);
        await db.SaveChangesAsync();
    }
}
