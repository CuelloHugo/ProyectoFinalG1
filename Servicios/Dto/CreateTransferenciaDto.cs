using System.ComponentModel.DataAnnotations;

namespace Servicios.Dto
{
    public class CreateTransferenciaDto
    {
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Monto { get; set; }

        [Required]
        [MaxLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        // --- Origen: Solo uno DEBE ser NO NULO ---
        public int? CarteraVirtualOrigenId { get; set; }
        public int? CuentaBancariaOrigenId { get; set; }
        public int? FondoGlobalOrigenId { get; set; }

        // --- Destino: Solo uno DEBE ser NO NULO ---
        public int? CarteraVirtualDestinoId { get; set; }
        public int? CuentaBancariaDestinoId { get; set; }
        public int? FondoGlobalDestinoId { get; set; }

        // Si el origen es una cuenta bancaria simulada, se requiere su clave para autorización
        public string? PinOrigen { get; set; }
    }
}
