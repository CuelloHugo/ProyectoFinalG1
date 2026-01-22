namespace Servicios.Dto
{
    /// <summary>
    /// DTO para validar los parámetros de una solicitud de préstamo
    /// antes de enviarla al servidor
    /// </summary>
    public class ValidarSolicitudDto
    {
        /// <summary>
        /// ID del producto de préstamo
        /// </summary>
        public int ProductoId { get; set; }

        /// <summary>
        /// Monto solicitado
        /// </summary>
        public decimal Monto { get; set; }

        /// <summary>
        /// Plazo en meses
        /// </summary>
      public int PlazoMeses { get; set; }

  /// <summary>
        /// Tasa de interés opcional (si no se proporciona, usa la del producto)
        /// </summary>
        public decimal? TasaInteres { get; set; }
    }
}
