using System;
using System.ComponentModel.DataAnnotations;

namespace Datos
{
    /// <summary>
 /// Mensaje dentro de un ticket de soporte
    /// </summary>
    public class MensajeSoporte
    {
      public int Id { get; set; }

     public int TicketSoporteId { get; set; }
     public virtual TicketSoporte? Ticket { get; set; }

        public int UsuarioId { get; set; }
        public virtual Usuario? Usuario { get; set; }

        [Required, MaxLength(2000)]
      public string Mensaje { get; set; } = string.Empty;
        
        public DateTime FechaEnvio { get; set; } = DateTime.UtcNow;

        /// <summary>
/// Indica si el mensaje fue enviado por el cliente (true) o por soporte (false)
 /// </summary>
        public bool EsCliente { get; set; }
        
        /// <summary>
  /// Indica si el mensaje ha sido leído
 /// </summary>
public bool Leido { get; set; } = false;
        
        /// <summary>
        /// Fecha en que se leyó el mensaje
     /// </summary>
 public DateTime? FechaLectura { get; set; }
    }
}
