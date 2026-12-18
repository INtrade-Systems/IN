namespace Evaluaciones.Models;

public class SalidaPersonal
{
    public int Id { get; set; }                       // Folio consecutivo automático
    public DateTime Fecha { get; set; } = DateTime.Today;
    public string Colaborador { get; set; } = "";
    public string AreaPuesto { get; set; } = "";
    public string Motivo { get; set; } = "";
    public string Detalle { get; set; } = "";
    public TimeOnly? HoraSalida { get; set; }
    public TimeOnly? HoraRegreso { get; set; }
    public int? TiempoFueraMin { get; set; }
    public int? TiempoSolicitadoMin { get; set; }
    public TimeOnly? HoraEstimadaRegreso { get; set; }
    public int? DiferenciaMin { get; set; }           // tiempo fuera − tiempo solicitado
    public string Estado { get; set; } = "";          // A tiempo | Excedió | Regresó antes | Fuera | (vacío)
    // Solicitud de permiso
    public int? SolicitanteId { get; set; }
    public string EstatusSolicitud { get; set; } = "Aprobada";   // Pendiente | Aprobada | Rechazada (las capturadas por RH/Dirección nacen aprobadas)
    public string AprobadorRol { get; set; } = "";               // RH | Direccion
    public int? ResueltaPorId { get; set; }
    public DateTime? FechaSolicitud { get; set; }
    public DateTime? FechaResolucion { get; set; }

    /// <summary>Retardo: "" (sin retardo) | Pendiente (RH, Dirección o Presidencia deben dictaminar) | Sin sanción | Sanción.</summary>
    public string RetardoEstado { get; set; } = "";
    public DateTime? RetardoFecha { get; set; }
    public string RetardoNotas { get; set; } = "";
    public int? RetardoResueltoPorId { get; set; }
    public DateTime? RetardoResueltoFecha { get; set; }
    public DateTime? NoRegresoAvisado { get; set; }
    public string Observaciones { get; set; } = "";
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaModificacion { get; set; }

    public bool RegresoInvalido => HoraSalida is TimeOnly s && HoraRegreso is TimeOnly r && r < s;

    public int? MinutosFuera => HoraSalida is TimeOnly s && HoraRegreso is TimeOnly r && r >= s
        ? (int)(r - s).TotalMinutes : null;

    public string TiempoFuera => MinutosFuera is int m ? $"{m / 60} h {m % 60} min"
        : HoraSalida is not null && HoraRegreso is null ? "Fuera" : "";

    // Tiempo solicitado ↔ hora estimada de regreso: al llenar uno se calcula el otro.
    public void CalcularEstimada() { if (HoraSalida is TimeOnly s && TiempoSolicitadoMin is int m) HoraEstimadaRegreso = s.AddMinutes(m); }
    public void CalcularSolicitado()
    {
        if (HoraSalida is TimeOnly s && HoraEstimadaRegreso is TimeOnly e) TiempoSolicitadoMin = e >= s ? (int)(e - s).TotalMinutes : null;
    }

    /// Calcula y deja listos para guardar la diferencia y el estado.
    public void Evaluar()
    {
        DiferenciaMin = null;
        if (HoraSalida is null) { Estado = ""; return; }
        if (HoraRegreso is null) { Estado = "Fuera"; return; }
        if (TiempoSolicitadoMin is not int sol || MinutosFuera is not int fuera) { Estado = ""; return; }
        // Se compara con segundos: la hora de salida empieza en :00 y cualquier segundo después del tiempo pedido ya es retardo.
        var seg = (HoraRegreso!.Value - HoraSalida!.Value).TotalSeconds - sol * 60.0;
        // Tiempo fuera redondeado igual que la diferencia, para que siempre cuadre: fuera = pedido + diferencia.
        if (seg > 0) { DiferenciaMin = (int)Math.Ceiling(seg / 60.0); Estado = "Excedió"; }
        else if (seg <= -60) { DiferenciaMin = -(int)(-seg / 60.0); Estado = "Regresó antes"; }
        else { DiferenciaMin = 0; Estado = "A tiempo"; }
        TiempoFueraMin = sol + DiferenciaMin;
    }

    /// Minutos que lleva pasada la hora estimada (solo si sigue fuera).
    public int? MinutosVencidos(DateTime ahora)
    {
        if (HoraRegreso is not null || HoraEstimadaRegreso is not TimeOnly e) return null;
        var m = (int)(ahora - (Fecha.Date + e.ToTimeSpan())).TotalMinutes;
        return m > 0 ? m : null;
    }

    public string TextoEstado(DateTime ahora) => Estado switch
    {
        "A tiempo" => "A tiempo",
        "Excedió" => $"Excedió {DiferenciaMin} min",
        "Regresó antes" => $"Regresó antes {-DiferenciaMin} min",
        "Fuera" => MinutosVencidos(ahora) is int v ? $"Fuera – excedido {v} min" : "Fuera",
        _ => "",
    };

    public bool EsExcedido(DateTime ahora) => Estado == "Excedió" || (Estado == "Fuera" && MinutosVencidos(ahora) is not null);
}
