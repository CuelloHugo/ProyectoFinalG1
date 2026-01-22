using System.Collections.Generic;
using System.Linq;

namespace Servicios.Dto
{
    /// <summary>
    /// DTO completo de respuesta de usuario con todos los datos del perfil
    /// </summary>
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string? Email { get; set; } = string.Empty;
        public string? UserName { get; set; }
        
        // Datos personales
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string NombreCompleto => $"{Nombre} {Apellido}".Trim();
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public string? Cedula { get; set; }
        public string? Referencia { get; set; }
        public string? TelefonoReferencia { get; set; }
        
        // Foto de perfil
        public string? FotoUrl { get; set; }
        
        // Estado y fechas
        public string Estado { get; set; } = "Activo";
        public DateTime FechaRegistro { get; set; }
        public DateTime? FechaActualizacion { get; set; }
        
        // Roles y permisos
        public List<string> Roles { get; set; } = new();
        public string RolPrincipal => Roles.FirstOrDefault() ?? "Cliente";
        
        // Datos financieros (para clientes)
        public int? CarteraVirtualId { get; set; }
        public decimal? SaldoCartera { get; set; }
   
        // Datos de empleado (para analistas/admin)
        public string? Cargo { get; set; }
        public decimal? Sueldo { get; set; }
    }

    /// <summary>
    /// DTO simplificado para actualización de foto
    /// </summary>
    public class UpdateFotoDto
    {
        public string FotoUrl { get; set; } = string.Empty;
    }
    
    /// <summary>
    /// DTO para respuesta de perfil del usuario autenticado
    /// </summary>
    public class ProfileResponseDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public UserResponseDto? User { get; set; }
    }
}
