using System.ComponentModel.DataAnnotations;

namespace Servicios.Dto
{
    public class RegisterAnalystDto : RegisterDto // Hereda de RegisterDto (Email, Pass, Nombre, Apellido)
    {
        // Campos específicos de Empleado/Analista de la entidad Usuario.cs
        // Ahora son opcionales con valores por defecto
        public decimal? Sueldo { get; set; }

        [MaxLength(50)]
        public new string? Telefono { get; set; } // Usamos 'new' para ocultar el miembro heredado

        [MaxLength(50)]
        public string? Cargo { get; set; } = "Analista de Crédito"; // Valor por defecto
    }
}
