namespace Evaluaciones.Models;

/// Datos generales de una persona. Hoy vienen de un archivo local; después, de InTask.
public record Colaborador(string Id, string Nombre, string Puesto, string Departamento, string JefeInmediato, DateTime? FechaIngreso);
