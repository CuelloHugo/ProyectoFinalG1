using System.ComponentModel.DataAnnotations;

namespace Servicios.Dto
{
    public class CreateCuentaBancariaDto
    {
        [Required]
        [MaxLength(50)]
        public string NumeroCuenta { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string NombreBanco { get; set; } = string.Empty;

        [Required]
        // Esta es la clave/PIN que el servicio debe hashear y guardar como PasswordHash
        public string ClaveSimulada { get; set; } = string.Empty;
    }
}
