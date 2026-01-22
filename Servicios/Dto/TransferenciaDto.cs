using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Servicios.Dto
{
    // DTO utilizado para devolver el registro histórico de una transacción financiera.
    public class TransferenciaDto
    {
      public int Id { get; set; }

   [Required]
        public decimal Monto { get; set; }

     [Required]
    public DateTime Fecha { get; set; }

    [MaxLength(500)]
     public string? Descripcion { get; set; }

      // --- ORIGEN ---
        public string OrigenTipo { get; set; } = string.Empty;
        public int? OrigenId { get; set; }

        public string OrigenDetalle { get; internal set; } = string.Empty;

        // --- DESTINO ---
  public string DestinoTipo { get; set; } = string.Empty;
     public int? DestinoId { get; set; }

    public string DestinoDetalle { get; internal set; } = string.Empty;

        // Si es un movimiento de entrada a la cartera virtual del usuario
     public bool Entrada { get; internal set; }
    }
}

