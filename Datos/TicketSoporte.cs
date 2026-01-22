using System.ComponentModel.DataAnnotations;

namespace Datos
{
    /// <summary>
    /// Ticket de soporte para comunicación Cliente ↔ Analista ↔ SuperAdmin
    /// </summary>
    public class TicketSoporte
    {
        public int Id { get; set; }

        // Cliente que creó el ticket
        public int ClienteId { get; set; }
        public virtual Usuario? Cliente { get; set; }
        
        // Analista asignado (opcional)
        public int? AnalistaAsignadoId { get; set; }
        public virtual Usuario? AnalistaAsignado { get; set; }

        [Required, MaxLength(200)]
        public string Asunto { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string Categoria { get; set; } = "General"; // General, Préstamos, Pagos, Cuenta, Otro
        
        [MaxLength(20)]
        public string Prioridad { get; set; } = "Normal"; // Baja, Normal, Alta, Urgente
        
        [MaxLength(30)]
        public string Estado { get; set; } = "Abierto"; // Abierto, EnProceso, Resuelto, Cerrado
      
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaUltimoMensaje { get; set; }
        public DateTime? FechaCierre { get; set; }

        public ICollection<MensajeSoporte> Mensajes { get; set; } = new List<MensajeSoporte>();
    }
}
