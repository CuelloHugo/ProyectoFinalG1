using System.ComponentModel.DataAnnotations;

namespace Servicios.Dto
{
  public class RetiroDto
    {
   [Required(ErrorMessage = "El monto de retiro es obligatorio.")]
   [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "El monto debe ser positivo y mayor a cero.")]
    public decimal Monto { get; set; }

     [MaxLength(255)]
   public string? Descripcion { get; set; }
   
        [Required(ErrorMessage = "El número de cuenta destino es obligatorio.")]
        public string NumeroCuentaDestino { get; set; } = string.Empty;
    }
}


