using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Datos
{
    // Representa una solicitud de préstamo que pasa por un ciclo de aprobación.
 // Representa una solicitud de préstamo que, al ser aprobada, se convierte en un contrato activo.
    public class Prestamo
    {
        [Key]
        public int Id { get; set; }

        // RELACIONES
        [Required]
        public int UsuarioId { get; set; } // Cliente que solicitó
  public virtual Usuario Usuario { get; set; } = null!;

        public int? AnalistaId { get; set; } // Es nullable (?) hasta que se aprueba o rechaza.
  public virtual Usuario? Analista { get; set; }

        [Required]
     public int ProductoPrestamoId { get; set; }
        public virtual ProductoPrestamo ProductoPrestamo { get; set; } = null!;

        public virtual ICollection<Cuota> Cuotas { get; set; } = new List<Cuota>();
      public virtual ICollection<Documento> Documentos { get; set; } = new List<Documento>();

        // MONTOS Y TASAS
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal MontoSolicitado { get; set; } // Lo que el cliente pidió

        [Required]
  [Range(0.01, double.MaxValue)]
        public decimal MontoAprobado { get; set; } // Monto que realmente se desembolsa

        [Required]
        [Range(0, double.MaxValue)]
   public decimal GananciaTotalFija { get; set; } // Ganancia total fija del Producto Prestamo

        /// <summary>
        /// Tasa de interés aplicada al préstamo (%)
        /// Puede ser diferente a la del producto si fue personalizada
        /// </summary>
        [Required]
        [Range(0, 100)]
        public decimal TasaInteresAplicada { get; set; }

  [Required]
    [Range(0, double.MaxValue)]
        public decimal SaldoPendiente { get; set; } // Capital pendiente de pago

  [Required]
        [Range(0, double.MaxValue)]
        public decimal GananciaPendiente { get; set; } // Intereses y Mora pendientes de cobro

        // PLAZO Y CONDICIONES
        public int PlazoMeses { get; set; }

        // INFORMACIÓN CREDITICIA (Para evaluación del cliente)
        [Range(0, double.MaxValue)]
        public decimal IngresoMensual { get; set; }

 [MaxLength(50)]
 public string? TipoVivienda { get; set; }

        public bool TieneOtrasDeudas { get; set; }
      public bool EsEmprendedor { get; set; }

        [MaxLength(500)]
        public string? DescripcionNegocio { get; set; }

        // ESTADO Y FECHAS
        [Required]
        [MaxLength(50)]
        public string Estado { get; set; } = "Pendiente"; // Ej: "Solicitado", "Aprobado", "Rechazado", "Activo", "Pagado"

        [Required]
        public DateTime FechaSolicitud { get; set; } = DateTime.UtcNow;
     public DateTime? FechaAprobacion { get; set; }
   public DateTime? FechaDesembolso { get; set; } // Fecha de inicio del contrato y cálculo de cuotas
   public DateTime? FechaVencimiento { get; set; }
        public DateTime? FechaCierre { get; set; } // Nueva propiedad para registrar la fecha de cierre del préstamo

        // OBSERVACIONES
        [MaxLength(500)]
        public string? Motivo { get; set; } // Razones de solicitud o rechazo/aprobación
    }
}

