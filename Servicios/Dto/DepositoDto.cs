using System.ComponentModel.DataAnnotations;

namespace Servicios.Dto
{
  public class DepositoDto
    {
     [Required(ErrorMessage = "El número de cuenta de origen es obligatorio.")]
        public string NumeroCuentaOrigen { get; set; } = string.Empty;

        [Required(ErrorMessage = "El PIN es obligatorio.")]
 public string Pin { get; set; } = string.Empty;

  [Required(ErrorMessage = "El número de cartera de destino es obligatorio.")]
        public string NumeroCarteraDestino { get; set; } = string.Empty;

[Required(ErrorMessage = "El monto es obligatorio.")]
     [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "El monto debe ser positivo y mayor a cero.")]
   public decimal Monto { get; set; }

        [MaxLength(255)]
   public string? Descripcion { get; set; }
    }
}
