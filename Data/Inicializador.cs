using System.Text.Json;
using Evaluaciones.Models;
using Microsoft.EntityFrameworkCore;

namespace Evaluaciones.Data;

public static class Inicializador
{
    /// Crea/actualiza la base y, una sola vez, pasa a SQL Server lo que se había capturado en App_Data/evaluaciones.json.
    public static void Preparar(IServiceProvider sp)
    {
        var env = sp.GetRequiredService<IWebHostEnvironment>();
        using var db = sp.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext();
        db.Database.Migrate();

        var json = Path.Combine(env.ContentRootPath, "App_Data", "evaluaciones.json");
        if (!File.Exists(json) || db.Evaluaciones.Any()) return;
        var viejas = JsonSerializer.Deserialize<List<Evaluacion>>(File.ReadAllText(json)) ?? new();
        db.Evaluaciones.AddRange(viejas);
        db.SaveChanges();
        File.Move(json, json + ".importado", overwrite: true);
    }
}
