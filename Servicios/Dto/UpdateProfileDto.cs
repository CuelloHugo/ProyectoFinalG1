using System.ComponentModel.DataAnnotations;

namespace Servicios.Dto
{
    /// <summary>
    /// DTO para actualizar el perfil del usuario
    /// </summary>
    public class UpdateProfileDto
    {
        [MaxLength(50)]
        public string? Nombre { get; set; }

        [MaxLength(50)]
        public string? Apellido { get; set; }

        [MaxLength(250)]
        public string? Direccion { get; set; }

        [MaxLength(20)]
        [Phone(ErrorMessage = "Formato de teléfono no válido")]
        public string? Telefono { get; set; }

        [MaxLength(20)]
        public string? Cedula { get; set; }

        [MaxLength(50)]
        public string? Referencia { get; set; }

        [MaxLength(20)]
        [Phone(ErrorMessage = "Formato de teléfono no válido")]
        public string? TelefonoReferencia { get; set; }

        [MaxLength(500)]
        public string? FotoUrl { get; set; }

        /// <summary>
        /// Indica si se debe eliminar la foto actual
        /// </summary>
        public bool EliminarFoto { get; set; } = false;
    }
}
