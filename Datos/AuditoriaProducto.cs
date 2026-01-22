using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Datos
{
    /// <summary>
    /// Entidad para registrar auditoría de cambios en productos de préstamo.
    /// Registra: Usuario, Fecha, Valor anterior, Valor nuevo.
    /// Solo el SuperAdmin puede realizar estos cambios.
    /// </summary>
    public class AuditoriaProducto
    {
  public int Id { get; set; }

        /// <summary>
    /// ID del producto modificado
   /// </summary>
  [Required]
        public int ProductoPrestamoId { get; set; }

[ForeignKey("ProductoPrestamoId")]
  public virtual ProductoPrestamo? ProductoPrestamo { get; set; }

 /// <summary>
/// ID del usuario que realizó el cambio (SuperAdmin)
      /// </summary>
        public int? UsuarioId { get; set; }

  [ForeignKey("UsuarioId")]
        public virtual Usuario? Usuario { get; set; }

        /// <summary>
        /// Tipo de cambio: "TasaInteres", "Activacion", "Desactivacion"
        /// </summary>
        [Required]
  [MaxLength(50)]
        public string TipoCambio { get; set; } = string.Empty;

        /// <summary>
        /// Campo que fue modificado
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string CampoModificado { get; set; } = string.Empty;

        /// <summary>
/// Valor anterior del campo
        /// </summary>
   [MaxLength(100)]
        public string ValorAnterior { get; set; } = string.Empty;

        /// <summary>
        /// Nuevo valor del campo
        /// </summary>
     [MaxLength(100)]
    public string ValorNuevo { get; set; } = string.Empty;

        /// <summary>
        /// Fecha y hora del cambio
     /// </summary>
        [Required]
    public DateTime FechaCambio { get; set; } = DateTime.UtcNow;

        /// <summary>
      /// Motivo o descripción del cambio
        /// </summary>
        [MaxLength(500)]
        public string? Descripcion { get; set; }

        /// <summary>
  /// IP desde donde se realizó el cambio (opcional, para seguridad)
        /// </summary>
   [MaxLength(50)]
        public string? DireccionIP { get; set; }
  }
}
