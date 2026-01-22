using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Servicios.Dto;
using System.Security.Claims;

namespace ProyectoFinalG1.Controllers
{
    /// <summary>
    /// Controlador de Perfil de Usuario
  /// Endpoints para obtener, actualizar y gestionar el perfil del usuario autenticado
    /// </summary>
    [Authorize]
    [Route("api/profile")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
   private readonly IUserService _userService;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<ProfileController> _logger;
        
        // Tamaño máximo de imagen: 5MB
        private const long MAX_IMAGE_SIZE = 5 * 1024 * 1024;

  public ProfileController(
            IUserService userService,
            IWebHostEnvironment env,
        ILogger<ProfileController> logger)
     {
       _userService = userService;
            _env = env;
    _logger = logger;
        }

      /// <summary>
        /// Obtiene el ID del usuario desde el token JWT
        /// </summary>
        private int GetUserIdFromToken() =>
  int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

/// <summary>
        /// Obtiene el perfil completo del usuario autenticado
        /// GET /api/profile/me
   /// </summary>
     [HttpGet("me")]
   public async Task<IActionResult> GetMyProfile()
        {
      var userId = GetUserIdFromToken();
if (userId <= 0)
                return Unauthorized(new { success = false, message = "Usuario no autenticado." });

         _logger.LogInformation("?? Obteniendo perfil para usuario {UserId}", userId);

            var profile = await _userService.GetUserProfileByIdAsync(userId);
            if (profile == null)
                return NotFound(new { success = false, message = "Usuario no encontrado." });

    return Ok(new
{
   success = true,
    user = profile
            });
        }

     /// <summary>
        /// Actualiza el perfil del usuario autenticado (JSON)
        /// PUT /api/profile/update
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto model)
        {
            var userId = GetUserIdFromToken();
   if (userId <= 0)
          return Unauthorized(new { success = false, message = "Usuario no autenticado." });

            _logger.LogInformation("?? Actualizando perfil (JSON) para usuario {UserId}", userId);

    var result = await _userService.UpdateUserProfileAsync(userId, model);

      if (!result.success)
            {
  _logger.LogWarning("? Error actualizando perfil: {Message}", result.message);
   return BadRequest(new { success = false, message = result.message });
    }

            _logger.LogInformation("? Perfil actualizado correctamente para usuario {UserId}", userId);

          return Ok(new
            {
      success = true,
 message = result.message,
     user = result.user
       });
        }

        /// <summary>
        /// Sube/actualiza la foto de perfil del usuario autenticado
        /// POST /api/profile/upload-photo
 /// </summary>
        [HttpPost("upload-photo")]
        [RequestSizeLimit(10 * 1024 * 1024)] // Permitir hasta 10MB en la solicitud
        public async Task<IActionResult> UploadPhoto()
        {
            var userId = GetUserIdFromToken();
         if (userId <= 0)
      return Unauthorized(new { success = false, message = "Usuario no autenticado." });

      try
         {
          var form = await Request.ReadFormAsync();
       var file = form.Files.GetFile("foto")
                ?? form.Files.GetFile("photo")
    ?? form.Files.GetFile("image")
          ?? form.Files.GetFile("file")
            ?? form.Files.FirstOrDefault();

                if (file == null || file.Length == 0)
         return BadRequest(new { success = false, message = "No se proporcionó ningún archivo." });

      _logger.LogInformation("?? Subiendo foto para usuario {UserId}: {FileName} ({Size} bytes)",
        userId, file.FileName, file.Length);

                // Validar extensión
           var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
      var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

   if (!extensionesPermitidas.Contains(extension))
       {
            _logger.LogWarning("? Extensión no permitida: {Extension}", extension);
     return BadRequest(new
              {
          success = false,
             message = $"Formato de imagen no permitido ({extension}). Use: JPG, PNG, GIF o WEBP"
    });
         }

                // Validar tamaño (5MB máximo)
 if (file.Length > MAX_IMAGE_SIZE)
              {
    _logger.LogWarning("? Imagen muy grande: {Size} bytes (máximo: {Max} bytes)", file.Length, MAX_IMAGE_SIZE);
        return BadRequest(new
        {
        success = false,
             message = "La imagen no puede exceder 5MB"
               });
     }

         // Obtener foto anterior para eliminarla después
     var currentProfile = await _userService.GetUserProfileByIdAsync(userId);
            var oldPhotoPath = currentProfile?.FotoUrl;

    // Crear directorio si no existe
    var wwwrootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
      var uploadsFolder = Path.Combine(wwwrootPath, "Uploads", "FotosPerfil");

   if (!Directory.Exists(uploadsFolder))
      {
               Directory.CreateDirectory(uploadsFolder);
         _logger.LogInformation("?? Directorio creado: {Path}", uploadsFolder);
        }

          // Generar nombre único basado en el userId para evitar conflictos
        var fileName = $"user_{userId}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
         var filePath = Path.Combine(uploadsFolder, fileName);

              // Guardar archivo
      using (var stream = new FileStream(filePath, FileMode.Create))
     {
        await file.CopyToAsync(stream);
  }

  _logger.LogInformation("? Imagen guardada: {FilePath}", filePath);

          // Generar URL pública
                var baseUrl = $"{Request.Scheme}://{Request.Host}";
     var fotoUrl = $"{baseUrl}/Uploads/FotosPerfil/{fileName}";

     // Actualizar en base de datos
        var result = await _userService.UpdateUserPhotoAsync(userId, new UpdateProfileDto { FotoUrl = fotoUrl });

    if (!result.success)
     {
       // Si falla la actualización en BD, eliminar archivo nuevo
   if (System.IO.File.Exists(filePath))
            System.IO.File.Delete(filePath);

         return BadRequest(new { success = false, message = result.message });
    }

    // Eliminar foto anterior si existe y es diferente
           if (!string.IsNullOrEmpty(oldPhotoPath) && oldPhotoPath != fotoUrl)
                {
         try
         {
             var uri = new Uri(oldPhotoPath);
        var relativePath = uri.AbsolutePath.TrimStart('/');
         var oldFullPath = Path.Combine(wwwrootPath, relativePath.Replace("/", Path.DirectorySeparatorChar.ToString()));

       if (System.IO.File.Exists(oldFullPath))
      {
     System.IO.File.Delete(oldFullPath);
 _logger.LogInformation("??? Foto anterior eliminada: {Path}", oldFullPath);
           }
         }
           catch (Exception ex)
      {
      _logger.LogWarning(ex, "?? No se pudo eliminar la foto anterior");
         }
        }

       _logger.LogInformation("? Foto de perfil actualizada para usuario {UserId}: {FotoUrl}", userId, fotoUrl);

              return Ok(new
                {
             success = true,
       message = "Foto de perfil actualizada correctamente",
              fotoUrl = fotoUrl,
        user = result.user
        });
  }
            catch (Exception ex)
            {
       _logger.LogError(ex, "? Error al subir foto de perfil");
 return StatusCode(500, new
       {
          success = false,
                message = $"Error al subir la foto: {ex.Message}"
      });
            }
        }

    /// <summary>
        /// Actualiza el perfil completo con foto (multipart/form-data)
        /// POST /api/profile/update-with-photo
        /// </summary>
        [HttpPost("update-with-photo")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(10 * 1024 * 1024)] // Permitir hasta 10MB en la solicitud
      public async Task<IActionResult> UpdateProfileWithPhoto()
  {
            var userId = GetUserIdFromToken();
if (userId <= 0)
                return Unauthorized(new { success = false, message = "Usuario no autenticado." });

        try
         {
              _logger.LogInformation("?? Actualizando perfil con foto para usuario {UserId}", userId);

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

     // Obtener foto anterior
      var currentProfile = await _userService.GetUserProfileByIdAsync(userId);
                var oldPhotoPath = currentProfile?.FotoUrl;

                // Procesar imagen si se envió
      var foto = form.Files.GetFile("foto")
         ?? form.Files.GetFile("photo")
    ?? form.Files.GetFile("image")
  ?? form.Files.GetFile("file")
        ?? form.Files.FirstOrDefault();

       if (foto != null && foto.Length > 0)
    {
        _logger.LogInformation("?? Procesando imagen: {FileName} ({Size} bytes)",
            foto.FileName, foto.Length);

     // Validar extensión
           var extension = Path.GetExtension(foto.FileName).ToLowerInvariant();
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
      if (foto.Length > MAX_IMAGE_SIZE)
           {
            return BadRequest(new
            {
    success = false,
           message = "La imagen no puede exceder 5MB"
  });
    }

        // Guardar imagen
     var wwwrootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
         var uploadsFolder = Path.Combine(wwwrootPath, "Uploads", "FotosPerfil");

   if (!Directory.Exists(uploadsFolder))
                 Directory.CreateDirectory(uploadsFolder);

          var fileName = $"user_{userId}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
           var filePath = Path.Combine(uploadsFolder, fileName);

           using (var stream = new FileStream(filePath, FileMode.Create))
          {
    await foto.CopyToAsync(stream);
         }

var baseUrl = $"{Request.Scheme}://{Request.Host}";
               model.FotoUrl = $"{baseUrl}/Uploads/FotosPerfil/{fileName}";

          _logger.LogInformation("? Imagen guardada: {FotoUrl}", model.FotoUrl);

    // Eliminar foto anterior si existe
             if (!string.IsNullOrEmpty(oldPhotoPath))
          {
           try
                {
  var uri = new Uri(oldPhotoPath);
          var relativePath = uri.AbsolutePath.TrimStart('/');
              var oldFullPath = Path.Combine(wwwrootPath, relativePath.Replace("/", Path.DirectorySeparatorChar.ToString()));

    if (System.IO.File.Exists(oldFullPath))
    {
          System.IO.File.Delete(oldFullPath);
          _logger.LogInformation("??? Foto anterior eliminada: {Path}", oldFullPath);
           }
     }
           catch (Exception ex)
        {
  _logger.LogWarning(ex, "?? No se pudo eliminar la foto anterior");
      }
        }
   }

     // Actualizar perfil
          var result = await _userService.UpdateUserProfileAsync(userId, model);

        if (!result.success)
                {
   _logger.LogWarning("? Error actualizando perfil: {Message}", result.message);
             return BadRequest(new { success = false, message = result.message });
       }

   _logger.LogInformation("? Perfil actualizado correctamente para usuario {UserId}", userId);

            return Ok(new
       {
          success = true,
       message = "Perfil actualizado correctamente",
      user = result.user
});
    }
     catch (Exception ex)
     {
     _logger.LogError(ex, "? Error al actualizar perfil con foto");
      return StatusCode(500, new
          {
             success = false,
          message = $"Error al actualizar perfil: {ex.Message}"
      });
            }
        }

    /// <summary>
    /// Elimina la foto de perfil del usuario autenticado
    /// DELETE /api/profile/photo
    /// </summary>
    [HttpDelete("photo")]
    public async Task<IActionResult> DeletePhoto()
    {
      var userId = GetUserIdFromToken();
            if (userId <= 0)
                return Unauthorized(new { success = false, message = "Usuario no autenticado." });

            _logger.LogInformation("??? Eliminando foto de perfil para usuario {UserId}", userId);

            // Obtener perfil actual para eliminar archivo físico
            var currentProfile = await _userService.GetUserProfileByIdAsync(userId);
            if (currentProfile?.FotoUrl != null)
            {
          try
            {
  var uri = new Uri(currentProfile.FotoUrl);
                var relativePath = uri.AbsolutePath.TrimStart('/');
     var wwwrootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
         var fullPath = Path.Combine(wwwrootPath, relativePath.Replace("/", Path.DirectorySeparatorChar.ToString()));

          if (System.IO.File.Exists(fullPath))
           {
      System.IO.File.Delete(fullPath);
     _logger.LogInformation("? Archivo eliminado: {Path}", fullPath);
        }
     }
      catch (Exception ex)
         {
 _logger.LogWarning(ex, "?? No se pudo eliminar el archivo físico");
         }
            }

            // Actualizar en BD (establecer FotoUrl como null usando EliminarFoto)
 var result = await _userService.UpdateUserProfileAsync(userId, new UpdateProfileDto { EliminarFoto = true });

  return Ok(new
      {
                success = true,
  message = "Foto de perfil eliminada",
              user = result.user
            });
        }
    }
}
