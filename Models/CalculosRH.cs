using System.Globalization;

namespace Evaluaciones.Models;

/// Cálculos que piden los formatos de RH (aniversario, periodo, antigüedad, clasificación, periodicidad de pago).
public static class CalculosRH
{
    public static DateTime Fecha(int y, int m, int d) => new(y, m, Math.Min(d, DateTime.DaysInMonth(y, m)));

    /// Próximo aniversario laboral: el primero que cae DESPUÉS de la fecha de referencia (llenado/elaboración/evaluación).
    /// Ej.: ingreso 03/09, hoy 11/12/2026 → 03/09/2027; en diciembre de 2027 → 03/09/2028.
    public static DateTime? Aniversario(DateTime? ingreso, DateTime? referencia)
    {
        if (ingreso is not DateTime i) return null;
        var r = (referencia ?? DateTime.Today).Date;
        var a = Fecha(r.Year, i.Month, i.Day);
        return a <= r ? Fecha(r.Year + 1, i.Month, i.Day) : a;
    }

    public static string Periodo(DateTime? aniversario) => aniversario is DateTime a ? $"{a.Year - 1}-{a.Year}" : "";

    public static string Antiguedad(DateTime? desde, DateTime? hasta = null)
    {
        if (desde is not DateTime d) return "";
        var h = hasta ?? DateTime.Today;
        if (h < d) return "";
        var meses = (h.Year - d.Year) * 12 + h.Month - d.Month - (h.Day < d.Day ? 1 : 0);
        var a = meses / 12; var m = meses % 12;
        var t = new List<string>();
        if (a > 0) t.Add(a == 1 ? "1 año" : a + " años");
        if (m > 0) t.Add(m == 1 ? "1 mes" : m + " meses");
        return t.Count == 0 ? "menos de 1 mes" : string.Join(" ", t);
    }

    public static string Clasificacion(decimal p) => p switch
    {
        >= 90 => "Sobresaliente", >= 80 => "Muy bueno", >= 70 => "Satisfactorio", >= 60 => "Requiere mejora", _ => "Insatisfactorio",
    };

    public static decimal? Numero(string? s) =>
        decimal.TryParse((s ?? "").Replace("$", "").Replace(",", "").Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var v) ? v : null;

    public static int PagosPorAnio(string? periodicidad)
    {
        var p = (periodicidad ?? "").ToLowerInvariant();
        return p.Contains("quincen") ? 24 : p.Contains("catorc") ? 26 : p.Contains("seman") ? 52 : p.Contains("anual") ? 1 : 12;
    }
}
