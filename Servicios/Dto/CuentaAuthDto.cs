using System.ComponentModel.DataAnnotations;

// Asumimos que esta clase está en tu carpeta Servicios.Dto o Infrastructure.Data.DTOs.Finanzas

public class CuentaAuthDto
{
    /// <summary>
    /// Número único de la cuenta bancaria externa a autenticar.
    /// </summary>
    [Required(ErrorMessage = "El número de cuenta es obligatorio.")]
    [MaxLength(50)]
    public string NumeroCuenta { get; set; } = string.Empty;

    /// <summary>
    /// El PIN o Clave simulada que se hashea y verifica contra el PasswordHash almacenado.
    /// </summary>
    [Required(ErrorMessage = "El PIN/Clave es obligatorio.")]
    [StringLength(20, MinimumLength = 4, ErrorMessage = "El PIN debe tener entre 4 y 20 caracteres.")]
    public string Pin { get; set; } = string.Empty;
}
