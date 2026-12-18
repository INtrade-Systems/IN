using System.Text.Json;
using Evaluaciones.Models;

namespace Evaluaciones.Services;

/// Punto de integración con InTask: se crea una implementación que consulte su API y se registra en Program.cs.
public interface IColaboradorProvider
{
    string Origen { get; }
    IEnumerable<Colaborador> Buscar(string texto);
}

/// Mientras no exista la conexión: lee App_Data/colaboradores.json (lista vacía si no existe).
public class JsonColaboradorProvider : IColaboradorProvider
{
    readonly List<Colaborador> _lista;
    public string Origen => "archivo local (sin InTask)";

    public JsonColaboradorProvider(IWebHostEnvironment env)
    {
        var ruta = Path.Combine(env.ContentRootPath, "App_Data", "colaboradores.json");
        _lista = File.Exists(ruta)
            ? JsonSerializer.Deserialize<List<Colaborador>>(File.ReadAllText(ruta)) ?? new()
            : new();
    }

    public IEnumerable<Colaborador> Buscar(string texto) =>
        _lista.Where(c => string.IsNullOrWhiteSpace(texto) || c.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)).Take(20);
}
