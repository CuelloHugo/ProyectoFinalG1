using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Datos
{
 public class Pago
 {
 [Key]
 public int Id { get; set; }

 [Required]
 public int PrestamoId { get; set; }

 [ForeignKey("PrestamoId")]
 public virtual Prestamo? Prestamo { get; set; }

 // Total recibido (capital + penalidad)
 [Required]
 [Column(TypeName = "decimal(18,2)")]
 public decimal Monto { get; set; }

 // Capital aplicado al saldo del préstamo
 [Column(TypeName = "decimal(18,2)")]
 public decimal MontoCapital { get; set; }

 // Penalidad aplicada por pago anticipado
 [Column(TypeName = "decimal(18,2)")]
 public decimal MontoPenalidad { get; set; }

 [Required]
 public DateTime FechaPago { get; set; }

 [Required]
 [MaxLength(50)]
 public string Tipo { get; set; } = string.Empty; // Ej: "PAGO_ANTICIPADO"

 [Required]
 [MaxLength(50)]
 public string Estado { get; set; } = string.Empty; // Ej: "COMPLETADO"

 public int? AnalistaId { get; set; }

 [MaxLength(50)]
 public string? MetodoPago { get; set; }

 [MaxLength(500)]
 public string? Observacion { get; set; }
 }
}
