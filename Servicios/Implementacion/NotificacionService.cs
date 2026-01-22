using Datos;
using Microsoft.EntityFrameworkCore;
using Servicios.Interfaz;

namespace Servicios.Implementacion
{
    public class NotificacionService(ApplicationDbContext context) : INotificacionService
    {
     private readonly ApplicationDbContext _context = context;

        public async Task EnviarAsync(int userId, string titulo, string mensaje)
        {
            var noti = new Notificacion
            {
                UsuarioId = userId,
                Titulo = titulo,
                Mensaje = mensaje,
                Leida = false,
                FechaCreacion = DateTime.UtcNow
            };

            _context.Notificaciones.Add(noti);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Notificacion>> ObtenerPorUsuarioAsync(int userId)
        {
            return await _context.Notificaciones
                .Where(n => n.UsuarioId == userId)
                .OrderByDescending(n => n.FechaCreacion)
                .ToListAsync();
        }

        public async Task<bool> MarcarComoLeidaAsync(int notificacionId, int userId)
   {
        var noti = await _context.Notificaciones
        .FirstOrDefaultAsync(n => n.Id == notificacionId && n.UsuarioId == userId);

    if (noti == null)
          return false;

  noti.Leida = true;
       await _context.SaveChangesAsync();
            return true;
}

        // ═══════════════════════════════════════════════════════════════
        // NUEVAS: Métodos especializados (TAREA 2, 3)
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
   /// Marca como leída y retorna el nuevo conteo de no leídas + notificaciones activas
        /// </summary>
        public async Task<int> MarcarComoLeidaYActualizarConteoAsync(int notificacionId, int userId)
        {
            var noti = await _context.Notificaciones
             .FirstOrDefaultAsync(n => n.Id == notificacionId && n.UsuarioId == userId);

         if (noti != null && !noti.Leida)
            {
           noti.Leida = true;
  _context.Entry(noti).State = EntityState.Modified;
          await _context.SaveChangesAsync();
            }

         // Retornar nuevo conteo de no leídas (solo notificaciones activas)
         return await ObtenerConteoNoLeidasActivasAsync(userId);
    }

        /// <summary>
        /// Obtiene el conteo de notificaciones no leídas ACTIVAS (menos de 20 segundos)
        /// </summary>
      public async Task<int> ObtenerConteoNoLeidasAsync(int userId)
        {
            return await _context.Notificaciones
    .Where(n => n.UsuarioId == userId && !n.Leida)
  .CountAsync();
        }

        /// <summary>
   /// Obtiene el conteo de notificaciones ACTIVAS (menos de 20 segundos)
      /// NUEVO: Para tiempo real con auto-dismiss
     /// </summary>
        public async Task<int> ObtenerConteoNoLeidasActivasAsync(int userId)
        {
var ahora = DateTime.UtcNow;
            var hace20Segundos = ahora.AddSeconds(-20);

  return await _context.Notificaciones
      .Where(n => n.UsuarioId == userId && 
  !n.Leida && 
   n.FechaCreacion >= hace20Segundos)  // Solo notificaciones activas
        .CountAsync();
    }

  /// <summary>
        /// Obtiene SOLO las notificaciones ACTIVAS (menos de 20 segundos) para mostrar en la bandeja
   /// NUEVO: Para tiempo real con auto-dismiss
    /// </summary>
  public async Task<IEnumerable<Notificacion>> ObtenerNotificacionesActivasAsync(int userId)
        {
     var ahora = DateTime.UtcNow;
     var hace20Segundos = ahora.AddSeconds(-20);

   return await _context.Notificaciones
 .Where(n => n.UsuarioId == userId && 
           n.FechaCreacion >= hace20Segundos)  // Solo notificaciones activas
             .OrderByDescending(n => n.FechaCreacion)
  .ToListAsync();
      }

     /// <summary>
        /// Obtiene notificaciones con su estado de tiempo restante (segundos antes de expirar)
        /// NUEVO: Para usar en API REST con información de expiración
        /// </summary>
        public async Task<List<(Notificacion notificacion, int segundosRestantes, bool estaActiva)>> 
            ObtenerNotificacionesConTiempoAsync(int userId)
 {
        var ahora = DateTime.UtcNow;
            var hace20Segundos = ahora.AddSeconds(-20);

            var notificaciones = await _context.Notificaciones
   .Where(n => n.UsuarioId == userId)
   .OrderByDescending(n => n.FechaCreacion)
     .ToListAsync();

         var resultado = new List<(Notificacion, int, bool)>();

            foreach (var noti in notificaciones)
            {
     var tiempoTranscurrido = (ahora - noti.FechaCreacion).TotalSeconds;
                var segundosRestantes = (int)(20 - tiempoTranscurrido);
         var estaActiva = noti.FechaCreacion >= hace20Segundos;

     resultado.Add((noti, Math.Max(0, segundosRestantes), estaActiva));
     }

        return resultado;
   }

        /// <summary>
        /// Notificación especial para abono a capital (TAREA 3A)
        /// </summary>
public async Task NotificarAbonoCapitalAsync(int clienteId, decimal montoAbono, int prestamoId, decimal nuevoSaldo)
        {
            var titulo = "💰 Abono a Capital Registrado";
var mensaje = $"Se ha registrado un abono de RD$ {montoAbono:N2} a tu préstamo #{prestamoId}. " +
       $"Nuevo saldo pendiente: RD$ {nuevoSaldo:N2}. " +
   $"Tu capital se ha reducido exitosamente.";

    var noti = new Notificacion
            {
                UsuarioId = clienteId,
                Titulo = titulo,
        Mensaje = mensaje,
       Leida = false,
 FechaCreacion = DateTime.UtcNow
 };

        _context.Notificaciones.Add(noti);
          await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Notificación especial para pago anticipado (TAREA 3B)
  /// </summary>
        public async Task NotificarPagoAnticipadoAsync(int clienteId, decimal totalPagado, decimal penalidad, int prestamoId)
   {
    var titulo = "✅ Préstamo Cancelado Anticipadamente";
            var mensaje = $"¡Felicidades! Tu préstamo #{prestamoId} ha sido cancelado anticipadamente. " +
           $"Total pagado: RD$ {totalPagado:N2} (incluye penalidad: RD$ {penalidad:N2}). " +
         $"Ya puedes solicitar un nuevo préstamo desde cero.";

  var noti = new Notificacion
   {
     UsuarioId = clienteId,
 Titulo = titulo,
           Mensaje = mensaje,
       Leida = false,
  FechaCreacion = DateTime.UtcNow
       };

 _context.Notificaciones.Add(noti);
            await _context.SaveChangesAsync();
 }

        /// <summary>
        /// Limpiar todas las notificaciones de un tipo específico para un usuario
        /// </summary>
        public async Task LimpiarNotificacionesPorTipoAsync(int userId, string tipo)
      {
  var notificacionesAEliminar = await _context.Notificaciones
        .Where(n => n.UsuarioId == userId && n.Titulo.Contains(tipo))
        .ToListAsync();

        if (notificacionesAEliminar.Any())
       {
_context.Notificaciones.RemoveRange(notificacionesAEliminar);
     await _context.SaveChangesAsync();
       }
   }

        /// <summary>
        /// Limpiar notificaciones expiradas (más de 20 segundos)
        /// NUEVO: Se puede ejecutar periódicamente para limpiar BD
        /// </summary>
        public async Task LimpiarNotificacionesExpiradasAsync()
        {
     var ahora = DateTime.UtcNow;
            var hace20Segundos = ahora.AddSeconds(-20);

            var notificacionesExpiradas = await _context.Notificaciones
        .Where(n => n.FechaCreacion < hace20Segundos)
     .ToListAsync();

 if (notificacionesExpiradas.Any())
            {
                _context.Notificaciones.RemoveRange(notificacionesExpiradas);
           await _context.SaveChangesAsync();
       }
        }
    }
}
