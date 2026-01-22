using System;
using System.Text.Json.Serialization;

namespace Servicios.Dto
{
    // ═══════════════════════════════════════════════════════════════
    // DTOs PARA CREAR TICKETS
    // ═══════════════════════════════════════════════════════════════
    
    public class CrearTicketDto
    {
        public string Asunto { get; set; } = string.Empty;
        public string MensajeInicial { get; set; } = string.Empty;
        public string? Categoria { get; set; } = "General";
        public string? Prioridad { get; set; } = "Normal";
    }

    public class MensajeTicketDto
 {
        public int TicketId { get; set; }
        public string Mensaje { get; set; } = string.Empty;
    }

    // ═══════════════════════════════════════════════════════════════
    // DTOs PARA LISTAR TICKETS
    // ═══════════════════════════════════════════════════════════════

    public class TicketListadoDto
    {
        public int Id { get; set; }
        public string Asunto { get; set; } = string.Empty;
   public string Estado { get; set; } = string.Empty;
        public string Categoria { get; set; } = "General";
        public string Prioridad { get; set; } = "Normal";
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        
        [JsonPropertyName("clienteNombreCompleto")]
        public string ClienteNombreCompleto => $"{Nombre} {Apellido}".Trim();
        
        public int ClienteId { get; set; }
    public DateTime FechaCreacion { get; set; }
        public DateTime? FechaUltimoMensaje { get; set; }
        public int TotalMensajes { get; set; }
  public bool TieneMensajesNoLeidos { get; set; }

        // Analista asignado (si hay)
        public int? AnalistaAsignadoId { get; set; }
        public string? AnalistaAsignadoNombre { get; set; }

    [JsonPropertyName("fechaCreacionFormateada")]
        public string FechaCreacionFormateada => FechaCreacion.ToString("dd/MM/yyyy HH:mm");

        [JsonPropertyName("fechaUltimoMensajeFormateada")]
     public string? FechaUltimoMensajeFormateada => FechaUltimoMensaje?.ToString("dd/MM/yyyy HH:mm");

        [JsonPropertyName("estadoIcono")]
        public string EstadoIcono => Estado switch
        {
    "Abierto" => "🟢",
     "EnProceso" => "🟡",
   "Cerrado" => "🔴",
      "Resuelto" => "✅",
   _ => "⚪"
    };

     [JsonPropertyName("estadoColor")]
    public string EstadoColor => Estado switch
     {
            "Abierto" => "#22c55e", // verde
            "EnProceso" => "#eab308",  // amarillo
     "Cerrado" => "#ef4444",      // rojo
 "Resuelto" => "#3b82f6",     // azul
            _ => "#6b7280"     // gris
        };

        [JsonPropertyName("prioridadIcono")]
      public string PrioridadIcono => Prioridad switch
      {
       "Urgente" => "🔴",
         "Alta" => "🟠",
     "Normal" => "🟡",
 "Baja" => "🟢",
            _ => "⚪"
  };

    [JsonPropertyName("estaAsignado")]
      public bool EstaAsignado => AnalistaAsignadoId.HasValue;

        [JsonPropertyName("tiempoTranscurrido")]
        public string TiempoTranscurrido
   {
   get
       {
                var diff = DateTime.UtcNow - FechaCreacion;
    if (diff.TotalMinutes < 60)
    return $"hace {(int)diff.TotalMinutes} min";
                if (diff.TotalHours < 24)
   return $"hace {(int)diff.TotalHours} horas";
         if (diff.TotalDays < 7)
     return $"hace {(int)diff.TotalDays} días";
 return FechaCreacionFormateada;
            }
        }
    }

  // ═══════════════════════════════════════════════════════════════
    // DTOs PARA DETALLE DE TICKET
    // ═══════════════════════════════════════════════════════════════

 public class TicketDetalleDto
    {
      public int Id { get; set; }
        public string Asunto { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string Categoria { get; set; } = "General";
        public string Prioridad { get; set; } = "Normal";
public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public string? ClienteEmail { get; set; }
    public DateTime FechaCreacion { get; set; }
        public DateTime? FechaCierre { get; set; }

        // Analista asignado
        public int? AnalistaAsignadoId { get; set; }
        public string? AnalistaAsignadoNombre { get; set; }

    // Mensajes del ticket
      public List<MensajeTicketItemDto> Mensajes { get; set; } = new();

        [JsonPropertyName("fechaCreacionFormateada")]
     public string FechaCreacionFormateada => FechaCreacion.ToString("dd/MM/yyyy HH:mm");

        [JsonPropertyName("fechaCierreFormateada")]
        public string? FechaCierreFormateada => FechaCierre?.ToString("dd/MM/yyyy HH:mm");

   [JsonPropertyName("puedeResponder")]
        public bool PuedeResponder => Estado != "Cerrado" && Estado != "Resuelto";

        [JsonPropertyName("totalMensajes")]
        public int TotalMensajes => Mensajes.Count;

    [JsonPropertyName("estadoIcono")]
 public string EstadoIcono => Estado switch
        {
            "Abierto" => "🟢",
            "EnProceso" => "🟡",
            "Cerrado" => "🔴",
          "Resuelto" => "✅",
            _ => "⚪"
        };

        [JsonPropertyName("estaAsignado")]
    public bool EstaAsignado => AnalistaAsignadoId.HasValue;
    }

    public class MensajeTicketItemDto
    {
 public int Id { get; set; }
        public int UsuarioId { get; set; }
 public string UsuarioNombre { get; set; } = string.Empty;
        public string? UsuarioRol { get; set; }
        public bool EsCliente { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public DateTime FechaEnvio { get; set; }
     public bool Leido { get; set; }

        [JsonPropertyName("fechaEnvioFormateada")]
public string FechaEnvioFormateada => FechaEnvio.ToString("dd/MM/yyyy HH:mm");

        [JsonPropertyName("horaEnvio")]
        public string HoraEnvio => FechaEnvio.ToString("HH:mm");

  [JsonPropertyName("tipoRemitente")]
        public string TipoRemitente => EsCliente ? "Cliente" : (UsuarioRol ?? "Soporte");

        [JsonPropertyName("avatarInicial")]
   public string AvatarInicial => !string.IsNullOrEmpty(UsuarioNombre)
     ? UsuarioNombre[0].ToString().ToUpper()
            : "?";

[JsonPropertyName("colorAvatar")]
        public string ColorAvatar => EsCliente ? "#3b82f6" : (UsuarioRol == "SuperAdmin" ? "#8b5cf6" : "#10b981");

        [JsonPropertyName("alineacion")]
      public string Alineacion => EsCliente ? "right" : "left";

        [JsonPropertyName("tiempoTranscurrido")]
        public string TiempoTranscurrido
        {
 get
      {
           var diff = DateTime.UtcNow - FechaEnvio;
  if (diff.TotalMinutes < 1)
         return "ahora";
    if (diff.TotalMinutes < 60)
               return $"hace {(int)diff.TotalMinutes} min";
         if (diff.TotalHours < 24)
       return $"hace {(int)diff.TotalHours} horas";
return FechaEnvioFormateada;
            }
    }
    }

    // ═══════════════════════════════════════════════════════════════
    // DTOs PARA ACCIONES DE SOPORTE
    // ═══════════════════════════════════════════════════════════════

    public class AsignarTicketDto
    {
        public int TicketId { get; set; }
    public int AnalistaId { get; set; }
}

public class CambiarEstadoTicketDto
 {
 public int TicketId { get; set; }
        public string NuevoEstado { get; set; } = string.Empty; // Abierto, EnProceso, Resuelto, Cerrado
    }

public class RespuestaRapidaDto
    {
        public int TicketId { get; set; }
        public string TipoRespuesta { get; set; } = string.Empty; // "recibido", "proceso", "info_adicional", "resuelto"
    }

 // ═══════════════════════════════════════════════════════════════
    // DTOs PARA ESTADÍSTICAS DE SOPORTE
    // ═══════════════════════════════════════════════════════════════

    public class EstadisticasSoporteDto
    {
        public int TicketsAbiertos { get; set; }
        public int TicketsEnProceso { get; set; }
        public int TicketsResueltos { get; set; }
    public int TicketsCerrados { get; set; }
     public int TotalTickets { get; set; }
     public int TicketsHoy { get; set; }
        public int TicketsSinAsignar { get; set; }
        public double TiempoPromedioRespuestaHoras { get; set; }

 [JsonPropertyName("ticketsActivos")]
        public int TicketsActivos => TicketsAbiertos + TicketsEnProceso;

        [JsonPropertyName("porcentajeResueltos")]
        public double PorcentajeResueltos => TotalTickets > 0 
            ? Math.Round((double)(TicketsResueltos + TicketsCerrados) / TotalTickets * 100, 1) 
    : 0;

        [JsonPropertyName("tiempoPromedioFormateado")]
        public string TiempoPromedioFormateado => TiempoPromedioRespuestaHoras < 1 
            ? $"{(int)(TiempoPromedioRespuestaHoras * 60)} min" 
: $"{TiempoPromedioRespuestaHoras:F1} horas";
  }

    // ═══════════════════════════════════════════════════════════════
    // DTOs PARA NOTIFICACIONES DE SOPORTE
    // ═══════════════════════════════════════════════════════════════

    public class NotificacionSoporteDto
    {
        public int TicketId { get; set; }
   public string Tipo { get; set; } = string.Empty; // NuevoTicket, NuevoMensaje, TicketAsignado, etc.
        public string Mensaje { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public int? UsuarioDestinoId { get; set; }
    }

    // ═══════════════════════════════════════════════════════════════
    // DTOs PARA CONTEO DE MENSAJES NO LEÍDOS
    // ═══════════════════════════════════════════════════════════════

    public class ConteoMensajesDto
    {
      public int TotalNoLeidos { get; set; }
        public int TicketsConMensajesNuevos { get; set; }
    }
}
