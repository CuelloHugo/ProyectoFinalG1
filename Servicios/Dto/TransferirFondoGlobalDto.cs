using System.ComponentModel.DataAnnotations;

namespace Servicios.Dto
{
    /// <summary>
    /// DTO para transferir fondos del Fondo Global a una cartera virtual
    /// Solo SuperAdmin puede usar este endpoint
    /// </summary>
    public class TransferirFondoGlobalDto
    {
      /// <summary>
        /// Monto a transferir del Fondo Global a la cartera
        /// </summary>
        [Required(ErrorMessage = "El monto es requerido")]
     [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
        public decimal Monto { get; set; }

    /// <summary>
    /// ID de la cartera virtual destino (opcional, si no se especifica usa la del usuario autenticado)
        /// </summary>
      public int? CarteraVirtualDestinoId { get; set; }

        /// <summary>
  /// Descripción de la transferencia
        /// </summary>
     [MaxLength(500)]
      public string Descripcion { get; set; } = "Transferencia administrativa desde Fondo Global";

   /// <summary>
      /// PIN de seguridad del SuperAdmin (opcional para validación extra)
  /// </summary>
  public string? PinSeguridad { get; set; }
    }

    /// <summary>
/// DTO para inyectar capital al Fondo Global
    /// </summary>
    public class InyectarCapitalDto
    {
        /// <summary>
        /// Monto a inyectar al Fondo Global
        /// </summary>
      [Required(ErrorMessage = "El monto es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
        public decimal Monto { get; set; }

   /// <summary>
        /// Descripción de la inyección de capital
        /// </summary>
    [MaxLength(500)]
    public string Descripcion { get; set; } = "Inyección de capital";
    }
}
