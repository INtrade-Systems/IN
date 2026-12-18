using Microsoft.Data.SqlClient;

namespace Evaluaciones.Services;

/// Respaldo automático diario de la base EvaluacionesRH (BACKUP DATABASE ... COPY_ONLY, no altera otros respaldos).
/// Config "Respaldos": Activo, Carpeta (ruta VISTA POR SQL SERVER; su cuenta de servicio debe poder escribir), Hora ("HH:mm"), ConservarDias.
public class RespaldoService(IConfiguration cfg, ILogger<RespaldoService> log) : BackgroundService
{
    public string Estado { get; private set; } = "Aún no se ha hecho ningún respaldo desde que arrancó la app.";
    public bool UltimoOk { get; private set; } = true;
    readonly SemaphoreSlim _uno = new(1, 1);

    string Carpeta => cfg["Respaldos:Carpeta"] ?? @"C:\Respaldos\EvaluacionesRH";
    bool Activo => cfg.GetValue("Respaldos:Activo", true);
    TimeOnly Hora => TimeOnly.TryParse(cfg["Respaldos:Hora"], out var h) ? h : new TimeOnly(2, 0);
    int Dias => Math.Max(1, cfg.GetValue("Respaldos:ConservarDias", 14));

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        if (!Activo) { Estado = "Respaldos automáticos desactivados en la configuración."; return; }
        await Task.Delay(TimeSpan.FromSeconds(20), ct).ContinueWith(_ => { });
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var ahora = DateTime.Now;
                var programado = ahora.Date.Add(Hora.ToTimeSpan());
                // Si ya pasó la hora de hoy y todavía no hay respaldo de hoy (app apagada a esa hora), lo hace ya.
                if (ahora >= programado && !HayDeHoy()) await RespaldarAsync("automático");
            }
            catch (Exception ex) { log.LogError(ex, "Fallo en el ciclo de respaldo"); }
            await Task.Delay(TimeSpan.FromMinutes(5), ct).ContinueWith(_ => { });
        }
    }

    bool HayDeHoy()
    {
        try { return Directory.Exists(Carpeta) && Directory.EnumerateFiles(Carpeta, "EvaluacionesRH_" + DateTime.Now.ToString("yyyyMMdd") + "_*.bak").Any(); }
        catch { return false; }
    }

    public async Task<(bool ok, string mensaje)> RespaldarAsync(string origen)
    {
        await _uno.WaitAsync();
        try
        {
            var cs = new SqlConnectionStringBuilder(cfg.GetConnectionString("Evaluaciones"));
            var bd = cs.InitialCatalog;
            if (!string.Equals(bd, "EvaluacionesRH", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Solo se respalda EvaluacionesRH.");
            try { Directory.CreateDirectory(Carpeta); } catch { /* SQL Server puede estar en otro equipo: la carpeta debe existir allá */ }
            var archivo = Path.Combine(Carpeta, $"EvaluacionesRH_{DateTime.Now:yyyyMMdd_HHmmss}.bak");
            await using var cn = new SqlConnection(cs.ConnectionString);
            await cn.OpenAsync();
            foreach (var opciones in new[] { "COPY_ONLY, INIT, CHECKSUM, COMPRESSION", "COPY_ONLY, INIT, CHECKSUM" })
            {
                try
                {
                    await using var cmd = new SqlCommand($"BACKUP DATABASE [EvaluacionesRH] TO DISK = @p WITH {opciones}", cn) { CommandTimeout = 900 };
                    cmd.Parameters.AddWithValue("@p", archivo);
                    await cmd.ExecuteNonQueryAsync();
                    Limpiar();
                    UltimoOk = true; Estado = $"Último respaldo ({origen}): {DateTime.Now:dd/MM/yyyy HH:mm} → {archivo}";
                    log.LogInformation("Respaldo creado: {A}", archivo);
                    return (true, Estado);
                }
                catch (SqlException) when (opciones.Contains("COMPRESSION")) { /* esta edición no comprime: reintenta sin compresión */ }
            }
            throw new InvalidOperationException("No se pudo respaldar.");
        }
        catch (Exception ex)
        {
            UltimoOk = false; Estado = $"FALLÓ el respaldo ({DateTime.Now:dd/MM/yyyy HH:mm}): {ex.Message} Revisa que la carpeta «{Carpeta}» exista y que SQL Server tenga permiso de escritura.";
            log.LogError(ex, "Fallo el respaldo");
            return (false, Estado);
        }
        finally { _uno.Release(); }
    }

    void Limpiar()
    {
        try
        {
            foreach (var f in Directory.EnumerateFiles(Carpeta, "EvaluacionesRH_*.bak"))
                if (File.GetLastWriteTime(f) < DateTime.Now.AddDays(-Dias)) File.Delete(f);
        }
        catch (Exception ex) { log.LogWarning(ex, "No se pudo limpiar respaldos viejos"); }
    }
}
