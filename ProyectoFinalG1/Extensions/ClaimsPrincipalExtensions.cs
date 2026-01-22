using System.Security.Claims;

namespace ProyectoFinalG1.Extensions
{
    /// <summary>
    /// Extensiones para ClaimsPrincipal para acceder a información del usuario autenticado
    /// Centraliza la lógica de extracción de claims del token JWT
    /// </summary>
    public static class ClaimsPrincipalExtensions
    {
   /// <summary>
        /// Obtiene el ID del usuario autenticado desde el token JWT
        /// </summary>
        /// <returns>ID del usuario, o 0 si no está autenticado</returns>
        public static int GetUserId(this ClaimsPrincipal user)
 {
  if (user?.Identity?.IsAuthenticated != true)
      return 0;

        var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
      return int.TryParse(idClaim, out var id) ? id : 0;
        }

    /// <summary>
        /// Obtiene el rol del usuario autenticado
      /// </summary>
        /// <returns>Rol del usuario, o string vacío si no tiene rol</returns>
        public static string GetUserRole(this ClaimsPrincipal user)
        {
            if (user?.Identity?.IsAuthenticated != true)
        return string.Empty;

          return user.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
    }

        /// <summary>
        /// Obtiene el email del usuario autenticado
        /// </summary>
        /// <returns>Email del usuario, o string vacío si no tiene email</returns>
 public static string GetUserEmail(this ClaimsPrincipal user)
        {
 if (user?.Identity?.IsAuthenticated != true)
      return string.Empty;

          return user.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
 }

        /// <summary>
        /// Verifica si el usuario tiene un rol específico
        /// </summary>
     public static bool HasRole(this ClaimsPrincipal user, string role)
        {
      if (user?.Identity?.IsAuthenticated != true)
   return false;

         return user.IsInRole(role);
     }

      /// <summary>
    /// Obtiene el nombre del usuario autenticado
        /// </summary>
        public static string GetUsername(this ClaimsPrincipal user)
        {
            if (user?.Identity?.IsAuthenticated != true)
        return string.Empty;

         return user.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
        }
    }
}
