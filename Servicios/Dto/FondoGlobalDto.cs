using System;
using System.ComponentModel.DataAnnotations;

namespace Servicios.Dto
{
    public class FondoGlobalDto
    {
        public int Id { get; set; } // Debería ser siempre 1

        [Required]
        public decimal SaldoActual { get; set; }

        [Required]
        public DateTime FechaUltimaActualizacion { get; set; }

        // Campo calculado: Es útil saber cuánto dinero está "reservado" para desembolsos.
        public decimal MontoComprometido { get; set; }
    }
}
