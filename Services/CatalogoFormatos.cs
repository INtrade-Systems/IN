namespace Evaluaciones.Services;

public record FormatoInfo(string Codigo, string Titulo, string Descripcion, string Ruta, string Area, string[]? Roles = null, string[]? Vista = null);

/// Para agregar un formato nuevo: crear su página .razor y registrarlo aquí.
public static class CatalogoFormatos
{
    /// Código del documento de la bitácora de salidas: ponerlo aquí cuando se tenga.
    public const string CodigoSalidas = "";

    public static readonly IReadOnlyList<FormatoInfo> Todos = new List<FormatoInfo>
    {
        new("FR-RH-001", "Evaluación anual de desempeño",
            "Evaluación por factores con puntaje, clasificación, objetivos y revisión salarial.",
            "/evaluacion-anual", "Recursos Humanos", new[] { "RH", "Direccion", "Presidencia", "Administrador" },
            new[] { "Datos del colaborador", "Factores de evaluación" }),
        new("FR-RH-002", "Autoevaluación anual",
            "El colaborador reflexiona sobre su desempeño del año: competencias, logros, retos y objetivos.",
            "/autoevaluacion", "Recursos Humanos", null, new[] { "Datos del colaborador", "Competencias y resultados" }),
        new("FR-RH-004", "Dictamen de revisión salarial",
            "Documentación revisada, análisis salarial, propuesta económica y validaciones.",
            "/dictamen-salarial", "Recursos Humanos", new[] { "RH", "Direccion", "Presidencia", "Administrador" },
            new[] { "Datos generales", "Documentación revisada" }),
        new("FR-RH-003", "Bitácora de desempeño anual",
            "Seguimiento trimestral de avances, evidencias, incidencias y compromisos del colaborador.",
            "/bitacora-desempeno", "Recursos Humanos", new[] { "RH", "Direccion", "Presidencia", "Administrador" },
            new[] { "Datos generales", "Seguimiento trimestral" }),
        new(CodigoSalidas, "Bitácora de control de salidas del personal",
            "Registro de cada salida con motivo, horas y tiempo fuera calculado.",
            "/salidas", "Recursos Humanos", null, new[] { "Hoja del día", "Registro de salidas" }),
    };
}
