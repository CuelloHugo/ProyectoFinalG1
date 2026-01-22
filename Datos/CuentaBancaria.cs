using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Datos
{
    // Esta entidad representa una cuenta de depósito y retiro administrada por el sistema.
    // Soporta simulación de login/PIN para autorizar transferencias.
    public class CuentaBancaria
    {
        public int Id { get; set; }

        // DATOS DE LA CUENTA
        [Required]
        [MaxLength(50)]
        public string NumeroCuenta { get; set; } = string.Empty; // Identificador único de la cuenta

        [Required]
        [MaxLength(100)]
        public string NombreBanco { get; set; } = string.Empty; // Nombre de la institución (ej: Tu Plataforma Financiera)

        // CAMPO CRÍTICO: Se utiliza para autorizar transferencias.
        // Debe ser guardado como un HASH cifrado, no como texto plano.
        [Required]
        [MaxLength(256)] // Suficiente para un hash SHA-256
        public string PasswordHash { get; set; } = string.Empty;
        //[Required]
        //public DateTime FechaRegistro { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")] // Asegura el tipo de dato en la DB
        public decimal Saldo { get; set; } // Saldo disponible en esta cuenta

        // RELACIÓN CON EL USUARIO (Muchos a Uno)
        [Required]
        public int UsuarioId { get; set; }
        public virtual Usuario? Usuario { get; set; } // El dueño de la cuenta

        // RELACIÓN CON TRANSFERENCIAS (Uno a Muchos)

        // ICollection<Transferencia> TransferenciasEnviadas: Esta cuenta es el ORIGEN.
        // **CORRECCIÓN APLICADA: Añadido 'virtual' e inicialización.**
        public virtual ICollection<Transferencia> TransferenciasEnviadas { get; set; } = new List<Transferencia>();

        // ICollection<Transferencia> TransferenciasRecibidas: Esta cuenta es el DESTINO.
        // **CORRECCIÓN APLICADA: Añadido 'virtual' e inicialización.**
        public virtual ICollection<Transferencia> TransferenciasRecibidas { get; set; } = new List<Transferencia>();
    }
}

