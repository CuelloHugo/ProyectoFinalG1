using Servicios.Dto;

namespace Servicios.Interfaz
{
    public interface ITicketSoporteService
    {
        // ═══════════════════════════════════════════════════════════════
  // OPERACIONES DE CLIENTE
        // ═══════════════════════════════════════════════════════════════
        
        /// <summary>
/// Crea un nuevo ticket de soporte
        /// </summary>
   Task<(bool success, int ticketId, string message)> CrearTicketAsync(int clienteId, CrearTicketDto model);
        
        /// <summary>
        /// Obtiene los tickets del cliente
    /// </summary>
        Task<IEnumerable<TicketListadoDto>> ObtenerTicketsClienteAsync(int clienteId);
        
        // ═══════════════════════════════════════════════════════════════
        // OPERACIONES DE SOPORTE (Analista/SuperAdmin)
   // ═══════════════════════════════════════════════════════════════
    
      /// <summary>
        /// Obtiene todos los tickets para el equipo de soporte
        /// </summary>
  Task<IEnumerable<TicketListadoDto>> ObtenerTicketsSoporteAsync();
        
    /// <summary>
  /// Obtiene tickets asignados a un analista específico
   /// </summary>
 Task<IEnumerable<TicketListadoDto>> ObtenerTicketsPorAnalistaAsync(int analistaId);
        
        /// <summary>
        /// Asigna un ticket a un analista
        /// </summary>
      Task<(bool success, string message)> AsignarTicketAsync(int ticketId, int analistaId);
      
        /// <summary>
 /// Cambia el estado de un ticket
        /// </summary>
        Task<(bool success, string message)> CambiarEstadoAsync(int ticketId, string nuevoEstado);
        
     // ═══════════════════════════════════════════════════════════════
        // OPERACIONES COMUNES (MENSAJERÍA)
      // ═══════════════════════════════════════════════════════════════
        
        /// <summary>
 /// Obtiene el detalle completo de un ticket con todos sus mensajes
        /// </summary>
        Task<TicketDetalleDto?> ObtenerDetalleTicketAsync(int ticketId);
  
     /// <summary>
        /// Envía un mensaje en un ticket
        /// </summary>
 Task<(bool success, string message, MensajeTicketItemDto? mensajeEnviado)> EnviarMensajeAsync(int usuarioId, MensajeTicketDto model);
    
        /// <summary>
        /// Cierra un ticket
      /// </summary>
        Task<(bool success, string message)> CerrarTicketAsync(int ticketId);
        
        /// <summary>
    /// Marca los mensajes de un ticket como leídos
        /// </summary>
     Task<(bool success, int mensajesActualizados)> MarcarMensajesLeidosAsync(int ticketId, int usuarioId);
        
        /// <summary>
    /// Obtiene el conteo de mensajes no leídos para un usuario
        /// </summary>
 Task<ConteoMensajesDto> ObtenerConteoMensajesNoLeidosAsync(int usuarioId);
        
        /// <summary>
        /// Obtiene estadísticas de soporte
      /// </summary>
  Task<EstadisticasSoporteDto> ObtenerEstadisticasAsync();
 }
}
