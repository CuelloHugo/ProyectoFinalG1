using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Datos
{
    // Hereda de IdentityUser<int> para tener las propiedades de seguridad
    public class Usuario : IdentityUser<int>
    {
        // --- CAMPOS DE PERFIL (Anulables para Analistas/Admins) ---
        [MaxLength(50)]
        public string? Nombre { get; set; }

        [MaxLength(50)]
        public string? Apellido { get; set; }

        [MaxLength(250)]
        public string? Direccion { get; set; }

        [MaxLength(20)]
        public string? Telefono { get; set; }
    
        public string Cedula { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Referencia { get; set; } // Nombre de la persona de referencia

        [MaxLength(20)]
        public string? TelefonoReferencia { get; set; }

        [MaxLength(500)]
        public string? FotoUrl { get; set; } // URL de la foto del perfil

        // --- ESTADO DEL USUARIO ---
        /// <summary>
        /// Estado del usuario: "Activo", "Inactivo", "Suspendido"
        /// </summary>
        [MaxLength(20)]
        public string Estado { get; set; } = "Activo";

        /// <summary>
        /// Fecha de última actualización del perfil
        /// </summary>
        public DateTime? FechaActualizacion { get; set; }

        // --- CAMPOS DE EMPLEADO/ANALISTA (Anulables para Clientes) ---
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Sueldo { get; set; }

        [MaxLength(50)]
        public string? Cargo { get; set; } // Ej: "Analista de Crédito", "Administrador"
        
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

        // --- RELACIONES FINANCIERAS ---

        // 1. CARTERA VIRTUAL: Uno-a-Uno (Solo una cartera por Usuario)
        public virtual CarteraVirtual? CarteraVirtual { get; set; }

        // 2. CUENTAS BANCARIAS: Uno-a-Muchos (Colección)
        public virtual ICollection<CuentaBancaria> CuentasBancarias { get; set; } = new List<CuentaBancaria>();

        // --- RELACIONES CON PRÉSTAMOS (Uno a Muchos) ---

        // Préstamos solicitados por el usuario
        public virtual ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();

        // Préstamos asignados al analista (si el usuario es un empleado)
        public virtual ICollection<Prestamo> PrestamosAnalizados { get; set; } = new List<Prestamo>();
   
        public virtual ICollection<Notificacion> Notificaciones { get; set; } = new List<Notificacion>();
        public virtual ICollection<TicketSoporte> TicketsSoporteCreados { get; set; } = new List<TicketSoporte>();
        public virtual ICollection<MensajeSoporte> MensajesSoporteEnviados { get; set; } = new List<MensajeSoporte>();

        // --- PROPIEDADES COMPUTADAS ---
        /// <summary>
        /// Nombre completo del usuario
        /// </summary>
        [NotMapped]
        public string NombreCompleto => $"{Nombre} {Apellido}".Trim();
    }
}




