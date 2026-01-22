using Datos;
using Microsoft.EntityFrameworkCore;
using Servicios.Dto;
using Servicios.Interfaz;

namespace Servicios.Implementacion
{
    public class TicketSoporteService(ApplicationDbContext context) : ITicketSoporteService
    {
     private readonly ApplicationDbContext _context = context;

        // ═══════════════════════════════════════════════════════════════
        // OPERACIONES DE CLIENTE
      // ═══════════════════════════════════════════════════════════════

     public async Task<(bool success, int ticketId, string message)> CrearTicketAsync(int clienteId, CrearTicketDto model)
        {
            try
            {
                // Verificar que el cliente existe
       var cliente = await _context.Usuarios.FindAsync(clienteId);
  if (cliente == null)
     {
    Console.WriteLine($"❌ Cliente no encontrado: {clienteId}");
         return (false, 0, "Cliente no encontrado");
            }

     var ticket = new TicketSoporte
    {
    ClienteId = clienteId,
        Asunto = model.Asunto,
      Categoria = model.Categoria ?? "General",
   Prioridad = model.Prioridad ?? "Normal",
      Estado = "Abierto",
            FechaCreacion = DateTime.UtcNow,
            FechaUltimoMensaje = DateTime.UtcNow
            };

            _context.TicketsSoporte.Add(ticket);
         await _context.SaveChangesAsync();

    Console.WriteLine($"✅ Ticket #{ticket.Id} creado para cliente {clienteId}");

    // Enviar mensaje inicial si existe
    if (!string.IsNullOrWhiteSpace(model.MensajeInicial))
 {
      var mensaje = new MensajeSoporte
          {
     TicketSoporteId = ticket.Id,
            UsuarioId = clienteId,
          Mensaje = model.MensajeInicial,
      EsCliente = true,
          FechaEnvio = DateTime.UtcNow,
  Leido = false
 };
           _context.MensajesSoporte.Add(mensaje);
    await _context.SaveChangesAsync();
   Console.WriteLine($"✅ Mensaje inicial agregado al ticket #{ticket.Id}");
       }

       return (true, ticket.Id, "Ticket creado correctamente. Un analista te responderá pronto.");
         }
            catch (Exception ex)
     {
    Console.WriteLine($"❌ Error creando ticket: {ex.Message}");
       return (false, 0, $"Error al crear el ticket: {ex.Message}");
  }
        }

        public async Task<IEnumerable<TicketListadoDto>> ObtenerTicketsClienteAsync(int clienteId)
        {
 try
{
   var tickets = await _context.TicketsSoporte
         .Include(t => t.Cliente)
           .Include(t => t.AnalistaAsignado)
  .Include(t => t.Mensajes)
               .Where(t => t.ClienteId == clienteId)
       .OrderByDescending(t => t.FechaCreacion)
         .ToListAsync();

          Console.WriteLine($"📋 Tickets encontrados para cliente {clienteId}: {tickets.Count}");

                return tickets.Select(t => MapToListadoDto(t, clienteId, true));
    }
  catch (Exception ex)
{
                Console.WriteLine($"❌ Error obteniendo tickets del cliente: {ex.Message}");
    return [];
            }
        }

    // ═══════════════════════════════════════════════════════════════
        // OPERACIONES DE SOPORTE (Analista/SuperAdmin)
        // ═══════════════════════════════════════════════════════════════

        public async Task<IEnumerable<TicketListadoDto>> ObtenerTicketsSoporteAsync()
        {
   try
            {
   var tickets = await _context.TicketsSoporte
    .Include(t => t.Cliente)
      .Include(t => t.AnalistaAsignado)
    .Include(t => t.Mensajes)
      .OrderByDescending(t => t.Prioridad == "Urgente")
           .ThenByDescending(t => t.Prioridad == "Alta")
  .ThenBy(t => t.Estado == "Cerrado") // Cerrados al final
        .ThenByDescending(t => t.FechaCreacion)
  .ToListAsync();

       Console.WriteLine($"📋 Total tickets en sistema: {tickets.Count}");

         return tickets.Select(t => MapToListadoDto(t, 0, false));
            }
          catch (Exception ex)
            {
        Console.WriteLine($"❌ Error obteniendo tickets de soporte: {ex.Message}");
    return [];
  }
        }

        public async Task<IEnumerable<TicketListadoDto>> ObtenerTicketsPorAnalistaAsync(int analistaId)
        {
      try
 {
          var tickets = await _context.TicketsSoporte
        .Include(t => t.Cliente)
     .Include(t => t.AnalistaAsignado)
    .Include(t => t.Mensajes)
       .Where(t => t.AnalistaAsignadoId == analistaId)
    .OrderByDescending(t => t.Prioridad == "Urgente")
        .ThenByDescending(t => t.Prioridad == "Alta")
        .ThenByDescending(t => t.FechaCreacion)
     .ToListAsync();

                Console.WriteLine($"📋 Tickets asignados a analista {analistaId}: {tickets.Count}");

     return tickets.Select(t => MapToListadoDto(t, 0, false));
            }
 catch (Exception ex)
            {
    Console.WriteLine($"❌ Error obteniendo tickets del analista: {ex.Message}");
         return [];
      }
        }

   public async Task<(bool success, string message)> AsignarTicketAsync(int ticketId, int analistaId)
        {
            try
            {
        var ticket = await _context.TicketsSoporte.FindAsync(ticketId);
          if (ticket == null)
        return (false, "Ticket no encontrado");

      var analista = await _context.Usuarios.FindAsync(analistaId);
  if (analista == null)
        return (false, "Analista no encontrado");

       ticket.AnalistaAsignadoId = analistaId;
     
      // Cambiar estado a EnProceso si estaba Abierto
      if (ticket.Estado == "Abierto")
           ticket.Estado = "EnProceso";

    await _context.SaveChangesAsync();

          Console.WriteLine($"✅ Ticket #{ticketId} asignado a {analista.Nombre} {analista.Apellido}");
            return (true, $"Ticket asignado a {analista.Nombre} {analista.Apellido}");
         }
      catch (Exception ex)
  {
         Console.WriteLine($"❌ Error asignando ticket: {ex.Message}");
      return (false, $"Error al asignar ticket: {ex.Message}");
         }
        }

        public async Task<(bool success, string message)> CambiarEstadoAsync(int ticketId, string nuevoEstado)
        {
            try
       {
  var estadosValidos = new[] { "Abierto", "EnProceso", "Resuelto", "Cerrado" };
      if (!estadosValidos.Contains(nuevoEstado))
     return (false, $"Estado no válido. Estados permitidos: {string.Join(", ", estadosValidos)}");

                var ticket = await _context.TicketsSoporte.FindAsync(ticketId);
         if (ticket == null)
         return (false, "Ticket no encontrado");

       var estadoAnterior = ticket.Estado;
  ticket.Estado = nuevoEstado;

      // Registrar fecha de cierre si corresponde
                if (nuevoEstado == "Cerrado" || nuevoEstado == "Resuelto")
   {
      ticket.FechaCierre = DateTime.UtcNow;
     }

      await _context.SaveChangesAsync();

         Console.WriteLine($"✅ Ticket #{ticketId} cambió de '{estadoAnterior}' a '{nuevoEstado}'");
        return (true, $"Estado actualizado a {nuevoEstado}");
  }
  catch (Exception ex)
    {
      Console.WriteLine($"❌ Error cambiando estado: {ex.Message}");
 return (false, $"Error al cambiar estado: {ex.Message}");
            }
}

        // ═══════════════════════════════════════════════════════════════
     // OPERACIONES COMUNES (MENSAJERÍA)
        // ═══════════════════════════════════════════════════════════════

        public async Task<TicketDetalleDto?> ObtenerDetalleTicketAsync(int ticketId)
        {
            try
      {
  var ticket = await _context.TicketsSoporte
           .Include(t => t.Cliente)
         .Include(t => t.AnalistaAsignado)
           .Include(t => t.Mensajes)
           .ThenInclude(m => m.Usuario)
      .FirstOrDefaultAsync(t => t.Id == ticketId);

      if (ticket == null)
   return null;

       // Obtener roles de los usuarios que han enviado mensajes
    var usuarioIds = ticket.Mensajes.Select(m => m.UsuarioId).Distinct().ToList();
          var rolesUsuarios = await _context.UserRoles
    .Where(ur => usuarioIds.Contains(ur.UserId))
          .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, r.Name })
        .ToListAsync();

          return new TicketDetalleDto
          {
         Id = ticket.Id,
     Asunto = ticket.Asunto,
    Estado = ticket.Estado,
    Categoria = ticket.Categoria,
     Prioridad = ticket.Prioridad,
           ClienteId = ticket.ClienteId,
         ClienteNombre = $"{ticket.Cliente?.Nombre} {ticket.Cliente?.Apellido}".Trim(),
      ClienteEmail = ticket.Cliente?.Email,
      FechaCreacion = ticket.FechaCreacion,
         FechaCierre = ticket.FechaCierre,
   AnalistaAsignadoId = ticket.AnalistaAsignadoId,
         AnalistaAsignadoNombre = ticket.AnalistaAsignado != null
    ? $"{ticket.AnalistaAsignado.Nombre} {ticket.AnalistaAsignado.Apellido}".Trim()
            : null,
      Mensajes = ticket.Mensajes
           .OrderBy(m => m.FechaEnvio)
  .Select(m => new MensajeTicketItemDto
            {
        Id = m.Id,
         UsuarioId = m.UsuarioId,
         UsuarioNombre = $"{m.Usuario?.Nombre} {m.Usuario?.Apellido}".Trim(),
                UsuarioRol = rolesUsuarios.FirstOrDefault(r => r.UserId == m.UsuarioId)?.Name ?? "Usuario",
         EsCliente = m.EsCliente,
        Mensaje = m.Mensaje,
 FechaEnvio = m.FechaEnvio,
Leido = m.Leido
    }).ToList()
    };
            }
            catch (Exception ex)
            {
          Console.WriteLine($"❌ Error obteniendo detalle del ticket: {ex.Message}");
   return null;
   }
      }

      public async Task<(bool success, string message, MensajeTicketItemDto? mensajeEnviado)> EnviarMensajeAsync(int usuarioId, MensajeTicketDto model)
        {
try
            {
             var ticket = await _context.TicketsSoporte.FindAsync(model.TicketId);
     if (ticket == null)
         return (false, "Ticket no encontrado", null);

            if (ticket.Estado == "Cerrado")
              return (false, "No se puede enviar mensajes a un ticket cerrado", null);

      var usuario = await _context.Usuarios.FindAsync(usuarioId);
                if (usuario == null)
           return (false, "Usuario no encontrado", null);

       // Obtener rol del usuario
     var roles = await _context.UserRoles
    .Where(ur => ur.UserId == usuarioId)
       .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
          .ToListAsync();

          bool esCliente = roles.Contains("Cliente");
   bool esSuperAdmin = roles.Contains("SuperAdmin");
  bool esAnalista = roles.Contains("Analista");
      
 // Determinar el rol a mostrar (prioridad: SuperAdmin > Analista > Cliente)
        string rolUsuario = esSuperAdmin ? "SuperAdmin" 
        : esAnalista ? "Analista" 
: esCliente ? "Cliente" 
  : "Usuario";

     // Crear el mensaje
      var mensaje = new MensajeSoporte
        {
         TicketSoporteId = model.TicketId,
            UsuarioId = usuarioId,
      Mensaje = model.Mensaje,
         EsCliente = esCliente,
    FechaEnvio = DateTime.UtcNow,
       Leido = false
    };

           _context.MensajesSoporte.Add(mensaje);
        ticket.FechaUltimoMensaje = DateTime.UtcNow;

     // Actualizar estado si el soporte responde a un ticket abierto
    if (!esCliente && ticket.Estado == "Abierto")
         {
          ticket.Estado = "EnProceso";
         }

         await _context.SaveChangesAsync();

    Console.WriteLine($"✅ Mensaje enviado en ticket #{model.TicketId} por {rolUsuario} ({usuario.Nombre})");

      var mensajeDto = new MensajeTicketItemDto
      {
         Id = mensaje.Id,
      UsuarioId = usuarioId,
       UsuarioNombre = $"{usuario.Nombre} {usuario.Apellido}".Trim(),
          UsuarioRol = rolUsuario,
 EsCliente = esCliente,
         Mensaje = mensaje.Mensaje,
    FechaEnvio = mensaje.FechaEnvio,
      Leido = false
                };

    return (true, "Mensaje enviado correctamente", mensajeDto);
            }
            catch (Exception ex)
   {
                Console.WriteLine($"❌ Error enviando mensaje: {ex.Message}");
                return (false, $"Error al enviar mensaje: {ex.Message}", null);
            }
        }

     public async Task<(bool success, string message)> CerrarTicketAsync(int ticketId)
        {
            try
         {
           var ticket = await _context.TicketsSoporte.FindAsync(ticketId);
    if (ticket == null)
         return (false, "Ticket no encontrado");

        ticket.Estado = "Cerrado";
              ticket.FechaCierre = DateTime.UtcNow;

  await _context.SaveChangesAsync();

     Console.WriteLine($"✅ Ticket #{ticketId} cerrado");
 return (true, "Ticket cerrado correctamente");
     }
 catch (Exception ex)
        {
            Console.WriteLine($"❌ Error cerrando ticket: {ex.Message}");
          return (false, $"Error al cerrar ticket: {ex.Message}");
            }
        }

        public async Task<(bool success, int mensajesActualizados)> MarcarMensajesLeidosAsync(int ticketId, int usuarioId)
        {
     try
            {
 // Obtener rol del usuario
              var roles = await _context.UserRoles
     .Where(ur => ur.UserId == usuarioId)
               .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
           .ToListAsync();

         bool esCliente = roles.Contains("Cliente");

       // Marcar como leídos los mensajes del OTRO tipo de usuario
     // Si es cliente, marca como leídos los mensajes de soporte
           // Si es soporte, marca como leídos los mensajes del cliente
           var mensajesNoLeidos = await _context.MensajesSoporte
           .Where(m => m.TicketSoporteId == ticketId && !m.Leido && m.EsCliente != esCliente)
       .ToListAsync();

  foreach (var mensaje in mensajesNoLeidos)
              {
       mensaje.Leido = true;
             mensaje.FechaLectura = DateTime.UtcNow;
        }

       await _context.SaveChangesAsync();

          if (mensajesNoLeidos.Count > 0)
         {
         Console.WriteLine($"✅ {mensajesNoLeidos.Count} mensajes marcados como leídos en ticket #{ticketId}");
      }

      return (true, mensajesNoLeidos.Count);
            }
            catch (Exception ex)
            {
   Console.WriteLine($"❌ Error marcando mensajes como leídos: {ex.Message}");
     return (false, 0);
         }
        }

        /// <summary>
  /// Obtiene el conteo de mensajes no leídos para un usuario
        /// </summary>
        public async Task<ConteoMensajesDto> ObtenerConteoMensajesNoLeidosAsync(int usuarioId)
        {
            try
            {
  // Obtener rol del usuario
       var roles = await _context.UserRoles
        .Where(ur => ur.UserId == usuarioId)
    .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
      .ToListAsync();

    bool esCliente = roles.Contains("Cliente");

           if (esCliente)
       {
              // Cliente: contar mensajes no leídos de soporte en sus tickets
        var ticketsCliente = await _context.TicketsSoporte
     .Include(t => t.Mensajes)
       .Where(t => t.ClienteId == usuarioId)
     .ToListAsync();

    var totalNoLeidos = ticketsCliente
      .SelectMany(t => t.Mensajes)
.Count(m => !m.Leido && !m.EsCliente);

   var ticketsConMensajes = ticketsCliente
      .Count(t => t.Mensajes.Any(m => !m.Leido && !m.EsCliente));

return new ConteoMensajesDto
          {
       TotalNoLeidos = totalNoLeidos,
     TicketsConMensajesNuevos = ticketsConMensajes
                 };
        }
     else
       {
 // Soporte (Analista/SuperAdmin): contar mensajes no leídos de clientes
  var tickets = await _context.TicketsSoporte
            .Include(t => t.Mensajes)
   .Where(t => t.Estado != "Cerrado")
    .ToListAsync();

          var totalNoLeidos = tickets
.SelectMany(t => t.Mensajes)
             .Count(m => !m.Leido && m.EsCliente);

     var ticketsConMensajes = tickets
               .Count(t => t.Mensajes.Any(m => !m.Leido && m.EsCliente));

         return new ConteoMensajesDto
        {
 TotalNoLeidos = totalNoLeidos,
TicketsConMensajesNuevos = ticketsConMensajes
            };
       }
            }
     catch (Exception ex)
         {
        Console.WriteLine($"❌ Error obteniendo conteo de mensajes: {ex.Message}");
            return new ConteoMensajesDto();
    }
        }

        // ═══════════════════════════════════════════════════════════════
        // ESTADÍSTICAS
        // ═══════════════════════════════════════════════════════════════

        public async Task<EstadisticasSoporteDto> ObtenerEstadisticasAsync()
        {
     try
       {
     var hoy = DateTime.UtcNow.Date;

            // Calcular tiempo promedio de respuesta (primera respuesta de soporte)
    var ticketsConRespuesta = await _context.TicketsSoporte
             .Include(t => t.Mensajes)
            .Where(t => t.Mensajes.Any(m => !m.EsCliente))
        .ToListAsync();

                double tiempoPromedio = 0;
  if (ticketsConRespuesta.Count > 0)
    {
           var tiempos = ticketsConRespuesta
 .Select(t =>
       {
           var primerMensajeCliente = t.Mensajes
  .Where(m => m.EsCliente)
     .OrderBy(m => m.FechaEnvio)
             .FirstOrDefault();
      var primeraRespuesta = t.Mensajes
         .Where(m => !m.EsCliente)
         .OrderBy(m => m.FechaEnvio)
 .FirstOrDefault();

          if (primerMensajeCliente != null && primeraRespuesta != null)
          {
     return (primeraRespuesta.FechaEnvio - primerMensajeCliente.FechaEnvio).TotalHours;
  }
           return 0;
         })
            .Where(t => t > 0)
        .ToList();

            if (tiempos.Count > 0)
{
   tiempoPromedio = Math.Round(tiempos.Average(), 2);
       }
          }

       return new EstadisticasSoporteDto
            {
          TicketsAbiertos = await _context.TicketsSoporte.CountAsync(t => t.Estado == "Abierto"),
    TicketsEnProceso = await _context.TicketsSoporte.CountAsync(t => t.Estado == "EnProceso"),
  TicketsResueltos = await _context.TicketsSoporte.CountAsync(t => t.Estado == "Resuelto"),
   TicketsCerrados = await _context.TicketsSoporte.CountAsync(t => t.Estado == "Cerrado"),
         TotalTickets = await _context.TicketsSoporte.CountAsync(),
     TicketsHoy = await _context.TicketsSoporte.CountAsync(t => t.FechaCreacion.Date == hoy),
         TicketsSinAsignar = await _context.TicketsSoporte.CountAsync(t => t.AnalistaAsignadoId == null && t.Estado != "Cerrado"),
     TiempoPromedioRespuestaHoras = tiempoPromedio
        };
  }
            catch (Exception ex)
            {
    Console.WriteLine($"❌ Error obteniendo estadísticas: {ex.Message}");
         return new EstadisticasSoporteDto();
         }
  }

        // ═══════════════════════════════════════════════════════════════
        // HELPERS
  // ═══════════════════════════════════════════════════════════════

        private static TicketListadoDto MapToListadoDto(TicketSoporte t, int usuarioActualId, bool esCliente)
        {
            // Contar mensajes no leídos según el tipo de usuario
        int mensajesNoLeidos = esCliente
        ? t.Mensajes.Count(m => !m.Leido && !m.EsCliente)  // Cliente: mensajes de soporte no leídos
         : t.Mensajes.Count(m => !m.Leido && m.EsCliente);   // Soporte: mensajes de cliente no leídos

            return new TicketListadoDto
       {
        Id = t.Id,
      Asunto = t.Asunto,
     Estado = t.Estado,
                Categoria = t.Categoria,
  Prioridad = t.Prioridad,
  Nombre = t.Cliente?.Nombre ?? string.Empty,
      Apellido = t.Cliente?.Apellido ?? string.Empty,
     ClienteId = t.ClienteId,
  FechaCreacion = t.FechaCreacion,
          FechaUltimoMensaje = t.FechaUltimoMensaje,
              TotalMensajes = t.Mensajes.Count,
                TieneMensajesNoLeidos = mensajesNoLeidos > 0,
  AnalistaAsignadoId = t.AnalistaAsignadoId,
           AnalistaAsignadoNombre = t.AnalistaAsignado != null
            ? $"{t.AnalistaAsignado.Nombre} {t.AnalistaAsignado.Apellido}".Trim()
       : null
     };
        }
    }
}

