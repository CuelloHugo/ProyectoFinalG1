using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Servicios.Dto;
using Servicios.Interfaz;
using System.Security.Claims;

namespace ProyectoFinalG1.Controllers
{
    /// <summary>
    /// Controlador para el Centro de Soporte
/// Permite comunicación Cliente ↔ Analista ↔ SuperAdmin
 /// </summary>
    [Route("api/soporte")]
    [ApiController]
    [Authorize]
    public class TicketsSoporteController : ControllerBase
    {
        private readonly ITicketSoporteService _service;

      public TicketsSoporteController(ITicketSoporteService service)
        {
       _service = service;
     }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetUserRole() => User.FindFirstValue(ClaimTypes.Role) ?? "Cliente";

 // ═══════════════════════════════════════════════════════════════
        // ENDPOINTS PARA CLIENTES
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Crear un nuevo ticket de soporte (Cliente)
        /// </summary>
        /// <remarks>
   /// Ejemplo de request:
        /// POST /api/soporte/tickets
        /// {
        ///     "asunto": "Problema con mi préstamo",
    ///     "mensajeInicial": "No puedo ver mis cuotas pendientes",
  ///     "categoria": "Préstamos",
      ///     "prioridad": "Alta"
        /// }
        /// </remarks>
        [HttpPost("tickets")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> CrearTicket([FromBody] CrearTicketDto model)
     {
 var userId = GetUserId();

     if (string.IsNullOrWhiteSpace(model.Asunto))
    return BadRequest(new { success = false, message = "El asunto es requerido." });

       if (string.IsNullOrWhiteSpace(model.MensajeInicial))
       return BadRequest(new { success = false, message = "El mensaje inicial es requerido." });

         var (success, ticketId, message) = await _service.CrearTicketAsync(userId, model);

  return success
? Ok(new { success = true, ticketId, message })
        : BadRequest(new { success = false, message });
        }

        /// <summary>
      /// Obtener mis tickets (Cliente)
     /// </summary>
        /// <remarks>
      /// GET /api/soporte/mis-tickets
        /// Retorna todos los tickets creados por el cliente autenticado
    /// </remarks>
        [HttpGet("mis-tickets")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> ObtenerMisTickets()
        {
       var userId = GetUserId();
            var tickets = await _service.ObtenerTicketsClienteAsync(userId);
     return Ok(new { success = true, data = tickets, total = tickets.Count() });
  }

  // ═══════════════════════════════════════════════════════════════
      // ENDPOINTS PARA SOPORTE (Analista/SuperAdmin)
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Obtener todos los tickets (Analista/SuperAdmin)
        /// </summary>
        /// <remarks>
        /// GET /api/soporte/tickets
        /// Retorna todos los tickets del sistema para el equipo de soporte
        /// </remarks>
    [HttpGet("tickets")]
        [Authorize(Roles = "Analista,SuperAdmin")]
        public async Task<IActionResult> ObtenerTodosLosTickets()
        {
     var tickets = await _service.ObtenerTicketsSoporteAsync();
          return Ok(new { success = true, data = tickets, total = tickets.Count() });
  }

    /// <summary>
  /// Obtener tickets asignados a mí (Analista)
        /// </summary>
        /// <remarks>
  /// GET /api/soporte/mis-asignados
        /// Retorna tickets asignados al analista autenticado
        /// </remarks>
  [HttpGet("mis-asignados")]
        [Authorize(Roles = "Analista,SuperAdmin")]
     public async Task<IActionResult> ObtenerMisTicketsAsignados()
      {
       var userId = GetUserId();
 var tickets = await _service.ObtenerTicketsPorAnalistaAsync(userId);
    return Ok(new { success = true, data = tickets, total = tickets.Count() });
        }

        /// <summary>
        /// Asignar un ticket a un analista (SuperAdmin)
        /// </summary>
        /// <remarks>
        /// POST /api/soporte/tickets/{ticketId}/asignar
     /// { "analistaId": 5 }
 /// </remarks>
        [HttpPost("tickets/{ticketId}/asignar")]
 [Authorize(Roles = "SuperAdmin")]
   public async Task<IActionResult> AsignarTicket(int ticketId, [FromBody] AsignarTicketDto model)
        {
    var (success, message) = await _service.AsignarTicketAsync(ticketId, model.AnalistaId);
            return success
           ? Ok(new { success = true, message })
         : BadRequest(new { success = false, message });
      }

        /// <summary>
 /// Auto-asignarme un ticket (Analista/SuperAdmin)
        /// </summary>
        /// <remarks>
  /// POST /api/soporte/tickets/{ticketId}/tomar
   /// El analista toma el ticket para sí mismo
    /// </remarks>
    [HttpPost("tickets/{ticketId}/tomar")]
        [Authorize(Roles = "Analista,SuperAdmin")]
    public async Task<IActionResult> TomarTicket(int ticketId)
{
  var userId = GetUserId();
  var (success, message) = await _service.AsignarTicketAsync(ticketId, userId);
          return success
        ? Ok(new { success = true, message })
        : BadRequest(new { success = false, message });
      }

        /// <summary>
    /// Cambiar estado de un ticket
     /// </summary>
      /// <remarks>
        /// PUT /api/soporte/tickets/{ticketId}/estado
    /// { "nuevoEstado": "EnProceso" }
        /// Estados válidos: Abierto, EnProceso, Resuelto, Cerrado
        /// </remarks>
        [HttpPut("tickets/{ticketId}/estado")]
        [Authorize(Roles = "Analista,SuperAdmin")]
    public async Task<IActionResult> CambiarEstado(int ticketId, [FromBody] CambiarEstadoTicketDto model)
    {
      var (success, message) = await _service.CambiarEstadoAsync(ticketId, model.NuevoEstado);
            return success
           ? Ok(new { success = true, message })
      : BadRequest(new { success = false, message });
        }

        /// <summary>
   /// Cerrar un ticket
   /// </summary>
        /// <remarks>
        /// PUT /api/soporte/tickets/{ticketId}/cerrar
        /// </remarks>
        [HttpPut("tickets/{ticketId}/cerrar")]
        [Authorize(Roles = "Analista,SuperAdmin")]
        public async Task<IActionResult> CerrarTicket(int ticketId)
      {
  var (success, message) = await _service.CerrarTicketAsync(ticketId);
    return success
        ? Ok(new { success = true, message })
      : BadRequest(new { success = false, message });
        }

     // ═══════════════════════════════════════════════════════════════
 // ENDPOINTS COMUNES (Todos los roles autenticados)
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Obtener detalle de un ticket con todos los mensajes
 /// </summary>
   /// <remarks>
        /// GET /api/soporte/tickets/{ticketId}
        /// Retorna información completa del ticket y conversación
        /// Automáticamente marca los mensajes como leídos
        /// </remarks>
      [HttpGet("tickets/{ticketId}")]
        public async Task<IActionResult> ObtenerDetalleTicket(int ticketId)
      {
 var userId = GetUserId();
            var detalle = await _service.ObtenerDetalleTicketAsync(ticketId);

 if (detalle == null)
         return NotFound(new { success = false, message = "Ticket no encontrado" });

     // Verificar acceso: cliente solo puede ver sus tickets
 var role = GetUserRole();
            if (role == "Cliente" && detalle.ClienteId != userId)
                return Forbid();

         // Marcar mensajes como leídos automáticamente
            await _service.MarcarMensajesLeidosAsync(ticketId, userId);

     return Ok(new { success = true, data = detalle });
        }

        /// <summary>
   /// Enviar un mensaje en un ticket
        /// </summary>
      /// <remarks>
     /// POST /api/soporte/tickets/{ticketId}/mensajes
        /// { "mensaje": "Gracias por tu respuesta..." }
        /// </remarks>
[HttpPost("tickets/{ticketId}/mensajes")]
     public async Task<IActionResult> EnviarMensaje(int ticketId, [FromBody] MensajeTicketDto model)
        {
            var userId = GetUserId();
model.TicketId = ticketId;

            if (string.IsNullOrWhiteSpace(model.Mensaje))
       return BadRequest(new { success = false, message = "El mensaje no puede estar vacío" });

   // Verificar acceso para clientes
            var role = GetUserRole();
       if (role == "Cliente")
   {
           var detalle = await _service.ObtenerDetalleTicketAsync(ticketId);
          if (detalle == null || detalle.ClienteId != userId)
        return Forbid();
  }

            var (success, message, mensajeEnviado) = await _service.EnviarMensajeAsync(userId, model);

         return success
          ? Ok(new { success = true, message, data = mensajeEnviado })
: BadRequest(new { success = false, message });
     }

 /// <summary>
      /// Marcar mensajes como leídos
        /// </summary>
  /// <remarks>
/// POST /api/soporte/tickets/{ticketId}/marcar-leidos
        /// </remarks>
        [HttpPost("tickets/{ticketId}/marcar-leidos")]
        public async Task<IActionResult> MarcarMensajesLeidos(int ticketId)
        {
   var userId = GetUserId();
        var (success, count) = await _service.MarcarMensajesLeidosAsync(ticketId, userId);
   return Ok(new { success, mensajesActualizados = count });
        }

        /// <summary>
        /// Obtener conteo de mensajes no leídos
        /// </summary>
    /// <remarks>
        /// GET /api/soporte/mensajes-no-leidos
        /// Útil para mostrar badge de notificaciones en el frontend
        /// </remarks>
  [HttpGet("mensajes-no-leidos")]
        public async Task<IActionResult> ObtenerConteoMensajesNoLeidos()
        {
            var userId = GetUserId();
     var conteo = await _service.ObtenerConteoMensajesNoLeidosAsync(userId);
          return Ok(new { success = true, data = conteo });
        }

     // ═══════════════════════════════════════════════════════════════
        // ESTADÍSTICAS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Obtener estadísticas de soporte (Analista/SuperAdmin)
        /// </summary>
        /// <remarks>
        /// GET /api/soporte/estadisticas
        /// </remarks>
        [HttpGet("estadisticas")]
        [Authorize(Roles = "Analista,SuperAdmin")]
        public async Task<IActionResult> ObtenerEstadisticas()
        {
     var stats = await _service.ObtenerEstadisticasAsync();
      return Ok(new { success = true, data = stats });
        }

  // ═══════════════════════════════════════════════════════════════
        // RESPUESTAS RÁPIDAS
    // ═══════════════════════════════════════════════════════════════

  /// <summary>
        /// Enviar una respuesta rápida predefinida
        /// </summary>
        /// <remarks>
        /// POST /api/soporte/tickets/{ticketId}/respuesta-rapida
        /// { "tipoRespuesta": "recibido" }
        /// Tipos: recibido, proceso, info_adicional, resuelto
        /// </remarks>
        [HttpPost("tickets/{ticketId}/respuesta-rapida")]
        [Authorize(Roles = "Analista,SuperAdmin")]
     public async Task<IActionResult> EnviarRespuestaRapida(int ticketId, [FromBody] RespuestaRapidaDto model)
     {
     var userId = GetUserId();

    string mensaje = model.TipoRespuesta.ToLower() switch
            {
           "recibido" => "✅ Hemos recibido tu solicitud. Un analista estará revisando tu caso pronto.",
         "proceso" => "⏳ Tu solicitud está siendo procesada. Te mantendremos informado sobre cualquier novedad.",
  "info_adicional" => "📝 Necesitamos información adicional para poder ayudarte. Por favor, proporciona más detalles sobre tu consulta.",
  "resuelto" => "🎉 Tu solicitud ha sido resuelta. Si tienes alguna otra pregunta, no dudes en contactarnos.",
    _ => "Gracias por contactarnos. Estaremos en contacto contigo pronto."
        };

   var (success, respMessage, mensajeEnviado) = await _service.EnviarMensajeAsync(userId, new MensajeTicketDto
     {
                TicketId = ticketId,
          Mensaje = mensaje
          });

            // Si es "resuelto", cambiar el estado
       if (success && model.TipoRespuesta.ToLower() == "resuelto")
  {
             await _service.CambiarEstadoAsync(ticketId, "Resuelto");
    }

            return success
  ? Ok(new { success = true, message = "Respuesta enviada", data = mensajeEnviado })
     : BadRequest(new { success = false, message = respMessage });
   }

        // ═══════════════════════════════════════════════════════════════
        // UTILIDADES
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Obtener opciones de categorías y prioridades
    /// </summary>
        /// <remarks>
        /// GET /api/soporte/opciones
        /// Útil para llenar dropdowns en el frontend
        /// </remarks>
  [HttpGet("opciones")]
        public IActionResult ObtenerOpciones()
        {
            return Ok(new
         {
           success = true,
     data = new
                {
           categorias = new[] { "General", "Préstamos", "Pagos", "Cuenta", "Técnico", "Otro" },
       prioridades = new[] { "Baja", "Normal", "Alta", "Urgente" },
estados = new[] { "Abierto", "EnProceso", "Resuelto", "Cerrado" }
           }
      });
        }
    }
}
