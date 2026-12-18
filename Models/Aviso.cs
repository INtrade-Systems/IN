namespace Evaluaciones.Models;

/// Comunicado de la portada. Lo publican RH, Dirección, Presidencia o el Administrador.
public class Aviso
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public string Texto { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.Now;
    public int AutorId { get; set; }
    public string AutorNombre { get; set; } = "";
    public bool Fijo { get; set; }
}
