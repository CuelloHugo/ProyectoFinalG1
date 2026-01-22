using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Datos
{
    // Registra todos los movimientos de fondos (entre Cuentas, Cartera, y Fondo Global).
    public class Transferencia
    {
        public int Id { get; set; }

        // --- ORIGEN DE LOS FONDOS ---
        // Solo uno de los siguientes DEBE tener valor.

        // Origen desde una Cuenta Bancaria de Usuario
        public int? CuentaBancariaOrigenId { get; set; }
        public virtual CuentaBancaria? CuentaOrigen { get; set; }

        // Origen desde la Cartera Virtual del Usuario (Ej: Pago de cuota, Retiro)
        public int? CarteraVirtualOrigenId { get; set; }
        public virtual CarteraVirtual? CarteraVirtualOrigen { get; set; }

        // Origen desde el Fondo Global (Ej: Desembolso de préstamo)
        // **SOLUCIÓN APLICADA: Reemplaza el booleano 'AfectaFondoGlobal' por FK opcional.**
        public int? FondoGlobalOrigenId { get; set; }
        public virtual FondoGlobal? FondoGlobalOrigen { get; set; }

        // --- DESTINO DE LOS FONDOS ---
        // Solo uno de los siguientes DEBE tener valor.

        // Destino a una Cuenta Bancaria de Usuario (Ej: Depósito)
        // **SOLUCIÓN APLICADA: Estandarización de nombre.**
        public int? CuentaBancariaDestinoId { get; set; }
        public virtual CuentaBancaria? CuentaDestino { get; set; }

        // Destino a la Cartera Virtual del Usuario (Ej: Desembolso de préstamo, Depósito)
        public int? CarteraVirtualDestinoId { get; set; }
        public virtual CarteraVirtual? CarteraVirtualDestino { get; set; }

        // Destino al Fondo Global (Ej: Pago de cuota de interés y capital)
        // **SOLUCIÓN APLICADA: Reemplaza el booleano 'AfectaFondoGlobal' por FK opcional.**
        public int? FondoGlobalDestinoId { get; set; }
        public virtual FondoGlobal? FondoGlobalDestino { get; set; }

        // --- DATOS DE LA TRANSACCIÓN ---
        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Monto { get; set; }

        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string? Descripcion { get; set; } // Ej: "Pago Cuota #5", "Retiro a Cuenta Personal"

        [Required]
        [MaxLength(50)]
        public string Estado { get; set; } = "Completada"; // Ej: "Pendiente", "Fallida", "Completada"
    }
}

