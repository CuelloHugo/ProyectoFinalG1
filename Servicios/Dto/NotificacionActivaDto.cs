namespace Servicios.Dto
{
    /// <summary>
    /// DTO para notificaciones activas (menos de 20 segundos)
    /// Incluye información de tiempo restante para auto-dismiss
    /// </summary>
    public class NotificacionActivaDto
    {
        /// <summary>
        /// ID único de la notificación
   /// </summary>
     public int Id { get; set; }

        /// <summary>
        /// Título de la notificación
        /// </summary>
      public string Titulo { get; set; } = string.Empty;

    /// <summary>
     /// Mensaje completo
/// </summary>
   public string Mensaje { get; set; } = string.Empty;

 /// <summary>
        /// ¿Está leída?
        /// </summary>
   public bool Leida { get; set; }

        /// <summary>
 /// Fecha/hora de creación (UTC)
        /// </summary>
        public DateTime FechaCreacion { get; set; }

        /// <summary>
 /// Segundos restantes antes de expirar (0-20)
        /// Cuando llega a 0, se auto-dismiss
        /// </summary>
        public int SegundosRestantes { get; set; }

        /// <summary>
  /// ¿Está activa? (true si segundosRestantes > 0)
        /// </summary>
  public bool EstaActiva { get; set; }

        /// <summary>
   /// Porcentaje de progreso para barra visual (0-100)
        /// 100 = acabada de crear, 0 = a punto de expirar
        /// </summary>
        public int PorcentajeProgreso { get; set; }

    /// <summary>
        /// Tipo de notificación (para filtrar/iconos)
     /// Valores: "Abono Capital", "Pago Anticipado", "Alerta", etc.
     /// </summary>
        public string Tipo { get; set; } = string.Empty;

        /// <summary>
     /// Color para indicador visual
   /// Valores: "success", "warning", "danger", "info"
 /// </summary>
        public string ColorIndicador { get; set; } = "info";
    }
}
