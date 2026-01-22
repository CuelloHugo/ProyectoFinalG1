using System.ComponentModel.DataAnnotations;

namespace Datos
{
    public class CarteraVirtual
    {
        public int Id { get; set; }

        // RELACIÓN CON EL USUARIO (Uno a Uno)
        [Required]
        public int UsuarioId { get; set; }
        // Se añade 'virtual' para Lazy Loading
        public virtual Usuario? Usuario { get; set; }

        // DATOS DE LA CARTERA
        [Required]
        [MaxLength(20)]
        public string NumeroCarteraVirtual { get; set; } = string.Empty; // Identificador único interno

        [Required]
        public decimal Saldo { get; set; } = 0m; // Saldo disponible para pagos y retiros

        public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;

        // PROPIEDAD DE VINCULACIÓN CON MOVIMIENTOS (Uno a Muchos)

        // ICollection<Transferencia> TransferenciasEnviadas: Esta cartera es el ORIGEN.
        // **SOLUCIÓN APLICADA: Añadidas 'virtual' e inicialización.**
        // Es el origen de los pagos (de cuotas o retiros a cuenta bancaria).
        public virtual ICollection<Transferencia> TransferenciasEnviadas { get; set; } = new List<Transferencia>();

        // ICollection<Transferencia> TransferenciasRecibidas: Esta cartera es el DESTINO.
        // **SOLUCIÓN APLICADA: Añadidas 'virtual' e inicialización.**
        // Es el destino de los desembolsos de préstamos o depósitos a la cartera.
        public virtual ICollection<Transferencia> TransferenciasRecibidas { get; set; } = new List<Transferencia>();
    }
}
