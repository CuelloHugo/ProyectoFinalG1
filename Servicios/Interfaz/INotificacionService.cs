using Datos;

namespace Servicios.Interfaz
{
    public interface INotificacionService
    {
        Task EnviarAsync(int userId, string titulo, string mensaje);
        Task<IEnumerable<Notificacion>> ObtenerPorUsuarioAsync(int userId);
        Task<bool> MarcarComoLeidaAsync(int notificacionId, int userId);

        // ═══════════════════════════════════════════════════════════════
        // NUEVAS: Métodos especializados con auto-dismiss
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Marca notificación como leída y retorna nuevo conteo de activas
        /// </summary>
        Task<int> MarcarComoLeidaYActualizarConteoAsync(int notificacionId, int userId);

        /// <summary>
        /// Obtiene conteo de notificaciones no leídas ACTIVAS (menos de 20 segundos)
        /// </summary>
        Task<int> ObtenerConteoNoLeidasActivasAsync(int userId);

        /// <summary>
        /// Obtiene conteo de todas las notificaciones no leídas
        /// </summary>
        Task<int> ObtenerConteoNoLeidasAsync(int userId);

        /// <summary>
        /// Obtiene SOLO las notificaciones activas para mostrar en la bandeja
        /// Filtra por: menos de 20 segundos desde su creación
        /// </summary>
        Task<IEnumerable<Notificacion>> ObtenerNotificacionesActivasAsync(int userId);

        /// <summary>
        /// Obtiene notificaciones con su tiempo restante antes de expirar
        /// Incluye: segundosRestantes (0-20) y estaActiva (true/false)
        /// </summary>
        Task<List<(Notificacion notificacion, int segundosRestantes, bool estaActiva)>> 
            ObtenerNotificacionesConTiempoAsync(int userId);

        /// <summary>
        /// Notificación especial para abono a capital
        /// </summary>
        Task NotificarAbonoCapitalAsync(int clienteId, decimal montoAbono, int prestamoId, decimal nuevoSaldo);

        /// <summary>
        /// Notificación especial para pago anticipado
        /// </summary>
        Task NotificarPagoAnticipadoAsync(int clienteId, decimal totalPagado, decimal penalidad, int prestamoId);

        /// <summary>
        /// Limpiar notificaciones de tipo específico
        /// </summary>
        Task LimpiarNotificacionesPorTipoAsync(int userId, string tipo);

        /// <summary>
        /// Limpiar todas las notificaciones expiradas (más de 20 segundos)
        /// Puede ejecutarse periódicamente con un job/task
        /// </summary>
        Task LimpiarNotificacionesExpiradasAsync();
    }
}
