using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Servicios.Interfaz;
using Servicios.Dto;
using System.Security.Claims;

namespace ProyectoFinalG1.Controllers
{
    /// <summary>
    /// Controlador para gestión de notificaciones
    /// ✨ NUEVO: Auto-dismiss en 20 segundos
    /// ✨ NUEVO: Contador se reduce automáticamente mientras lees
    /// </summary>
    [Authorize]
    [Route("api/notificaciones")]
    [ApiController]
    public class NotificacionesController : ControllerBase
    {
        private readonly INotificacionService _notiService;
        private readonly ILogger<NotificacionesController> _logger;

        public NotificacionesController(
            INotificacionService notiService,
            ILogger<NotificacionesController> logger)
        {
            _notiService = notiService;
            _logger = logger;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // ═══════════════════════════════════════════════════════════════
        // ENDPOINTS PARA AUTO-DISMISS (20 SEGUNDOS) ✨ NUEVO
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Obtiene SOLO las notificaciones activas (menos de 20 segundos)
        /// Incluye información de tiempo restante para animación y auto-dismiss
        /// 
        /// ✨ NUEVO: Auto-dismiss en 20 segundos desde creación
        /// </summary>
        /// <returns>
        /// Array de notificaciones activas con:
        /// - segundosRestantes: 0-20 (para barra de progreso)
        /// - porcentajeProgreso: 0-100 (para animación visual)
        /// - estaActiva: true si segundosRestantes > 0
        /// </returns>
        [HttpGet("activas")]
        public async Task<IActionResult> ObtenerNotificacionesActivas()
        {
            try
            {
                var usuarioId = GetUserId();
                var notificaciones = await _notiService.ObtenerNotificacionesConTiempoAsync(usuarioId);

                // Mapear a DTO con información de tiempo
                var notificacionesActivas = notificaciones
                    .Where(n => n.estaActiva)
                    .Select(n => new NotificacionActivaDto
                    {
                        Id = n.notificacion.Id,
                        Titulo = n.notificacion.Titulo,
                        Mensaje = n.notificacion.Mensaje,
                        Leida = n.notificacion.Leida,
                        FechaCreacion = n.notificacion.FechaCreacion,
                        SegundosRestantes = n.segundosRestantes,
                        EstaActiva = n.estaActiva,
                        PorcentajeProgreso = (n.segundosRestantes * 100) / 20,  // 0-100%
                        Tipo = ObtenerTipo(n.notificacion.Titulo),
                        ColorIndicador = ObtenerColorPorTipo(n.notificacion.Titulo)
                    })
                    .OrderByDescending(n => n.FechaCreacion)
                    .ToList();

                return Ok(new
                {
                    success = true,
                    count = notificacionesActivas.Count,
                    unreadCount = notificacionesActivas.Count(n => !n.Leida),
                    notificaciones = notificacionesActivas,
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo notificaciones activas");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene el contador de notificaciones ACTIVAS (menos de 20 segundos)
        /// Para actualizar en tiempo real en la interfaz
        /// 
        /// ✨ El contador reduce automáticamente mientras lees notificaciones
        /// </summary>
        [HttpGet("contar-activas")]
        public async Task<IActionResult> ContarNotificacionesActivas()
        {
            try
            {
                var usuarioId = GetUserId();
                var conteo = await _notiService.ObtenerConteoNoLeidasActivasAsync(usuarioId);

                return Ok(new
                {
                    success = true,
                    unreadCount = conteo,
                    timestamp = DateTime.UtcNow,
                    tiempoExpiracion = 20  // segundos
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error contando notificaciones activas");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // ENDPOINTS ORIGINALES (Compatibilidad)
        // ═══════════════════════════════════════════════════════════════

        /// 📌 Obtener todas las notificaciones del usuario logueado
        [HttpGet]
        public async Task<IActionResult> GetMisNotificaciones()
        {
            var userId = GetUserId();
            var notificaciones = await _notiService.ObtenerPorUsuarioAsync(userId);
            return Ok(notificaciones);
        }

        /// <summary>
        /// Obtener el contador de todas las notificaciones no leídas
        /// (sin filtrar por tiempo de expiración)
        /// </summary>
        [HttpGet("contar")]
        public async Task<IActionResult> ContarNotificaciones()
        {
            try
            {
                var usuarioId = GetUserId();
                var conteo = await _notiService.ObtenerConteoNoLeidasAsync(usuarioId);

                return Ok(new
                {
                    success = true,
                    unreadCount = conteo,
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error contando notificaciones");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// 📌 Marcar como leída (Endpoint original)
        [HttpPut("{id}/leida")]
        public async Task<IActionResult> MarcarComoLeida(int id)
        {
            var userId = GetUserId();
            var exito = await _notiService.MarcarComoLeidaAsync(id, userId);

            if (!exito)
                return BadRequest(new { message = "No se pudo marcar como leída" });

            return Ok(new { message = "Notificación marcada como leída" });
        }

        /// <summary>
        /// Marcar como leída y obtener contador actualizado
        /// ✨ NUEVO: El contador se reduce automáticamente
        /// </summary>
        [HttpPost("{id}/marcar-leida")]
        public async Task<IActionResult> MarcarComoLeidaConConteo(int id)
        {
            try
            {
                var userId = GetUserId();
                // Marcar como leída y obtener nuevo conteo
                var nuevoConteo = await _notiService.MarcarComoLeidaYActualizarConteoAsync(id, userId);

                return Ok(new
                {
                    success = true,
                    message = "Notificación marcada como leída",
                    notificacionId = id,
                    unreadCountActivas = nuevoConteo,  // Contador de activas
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marcando notificación como leída: {NotificacionId}", id);
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Limpiar notificaciones expiradas (más de 20 segundos)
        /// Solo disponible para SuperAdmin
        /// </summary>
        [HttpPost("limpiar-expiradas")]
        [Authorize(Roles = "SuperAdmin,Administrador")]
        public async Task<IActionResult> LimpiarNotificacionesExpiradas()
        {
            try
            {
                await _notiService.LimpiarNotificacionesExpiradasAsync();

                return Ok(new
                {
                    success = true,
                    message = "Notificaciones expiradas eliminadas"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error limpiando notificaciones expiradas");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // HELPERS
        // ═══════════════════════════════════════════════════════════════

        private string ObtenerTipo(string titulo)
        {
            if (string.IsNullOrEmpty(titulo))
                return "Info";

            if (titulo.Contains("Cancelado") || titulo.Contains("Completado") || titulo.Contains("Anticipado"))
                return "Pago";
            if (titulo.Contains("Abono"))
                return "Abono";
            if (titulo.Contains("Alerta"))
                return "Alerta";
            if (titulo.Contains("Error") || titulo.Contains("Fallo"))
                return "Error";

            return "Info";
        }

        private string ObtenerColorPorTipo(string titulo)
        {
            if (string.IsNullOrEmpty(titulo))
                return "info";

            if (titulo.Contains("Cancelado") || titulo.Contains("Completado"))
                return "success";
            if (titulo.Contains("Abono"))
                return "info";
            if (titulo.Contains("Anticipado"))
                return "success";
            if (titulo.Contains("Alerta"))
                return "warning";
            if (titulo.Contains("Error") || titulo.Contains("Fallo"))
                return "danger";

            return "info";
        }
    }
}

