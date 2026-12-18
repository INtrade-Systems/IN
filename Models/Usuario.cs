namespace Evaluaciones.Models;

public static class Roles
{
    public const string Empleado = "Empleado";
    public const string RH = "RH";
    public const string Direccion = "Direccion";
    public const string Presidencia = "Presidencia";
    public const string Administrador = "Administrador";
    public static readonly string[] Todos = { Empleado, RH, Direccion, Presidencia, Administrador };
    public const string DominioCorreo = "@intradesystem.com";
}

public class Usuario
{
    public int Id { get; set; }
    public string Correo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string AreaPuesto { get; set; } = "";
    public string Rol { get; set; } = Roles.Empleado;
    public string PasswordHash { get; set; } = "";
    public bool Activo { get; set; } = true;
    public int IntentosFallidos { get; set; }
    public DateTime? BloqueadoHasta { get; set; }
    public string? CodigoRestablecer { get; set; }
    public DateTime? RestablecerVence { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
}

public class Notificacion
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string Titulo { get; set; } = "";
    public string Mensaje { get; set; } = "";
    public string Enlace { get; set; } = "";
    public bool Leida { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
}

/// <summary>Registro que aún no se confirma por correo. Solo cuando se confirma se crea el Usuario.</summary>
public class RegistroPendiente
{
    public int Id { get; set; }
    public string Correo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string AreaPuesto { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string CodigoHash { get; set; } = "";
    public DateTime Vence { get; set; }
}
