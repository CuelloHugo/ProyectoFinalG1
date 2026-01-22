using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Servicios.Constants;
using Servicios.Dto;

namespace ProyectoFinalG1.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Inicia sesión (Acceso público). Genera el JWT con los roles del usuario.
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
          if (!ModelState.IsValid)
              return BadRequest(new { message = "Datos inválidos", errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            var (success, token, message, userDto) = await _authService.LoginAsync(model);

        if (!success) return Unauthorized(new { message });

        return Ok(new { token, user = userDto });
        }

        /// <summary>
        /// Registra un nuevo Cliente (Acceso público).
        /// </summary>
 [HttpPost("register/client")]
     [AllowAnonymous]
public async Task<IActionResult> RegisterClient([FromBody] RegisterDto model)
        {
            if (!ModelState.IsValid)
  return BadRequest(new { message = "Datos inválidos", errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            var (success, message, user) = await _authService.RegisterClientAsync(model);

      if (!success) return BadRequest(new { message });

         return Ok(new { message = "Cliente registrado exitosamente." });
      }

        /// <summary>
        /// Registra un nuevo Analista. Requiere el rol de SuperAdmin.
  /// </summary>
  [HttpPost("register/analyst")]
        [Authorize(Roles = RoleConstants.SuperAdmin)] // Solo SuperAdmin
        public async Task<IActionResult> RegisterAnalyst([FromBody] RegisterAnalystDto model)
 {
            if (!ModelState.IsValid)
      return BadRequest(new { message = "Datos inválidos", errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            var (success, message, user) = await _authService.RegisterAnalystAsync(model);

          if (!success) return BadRequest(new { message });

      return Ok(new { message = "Analista registrado exitosamente.", userId = user?.Id });
        }
    }
}
