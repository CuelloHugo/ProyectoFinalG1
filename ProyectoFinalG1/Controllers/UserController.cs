using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Servicios.Dto;
using System.Security.Claims;

[Authorize]
[Route("api/users")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<UserController> _logger;
    
    // Tamaño máximo de imagen: 5MB
    private const long MAX_IMAGE_SIZE = 5 * 1024 * 1024;

    public UserController(IUserService userService, IWebHostEnvironment env, ILogger<UserController> logger)
    {
        _userService = userService;
   _env = env;
        _logger = logger;
    }

    // Helper para obtener el ID del usuario desde el JWT
    private int GetUserIdFromToken() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

    /// <summary>
    /// Lista todos los usuarios. Restringido a SuperAdmin y Analista.
    /// </summary>
 [HttpGet]
    [Authorize(Roles = "SuperAdmin, Analista")]
    public async Task<IActionResult> GetAllUsers([FromQuery] string? role = null)
    {
      var users = await _userService.GetAllUsersAsync(role);
        return Ok(users);
    }

    /// <summary>
    /// Obtiene el perfil del usuario autenticado
    /// </summary>
    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userId = GetUserIdFromToken();
   if (userId <= 0)
   return Unauthorized(new { success = false, message = "Usuario no autenticado." });

        var profile = await _userService.GetUserProfileByIdAsync(userId);
        if (profile == null)
          return NotFound(new { success = false, message = "Usuario no encontrado." });

        return Ok(new { success = true, user = profile });
    }

    /// <summary>
    /// Actualiza el perfil del usuario autenticado (JSON)
    /// PUT /api/users/perfil
    /// </summary>
    [HttpPut("perfil")]
    [Authorize]
 public async Task<IActionResult> UpdateUserProfile([FromBody] UpdateProfileDto model)
    {
        var userId = GetUserIdFromToken();
        if (userId <= 0)
            return Unauthorized(new { success = false, message = "Usuario no autenticado." });

 var result = await _userService.UpdateUserProfileAsync(userId, model);

  if (!result.success)
      return BadRequest(new { success = false, message = result.message });

        return Ok(new
        {
  success = true,
      message = result.message,
            user = result.user
 });
    }

    /// <summary>
    /// Actualiza el perfil del usuario autenticado con imagen (multipart/form-data)
    /// POST /api/users/perfil/editar
    /// </summary>
 [HttpPost("perfil/editar")]
    [Authorize]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(10 * 1024 * 1024)] // Permitir hasta 10MB en la solicitud
    public async Task<IActionResult> UpdateProfileWithPhoto()
    {
    try
        {
            var userId = GetUserIdFromToken();
    if (userId <= 0)
                return Unauthorized(new { success = false, message = "Usuario no autenticado." });

            _logger.LogInformation("📝 Actualizando perfil para usuario {UserId}", userId);

          var form = await Request.ReadFormAsync();

    // Crear DTO con los datos del formulario
      var model = new UpdateProfileDto
        {
      Nombre = form["nombre"].FirstOrDefault()?.Trim(),
            Apellido = form["apellido"].FirstOrDefault()?.Trim(),
 Direccion = form["direccion"].FirstOrDefault()?.Trim(),
                Telefono = form["telefono"].FirstOrDefault()?.Trim(),
         Cedula = form["cedula"].FirstOrDefault()?.Trim(),
Referencia = form["referencia"].FirstOrDefault()?.Trim(),
    TelefonoReferencia = form["telefonoReferencia"].FirstOrDefault()?.Trim()
            };

            _logger.LogInformation("📋 Datos recibidos: Nombre={Nombre}, Apellido={Apellido}",
    model.Nombre, model.Apellido);

            // Procesar imagen si se envió
            var foto = form.Files.GetFile("foto")
        ?? form.Files.GetFile("image")
           ?? form.Files.GetFile("fotoUrl")
   ?? form.Files.GetFile("file")
      ?? form.Files.FirstOrDefault();

            if (foto != null && foto.Length > 0)
  {
  _logger.LogInformation("📷 Procesando imagen: {FileName} ({Size} bytes)",
   foto.FileName, foto.Length);

                // Validar extensión
         var extension = Path.GetExtension(foto.FileName).ToLowerInvariant();
         var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

  if (!extensionesPermitidas.Contains(extension))
 {
          _logger.LogWarning("❌ Extensión no permitida: {Extension}", extension);
           return BadRequest(new
          {
             success = false,
            message = $"Formato de imagen no permitido ({extension}). Use: JPG, PNG, GIF o WEBP"
          });
 }

        // Validar tamaño (5MB máximo)
  if (foto.Length > MAX_IMAGE_SIZE)
      {
         _logger.LogWarning("❌ Imagen muy grande: {Size} bytes", foto.Length);
   return BadRequest(new
     {
     success = false,
        message = "La imagen no puede exceder 5MB"
             });
     }

       // Crear directorio si no existe
         var wwwrootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
    var uploadsFolder = Path.Combine(wwwrootPath, "Uploads", "FotosPerfil");

    if (!Directory.Exists(uploadsFolder))
          {
          Directory.CreateDirectory(uploadsFolder);
          _logger.LogInformation("📁 Directorio creado: {Path}", uploadsFolder);
                }

  // Generar nombre único
        var fileName = $"user_{userId}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
           var filePath = Path.Combine(uploadsFolder, fileName);

        // Guardar archivo
 using (var stream = new FileStream(filePath, FileMode.Create))
  {
          await foto.CopyToAsync(stream);
     }

                _logger.LogInformation("✅ Imagen guardada: {FilePath}", filePath);

       // Generar URL pública
           var baseUrl = $"{Request.Scheme}://{Request.Host}";
          model.FotoUrl = $"{baseUrl}/Uploads/FotosPerfil/{fileName}";

     _logger.LogInformation("🔗 URL de imagen: {FotoUrl}", model.FotoUrl);
            }

            // Actualizar perfil
       var result = await _userService.UpdateUserProfileAsync(userId, model);

          if (!result.success)
            {
     _logger.LogWarning("❌ Error actualizando perfil: {Message}", result.message);
           return BadRequest(new { success = false, message = result.message });
 }

            _logger.LogInformation("✅ Perfil actualizado correctamente para usuario {UserId}", userId);

            return Ok(new
            {
     success = true,
       message = "Perfil actualizado correctamente",
      user = result.user
         });
        }
   catch (Exception ex)
        {
   _logger.LogError(ex, "❌ Error al actualizar perfil");
 return StatusCode(500, new
     {
     success = false,
                message = $"Error al actualizar perfil: {ex.Message}"
       });
 }
    }

  /// <summary>
    /// Sube solo la foto de perfil del usuario autenticado
    /// POST /api/users/foto
    /// </summary>
    [HttpPost("foto")]
    [Authorize]
    [RequestSizeLimit(10 * 1024 * 1024)] // Permitir hasta 10MB en la solicitud
    public async Task<IActionResult> UploadProfilePhoto(IFormFile? file)
    {
   // Si no viene como parámetro, intentar obtener del form
        if (file == null || file.Length == 0)
        {
            var form = await Request.ReadFormAsync();
          file = form.Files.FirstOrDefault();
    }

        if (file == null || file.Length == 0)
    return BadRequest(new { success = false, message = "No se ha proporcionado ningún archivo." });

        var userId = GetUserIdFromToken();
  if (userId <= 0)
 return Unauthorized(new { success = false, message = "Usuario no autenticado." });

        try
  {
            _logger.LogInformation("📷 Subiendo foto para usuario {UserId}: {FileName}", userId, file.FileName);

   // Validar extensión
          var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
      var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        if (!extensionesPermitidas.Contains(extension))
            {
    return BadRequest(new
      {
              success = false,
     message = $"Formato de imagen no permitido ({extension}). Use: JPG, PNG, GIF o WEBP"
                });
       }

   // Validar tamaño (5MB máximo)
            if (file.Length > MAX_IMAGE_SIZE)
    {
            return BadRequest(new
                {
        success = false,
        message = "La imagen no puede exceder 5MB"
     });
            }

        var wwwrootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploadsFolder = Path.Combine(wwwrootPath, "Uploads", "FotosPerfil");

            if (!Directory.Exists(uploadsFolder))
 Directory.CreateDirectory(uploadsFolder);

            var fileName = $"user_{userId}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
    var filePath = Path.Combine(uploadsFolder, fileName);

 using (var stream = new FileStream(filePath, FileMode.Create))
            {
         await file.CopyToAsync(stream);
}

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
    var fotoUrl = $"{baseUrl}/Uploads/FotosPerfil/{fileName}";

       _logger.LogInformation("✅ Foto guardada: {FotoUrl}", fotoUrl);

          var result = await _userService.UpdateUserPhotoAsync(
   userId,
       new UpdateProfileDto { FotoUrl = fotoUrl }
          );

 if (!result.success)
         return BadRequest(new { success = false, message = result.message });

  return Ok(new
   {
        success = true,
   message = "Foto actualizada correctamente",
      fotoUrl = fotoUrl,
                user = result.user
 });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error al guardar la foto");
        return StatusCode(500, new
       {
         success = false,
          message = $"Error al guardar la foto: {ex.Message}"
    });
     }
    }

    /// <summary>
    /// Verifica si una imagen existe y es accesible
    /// GET /api/users/verificar-imagen?url=...
    /// </summary>
    [HttpGet("verificar-imagen")]
    [AllowAnonymous]
    public IActionResult VerificarImagen([FromQuery] string? url)
    {
  if (string.IsNullOrEmpty(url))
         return BadRequest(new { success = false, message = "URL no proporcionada" });

        try
        {
      var uri = new Uri(url);
            var relativePath = uri.AbsolutePath.TrimStart('/');
   var wwwrootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
       var fullPath = Path.Combine(wwwrootPath, relativePath.Replace("/", Path.DirectorySeparatorChar.ToString()));

     var existe = System.IO.File.Exists(fullPath);

     return Ok(new
        {
success = existe,
         url = url,
            relativePath = relativePath,
            fullPath = fullPath,
           existe = existe,
message = existe ? "La imagen existe" : "La imagen no existe"
            });
        }
        catch (Exception ex)
      {
       return Ok(new
         {
           success = false,
  url = url,
         error = ex.Message
   });
        }
    }

    /// <summary>
    /// Cambia el estado de un usuario (Solo SuperAdmin)
    /// PUT /api/users/{userId}/estado
    /// </summary>
    [HttpPut("{userId}/estado")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> ChangeUserStatus(int userId, [FromBody] CambiarEstadoDto model)
    {
  var result = await _userService.ChangeUserStatusAsync(userId, model.Estado);
        if (!result.success)
            return BadRequest(new { success = false, message = result.message });
     return Ok(new { success = true, message = result.message, user = result.user });
    }

  /// <summary>
    /// Elimina un usuario (verificando que no tenga préstamos activos)
    /// Solo SuperAdmin
    /// </summary>
    [HttpDelete("{userId}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteUser(int userId)
    {
        var (success, message) = await _userService.DeleteUserAsync(userId);
   if (!success)
 return BadRequest(new { success = false, message });
        return Ok(new { success = true, message });
    }

    /// <summary>
    /// Elimina un usuario de forma FORZADA incluyendo todos sus datos relacionados
    /// Solo SuperAdmin - USAR CON PRECAUCIÓN
    /// DELETE /api/users/{userId}/force
    /// </summary>
  [HttpDelete("{userId}/force")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> ForceDeleteUser(int userId)
    {
        var currentUserId = GetUserIdFromToken();
        if (currentUserId == userId)
            return BadRequest(new { success = false, message = "No puedes eliminar tu propia cuenta." });

        var (success, message) = await _userService.ForceDeleteUserAsync(userId);
        if (!success)
    return BadRequest(new { success = false, message });
        return Ok(new { success = true, message });
    }

    /// <summary>
    /// Obtiene el perfil de un usuario por ID (Solo SuperAdmin/Analista)
    /// GET /api/users/{userId}
    /// </summary>
    [HttpGet("{userId}")]
    [Authorize(Roles = "SuperAdmin, Analista")]
    public async Task<IActionResult> GetUserById(int userId)
    {
        var profile = await _userService.GetUserProfileByIdAsync(userId);
        if (profile == null)
       return NotFound(new { success = false, message = "Usuario no encontrado." });
        return Ok(new { success = true, user = profile });
    }

    /// <summary>
    /// Actualiza el perfil de un usuario específico (Solo SuperAdmin)
    /// PUT /api/users/{userId}/editar
    /// </summary>
    [HttpPut("{userId}/editar")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> UpdateUserById(int userId, [FromBody] UpdateProfileDto model)
 {
        var result = await _userService.UpdateUserProfileAsync(userId, model);
  if (!result.success)
     return BadRequest(new { success = false, message = result.message });
   return Ok(new { success = true, message = result.message, user = result.user });
    }
}

/// <summary>
/// DTO para cambiar el estado del usuario
/// </summary>
public class CambiarEstadoDto
{
    public string Estado { get; set; } = "Activo";
}
