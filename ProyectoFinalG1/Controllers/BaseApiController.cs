using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ProyectoFinalG1.Controllers
{
    /// <summary>
    /// Controlador base con métodos reutilizables para todos los controladores de la API.
    /// Proporciona métodos seguros para autenticación y respuestas estándar.
    /// </summary>
    [Authorize]
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
     /// <summary>
        /// Obtiene el ID del usuario autenticado del token JWT de forma segura.
        /// Retorna 0 si no se puede obtener.
        /// </summary>
  /// <returns>ID del usuario o 0 si no está autenticado</returns>
        protected int GetUserId()
        {
  var claim = User.FindFirst(ClaimTypes.NameIdentifier);
   if (claim == null || !int.TryParse(claim.Value, out var userId))
{
      return 0;
     }
            return userId;
    }

        /// <summary>
        /// Obtiene el email del usuario autenticado.
        /// </summary>
    /// <returns>Email del usuario o null</returns>
        protected string? GetUserEmail()
        {
            return User.FindFirst(ClaimTypes.Email)?.Value;
        }

    /// <summary>
  /// Obtiene los roles del usuario autenticado.
  /// </summary>
        /// <returns>Lista de roles</returns>
        protected List<string> GetUserRoles()
        {
   return User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        }

        /// <summary>
        /// Valida que el usuario esté autenticado.
        /// </summary>
    /// <param name="userId">ID del usuario extraído</param>
        /// <returns>True si está autenticado, False en caso contrario</returns>
        protected bool ValidateUserAuthentication(out int userId)
        {
            userId = GetUserId();
    return userId > 0;
     }

  /// <summary>
        /// Verifica si el usuario tiene un rol específico.
        /// </summary>
        /// <param name="role">Rol a verificar</param>
        /// <returns>True si tiene el rol</returns>
        protected bool HasRole(string role)
 {
    return User.IsInRole(role);
        }

        /// <summary>
        /// Retorna una respuesta estándar de éxito.
        /// </summary>
        protected IActionResult OkResponse<T>(string message, T? data = default, int statusCode = 200)
        {
            var response = new
       {
         success = true,
    message,
       data,
              timestamp = DateTime.UtcNow
            };
            return StatusCode(statusCode, response);
        }

        /// <summary>
        /// Retorna una respuesta estándar de error.
        /// </summary>
        protected IActionResult ErrorResponse(string message, int statusCode = 400)
        {
            var response = new
  {
         success = false,
         message,
  timestamp = DateTime.UtcNow
          };
            return StatusCode(statusCode, response);
        }

        /// <summary>
        /// Retorna una respuesta de error con detalles adicionales.
   /// </summary>
        protected IActionResult ErrorResponse(string message, object? details = null, int statusCode = 400)
        {
         var response = new
          {
       success = false,
              message,
      details,
      timestamp = DateTime.UtcNow
     };
  return StatusCode(statusCode, response);
        }
    }
}
