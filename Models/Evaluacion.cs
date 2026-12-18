using System.Text.Json.Serialization;

namespace Evaluaciones.Models;

public class Factor
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public decimal Peso { get; set; }
    public string Indicadores { get; set; } = "";
    public int? Calif { get; set; }   // 1-5

    [JsonIgnore] public decimal Puntos => Calif is int c ? Math.Round(c / 5m * Peso, 2) : 0;
}

public class Objetivo
{
    public int Id { get; set; }
    public string Descripcion { get; set; } = "";
    public string Meta { get; set; } = "";
    public DateTime? Fecha { get; set; }
}

public class Firma
{
    public int Id { get; set; }
    public string Rol { get; set; } = "";
    public string Nombre { get; set; } = "";
    public DateTime? Fecha { get; set; }
}

public class Archivo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Tipo { get; set; } = "";
    public byte[] Datos { get; set; } = Array.Empty<byte>();
    [JsonIgnore] public bool EsImagen => Tipo.StartsWith("image/");
    [JsonIgnore] public string DataUri => $"data:{Tipo};base64,{Convert.ToBase64String(Datos)}";
}

public class Evaluacion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int? EmpleadoId { get; set; }   // a quién pertenece (Usuario.Id), para el expediente
    public string? ColaboradorId { get; set; }   // id del colaborador en InTask (cuando exista la conexión)

    // 01 Datos generales
    public string Colaborador { get; set; } = "";
    public string Puesto { get; set; } = "";
    public string Departamento { get; set; } = "";
    public string JefeInmediato { get; set; } = "";
    public DateTime? FechaIngreso { get; set; }
    public DateTime FechaEvaluacion { get; set; } = DateTime.Today;

    // 03
    public static List<Factor> FactoresBase() => new()
    {
        new() { Nombre = "Cumplimiento de objetivos y resultados", Peso = 30, Indicadores = "Metas, indicadores, entregables y productividad" },
        new() { Nombre = "Calidad y precisión del trabajo", Peso = 20, Indicadores = "Errores, retrabajos, exactitud y procedimientos" },
        new() { Nombre = "Responsabilidad y compromiso", Peso = 15, Indicadores = "Seguimiento, autonomía y confiabilidad" },
        new() { Nombre = "Competencias y desarrollo profesional", Peso = 15, Indicadores = "Dominio técnico, aprendizaje y adaptación" },
        new() { Nombre = "Trabajo en equipo y valores INtrade", Peso = 10, Indicadores = "Colaboración, responsabilidad, calidad, integridad y honor" },
        new() { Nombre = "Iniciativa y aportación de valor", Peso = 10, Indicadores = "Mejoras, solución de problemas y eficiencia" },
    };
    public List<Factor> Factores { get; set; } = new();   // vacío: EF los rellena; Nueva() trae los del formato
    public string Evidencias { get; set; } = "";

    // 05
    public string Logros { get; set; } = "";
    public string AreasOportunidad { get; set; } = "";
    public string Capacitacion { get; set; } = "";

    // 06
    public List<Objetivo> Objetivos { get; set; } = new();

    // 07
    public decimal? SueldoActual { get; set; }
    public DateTime? UltimoAjuste { get; set; }
    public string Tabulador { get; set; } = "";
    public bool? EquidadRevisada { get; set; }
    public decimal? IncrementoPct { get; set; }
    public decimal? MontoPropuesto { get; set; }
    public bool? DisponibilidadPresupuestal { get; set; }
    public string Recomendacion { get; set; } = "";   // Incremento | Sin incremento | Revaluar
    public int? MesesRevaluar { get; set; }
    public string Justificacion { get; set; } = "";

    // 08
    public List<Firma> Firmas { get; set; } = new();
    [JsonIgnore] public List<Archivo> Archivos { get; set; } = new();
    public static List<Firma> FirmasBase() => new()
    {
        new() { Rol = "Jefe inmediato" }, new() { Rol = "Recursos Humanos" },
        new() { Rol = "Dirección del área" }, new() { Rol = "Dirección General / Presidencia" },
    };

    /// Evaluación en blanco con los factores, objetivos y firmas del formato.
    public static Evaluacion Nueva() => new()
    {
        Factores = FactoresBase(),
        Objetivos = new() { new(), new(), new(), new() },
        Firmas = FirmasBase(),
    };
    public string Resolucion { get; set; } = "";      // Aprobado | Modificado | No aprobado
    public decimal? IncrementoAutorizado { get; set; }
    public DateTime? FechaEfectiva { get; set; }
    public DateTime? FechaRetroalimentacion { get; set; }
    public string AcuseNombre { get; set; } = "";
    public DateTime? AcuseFecha { get; set; }

    // 09
    public string Observaciones { get; set; } = "";

    // Estado y resultado congelado al marcar como terminada
    public string Estado { get; set; } = "Borrador";   // Borrador | Terminada
    public DateTime? FechaTerminada { get; set; }
    public decimal? TotalFinal { get; set; }
    public string? ClasificacionFinal { get; set; }
    public DateTime? PeriodoDesdeFinal { get; set; }
    public DateTime? PeriodoHastaFinal { get; set; }
    public decimal? NuevoSueldoFinal { get; set; }
    [JsonIgnore] public bool Terminada => Estado == "Terminada";

    // ---------- Cálculos ----------
    static DateTime Fecha(int y, int m, int d) => new(y, m, Math.Min(d, DateTime.DaysInMonth(y, m)));

    /// Próximo aniversario laboral después de la fecha de evaluación (mismo criterio que las demás hojas).
    [JsonIgnore] public DateTime? Aniversario => CalculosRH.Aniversario(FechaIngreso, FechaEvaluacion);
    [JsonIgnore] public DateTime? PeriodoDesde => Aniversario is DateTime a ? Fecha(a.Year - 1, a.Month, a.Day) : null;
    [JsonIgnore] public DateTime? PeriodoHasta => Aniversario;

    [JsonIgnore] public decimal PesoTotal => Factores.Sum(f => f.Peso);
    [JsonIgnore] public decimal PuntuacionTotal => Factores.Sum(f => f.Puntos);
    [JsonIgnore] public bool Completa => Factores.All(f => f.Calif.HasValue);

    [JsonIgnore] public string Clasificacion => PuntuacionTotal switch
    {
        >= 90 => "Sobresaliente",
        >= 80 => "Muy bueno",
        >= 70 => "Satisfactorio",
        >= 60 => "Requiere mejora",
        _ => "Insatisfactorio",
    };

    [JsonIgnore] public decimal? NuevoSueldo => SueldoActual is decimal s ? s + (MontoPropuesto ?? 0) : null;
    [JsonIgnore] public decimal? SueldoAutorizado => SueldoActual is decimal s && IncrementoAutorizado is decimal p ? Math.Round(s * (1 + p / 100), 2) : null;

    [JsonIgnore] public string Sugerencia => !Completa || PesoTotal != 100 ? "" :
        PuntuacionTotal >= 80 ? "Proponer incremento por mérito" :
        PuntuacionTotal >= 70 ? "A criterio de RH / Dirección" : "Sin incremento por mérito / Revaluar";

    public void CambioPct()   { if (SueldoActual is decimal s && IncrementoPct is decimal p) MontoPropuesto = Math.Round(s * p / 100, 2); }
    public void CambioMonto() { if (SueldoActual is decimal s && s > 0 && MontoPropuesto is decimal m) IncrementoPct = Math.Round(m / s * 100, 2); }
}
