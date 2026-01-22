using System.ComponentModel.DataAnnotations;

namespace Servicios.Dto
{
    public class AprobarPrestamoDto
    {
        [Required(ErrorMessage = "El ID del préstamo es requerido")]
        public int PrestamoId { get; set; }

        /// <summary>
        /// Monto final aprobado (puede ser menor al solicitado)
        /// </summary>
        public decimal MontoFinalAprobado { get; set; }

        /// <summary>
        /// Estado final: "Aprobado" o "Rechazado"
        /// </summary>
        [Required(ErrorMessage = "El estado es requerido")]
        public string Estado { get; set; } = string.Empty;

        /// <summary>
        /// Comentarios del analista sobre la decisión
        /// </summary>
        [MaxLength(1000)]
        public string? Comentarios { get; set; }
    }
}
