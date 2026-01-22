using System.ComponentModel.DataAnnotations;

namespace Datos
{
    // Entidad CRÍTICA que representa el capital disponible del negocio para prestar.
    // Debería ser un registro SINGLETON (solo un registro en la tabla).
    public class FondoGlobal
    {
        public int Id { get; set; }

        [Required] // Debe existir un saldo, aunque sea 0
        public decimal SaldoActual { get; set; }

        public DateTime FechaUltimaActualizacion { get; set; }
    }
}
