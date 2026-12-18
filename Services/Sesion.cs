using System.Security.Claims;

namespace Evaluaciones.Services;

public record Yo(int Id, string Nombre, string Rol, string Correo)
{
    public static Yo De(ClaimsPrincipal u) => new(
        int.TryParse(u.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0,
        u.Identity?.Name ?? "", u.FindFirstValue(ClaimTypes.Role) ?? "", u.FindFirstValue(ClaimTypes.Email) ?? "");
    public bool EsAprobador => Rol is Models.Roles.RH or Models.Roles.Direccion or Models.Roles.Presidencia or Models.Roles.Administrador;
}
