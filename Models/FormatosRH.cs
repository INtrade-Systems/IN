namespace Evaluaciones.Models;

/// <summary>Un formato de RH capturado (autoevaluación, bitácora de desempeño, dictamen). El contenido va como JSON en Datos.</summary>
public class FormatoRegistro
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Tipo { get; set; } = "";          // FR-RH-002 | FR-RH-003 | FR-RH-004
    public string Colaborador { get; set; } = "";
    public string Periodo { get; set; } = "";
    public int? UsuarioId { get; set; }             // quien lo creó
    public int? EmpleadoId { get; set; }            // a quién pertenece (Usuario.Id), para el expediente
    public string Estado { get; set; } = EstadosFormato.EnProceso;   // En proceso | Terminado
    public DateTime? FechaTerminada { get; set; }
    public bool Terminado => Estado == EstadosFormato.Terminado;
    public string Datos { get; set; } = "{}";
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public DateTime FechaModificacion { get; set; } = DateTime.Now;
}

public static class EstadosFormato
{
    public const string EnProceso = "En proceso";
    public const string Terminado = "Terminado";
}

public static class TiposFormato
{
    public const string Autoevaluacion = "FR-RH-002";
    public const string BitacoraDesempeno = "FR-RH-003";
    public const string Dictamen = "FR-RH-004";
}

// ---------- FR-RH-002 Autoevaluación anual
public class FactorAuto { public string Nombre { get; set; } = ""; public int Porcentaje { get; set; } public int? Calificacion { get; set; } public string Ejemplo { get; set; } = ""; }
public class ObjetivoAuto { public string Objetivo { get; set; } = ""; public string Indicador { get; set; } = ""; public DateTime? Fecha { get; set; } }

public class AutoevaluacionDatos
{
    public string Nombre { get; set; } = ""; public string Puesto { get; set; } = ""; public string Area { get; set; } = ""; public string JefeInmediato { get; set; } = "";
    public DateTime? FechaIngreso { get; set; } public string Periodo { get; set; } = ""; public DateTime? FechaLlenado { get; set; } = DateTime.Today; public DateTime? Aniversario { get; set; }
    public List<FactorAuto> Factores { get; set; } = new()
    {
        new() { Nombre = "Cumplimiento de objetivos y resultados", Porcentaje = 30 },
        new() { Nombre = "Calidad y precisión del trabajo", Porcentaje = 20 },
        new() { Nombre = "Responsabilidad y compromiso", Porcentaje = 15 },
        new() { Nombre = "Competencias y desarrollo profesional", Porcentaje = 15 },
        new() { Nombre = "Trabajo en equipo y valores INtrade", Porcentaje = 10 },
        new() { Nombre = "Iniciativa y aportación de valor", Porcentaje = 10 },
    };
    public List<string> Logros { get; set; } = new() { "", "", "" };
    public string Retos { get; set; } = "";
    public string Habilidades { get; set; } = ""; public string ActividadesAdicionales { get; set; } = "";
    public string Apoyo { get; set; } = ""; public string MejoraPropuesta { get; set; } = "";
    public List<ObjetivoAuto> Objetivos { get; set; } = new() { new(), new(), new() };
    public string Capacitacion { get; set; } = ""; public string Comentarios { get; set; } = "";
    public string FirmaNombre { get; set; } = ""; public DateTime? FirmaFecha { get; set; } public DateTime? RecepcionRH { get; set; }
    /// <summary>Calificación orientativa sobre 100: cada factor (1–5) pesa su porcentaje.</summary>
    public decimal? Total => Factores.All(f => f.Calificacion is >= 1 and <= 5) ? Factores.Sum(f => f.Calificacion!.Value * (decimal)f.Porcentaje / 5m) : null;
}

// ---------- FR-RH-003 Bitácora de desempeño anual
public class DatosGenerales { public string Colaborador { get; set; } = ""; public string Puesto { get; set; } = ""; public string Departamento { get; set; } = ""; public string JefeInmediato { get; set; } = ""; public DateTime? FechaIngreso { get; set; } public DateTime? Aniversario { get; set; } public string Periodo { get; set; } = ""; public DateTime? FechaElaboracion { get; set; } = DateTime.Today; }
public class Trimestre { public string Etiqueta { get; set; } = ""; public DateTime? Fecha { get; set; } public string Avances { get; set; } = ""; public string Evidencia { get; set; } = ""; public string Desviaciones { get; set; } = ""; public string Responsable { get; set; } = ""; }
public class AspectoBit { public string Nombre { get; set; } = ""; public int? T1 { get; set; } public int? T2 { get; set; } public int? T3 { get; set; } public int? T4 { get; set; } }
public class Incidencia { public DateTime? Fecha { get; set; } public string Hecho { get; set; } = ""; public string Impacto { get; set; } = ""; public string Accion { get; set; } = ""; }
public class Compromiso { public string Accion { get; set; } = ""; public string Responsable { get; set; } = ""; public DateTime? Fecha { get; set; } public bool? Cumplido { get; set; } }
public class Validacion { public string Cargo { get; set; } = ""; public string Nombre { get; set; } = ""; public DateTime? Fecha { get; set; } }

public class BitacoraDesempenoDatos
{
    public DatosGenerales General { get; set; } = new();
    public List<Trimestre> Trimestres { get; set; } = new() { new() { Etiqueta = "T1" }, new() { Etiqueta = "T2" }, new() { Etiqueta = "T3" }, new() { Etiqueta = "T4" } };
    public List<AspectoBit> Aspectos { get; set; } = new()
    {
        new() { Nombre = "Productividad" }, new() { Nombre = "Calidad" }, new() { Nombre = "Responsabilidad" },
        new() { Nombre = "Servicio" }, new() { Nombre = "Colaboración" }, new() { Nombre = "Iniciativa" },
    };
    public List<Incidencia> Incidencias { get; set; } = new() { new(), new(), new(), new(), new() };
    public string Fortalezas { get; set; } = "";
    public List<Compromiso> Compromisos { get; set; } = new() { new(), new(), new(), new() };
    public string Resumen { get; set; } = "";
    public List<Validacion> Validaciones { get; set; } = new()
    {
        new() { Cargo = "Jefe inmediato" }, new() { Cargo = "Colaborador" }, new() { Cargo = "Recursos Humanos" },
    };
}

// ---------- FR-RH-004 Dictamen de revisión salarial
public class DocRevisado { public string Documento { get; set; } = ""; public bool? Si { get; set; } public string Observaciones { get; set; } = ""; }

public class DictamenDatos
{
    public DatosGenerales General { get; set; } = new();
    public List<DocRevisado> Documentos { get; set; } = new()
    {
        new() { Documento = "Autoevaluación anual (FR-RH-002)" }, new() { Documento = "Evaluación anual (FR-RH-001)" },
        new() { Documento = "Bitácora anual (FR-RH-003)" }, new() { Documento = "Indicadores y resultados" },
        new() { Documento = "Historial salarial y tabulador" },
    };
    public bool CalifManual { get; set; }   // true si la calificación se escribió a mano (ya no se recalcula sola)
    public string Calificacion { get; set; } = ""; public string Clasificacion { get; set; } = ""; public string Logros { get; set; } = "";
    public string AreasOportunidad { get; set; } = ""; public string RecomendacionJefe { get; set; } = "";
    public decimal? SueldoActual { get; set; } public string Periodicidad { get; set; } = ""; public DateTime? FechaUltimoAjuste { get; set; }
    public string Banda { get; set; } = ""; public string PosicionBanda { get; set; } = ""; public string AjustesPrevios { get; set; } = "";
    public bool? EquidadRevisada { get; set; } public bool? PresupuestoDisponible { get; set; } public bool? ResponsabilidadesAdicionales { get; set; }
    public decimal? IncrementoPct { get; set; } public decimal? CostoAnual { get; set; } public DateTime? FechaEfectiva { get; set; }
    public decimal? BandaMin { get; set; } public decimal? BandaMax { get; set; }
    /// <summary>Dónde cae el sueldo actual dentro de la banda salarial (calculado).</summary>
    public string PosicionBandaCalc => SueldoActual is not decimal s || BandaMin is not decimal mn || BandaMax is not decimal mx || mx <= mn ? ""
        : s < mn ? "Por debajo de la banda" : s > mx ? "Por encima de la banda" : $"Dentro de la banda · {Math.Round((s - mn) / (mx - mn) * 100, 0)} % del rango";
    /// <summary>Incremento por periodo × pagos al año (solo sueldo, sin prestaciones ni cargas).</summary>
    public decimal? CostoAnualCalc => IncrementoPeriodo is decimal i ? Math.Round(i * CalculosRH.PagosPorAnio(Periodicidad), 2) : null;
    public decimal? IncrementoPeriodo => SueldoActual is decimal s && IncrementoPct is decimal p ? Math.Round(s * p / 100m, 2) : null;
    public decimal? NuevoSueldo => SueldoActual is decimal s && IncrementoPeriodo is decimal i ? s + i : null;
    public string Justificacion { get; set; } = "";
    public string Recomendacion { get; set; } = "";   // Recomendar | NoRecomendar | Posponer
    public int? MesesRevaluar { get; set; } public string Motivos { get; set; } = "";
    public List<Validacion> Validaciones { get; set; } = new()
    {
        new() { Cargo = "Jefe inmediato (recomendación)" }, new() { Cargo = "Recursos Humanos (validación)" },
        new() { Cargo = "Dirección del área" }, new() { Cargo = "Administración y Finanzas" },
    };
}
