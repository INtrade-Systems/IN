using System.Security.Cryptography;

namespace Evaluaciones.Services;

/// Contraseñas con PBKDF2-SHA256 y sal aleatoria. Nunca se guarda la contraseña.
public static class Seguridad
{
    const int Iteraciones = 200_000;

    public static string Hash(string password)
    {
        var sal = RandomNumberGenerator.GetBytes(16);
        var h = Rfc2898DeriveBytes.Pbkdf2(password, sal, Iteraciones, HashAlgorithmName.SHA256, 32);
        return $"{Iteraciones}.{Convert.ToBase64String(sal)}.{Convert.ToBase64String(h)}";
    }

    public static bool Verificar(string password, string guardado)
    {
        var p = guardado.Split('.');
        if (p.Length != 3 || !int.TryParse(p[0], out var it)) return false;
        var h = Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(p[1]), it, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(h, Convert.FromBase64String(p[2]));
    }
}
