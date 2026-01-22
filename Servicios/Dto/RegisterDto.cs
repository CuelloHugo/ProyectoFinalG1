using System.ComponentModel.DataAnnotations;

namespace Servicios.Dto
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        public string Email { get; set; } = string.Empty; // Usado como UserName

        [Required(ErrorMessage = "La contraseña es requerida")]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es requerido")]
        [MaxLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es requerido")]
        [MaxLength(50, ErrorMessage = "El apellido no puede exceder 50 caracteres")]
        public string Apellido { get; set; } = string.Empty;

        // Se pueden añadir aquí Dirección, Teléfono, etc. si son obligatorios al registrar.
        [MaxLength(20, ErrorMessage = "La cédula no puede exceder 20 caracteres")]
        public string? Cedula { get; set; }

        [MaxLength(20, ErrorMessage = "El teléfono no puede exceder 20 caracteres")]
        [Phone(ErrorMessage = "Formato de teléfono no válido")]
        public string? Telefono { get; set; }

        [MaxLength(250, ErrorMessage = "La dirección no puede exceder 250 caracteres")]
        public string? Direccion { get; set; }
    }
}
