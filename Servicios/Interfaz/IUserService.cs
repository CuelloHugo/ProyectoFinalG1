// Application/Services/Interfaces/IUserService.cs

using Servicios.Dto;

namespace Application.Services.Interfaces
{
    public interface IUserService
    {
        /// <summary>
        /// Obtiene todos los usuarios, opcionalmente filtrados por rol
        /// </summary>
        Task<IEnumerable<UserResponseDto>> GetAllUsersAsync(string? role = null);
        
        /// <summary>
        /// Obtiene el perfil completo de un usuario por su ID
        /// </summary>
        Task<UserResponseDto?> GetUserProfileByIdAsync(int userId);
    
        /// <summary>
        /// Actualiza el perfil del usuario
        /// </summary>
        Task<(bool success, string message, UserResponseDto? user)> UpdateUserProfileAsync(int userId, UpdateProfileDto model);
        
        /// <summary>
        /// Actualiza solo la foto de perfil del usuario
        /// </summary>
        Task<(bool success, string message, UserResponseDto? user)> UpdateUserPhotoAsync(int userId, UpdateProfileDto model);
        
        /// <summary>
        /// Cambia el estado del usuario (Activo, Inactivo, Suspendido)
        /// </summary>
        Task<(bool success, string message, UserResponseDto? user)> ChangeUserStatusAsync(int userId, string estado);
      
        /// <summary>
        /// Elimina un usuario (verifica que no tenga préstamos activos)
        /// </summary>
        Task<(bool success, string message)> DeleteUserAsync(int userId);
     
        /// <summary>
        /// Elimina un usuario de forma forzada incluyendo todas sus relaciones (Solo SuperAdmin)
        /// </summary>
        Task<(bool success, string message)> ForceDeleteUserAsync(int userId);

        // ═══════════════════════════════════════════════════════════════
        // NUEVA (TAREA 4): Reinicio de estado del cliente
        // ═══════════════════════════════════════════════════════════════
        
        /// <summary>
        /// Reinicia el estado de un cliente cuando su préstamo queda completamente pagado.
        /// Marca el préstamo como FINALIZADO y habilita al cliente para solicitar nuevo préstamo.
        /// </summary>
        Task<(bool success, string message)> ReiniciarEstadoClienteAsync(int prestamoId, int analistaId);
    }
}
