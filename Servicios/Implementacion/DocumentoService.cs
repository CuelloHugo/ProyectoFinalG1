// Application/Services/Implementations/DocumentoService.cs
using Application.Services.Interfaces;
using Datos;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Servicios.Dto;

namespace Servicios.Implementacion
{
  public class DocumentoService : IDocumentoService
{
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;

     public DocumentoService(
     ApplicationDbContext context,
    IWebHostEnvironment env,
         IHttpContextAccessor httpContextAccessor)
     {
    _context = context;
            _env = env;
            _httpContextAccessor = httpContextAccessor;
        }

    /// <summary>
    /// Sube un documento y lo guarda en wwwroot/uploads/documentos
        /// </summary>
        public async Task<(bool success, string message, Documento? doc)> UploadDocumentAsync(UploadDocumentoDto model)
        {
            if (model.Archivo == null || model.Archivo.Length == 0)
                return (false, "El archivo no puede estar vacío.", null);

         // Validar tamaño (máximo 5MB)
            if (model.Archivo.Length > 5 * 1024 * 1024)
                return (false, "El archivo no puede superar 5MB.", null);

          // Validar tipo de archivo
            var extensionesPermitidas = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
       var extension = Path.GetExtension(model.Archivo.FileName).ToLowerInvariant();
      if (!extensionesPermitidas.Contains(extension))
    return (false, "Solo se permiten archivos PDF, JPG o PNG.", null);

  // Verificar que el préstamo existe
            var prestamoExiste = await _context.Prestamos.AnyAsync(p => p.Id == model.PrestamoId);
       if (!prestamoExiste)
    return (false, $"El préstamo con ID {model.PrestamoId} no existe.", null);

 try
        {
                // Crear directorio si no existe
      var folderPath = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "documentos");
      if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

      // Generar nombre único para el archivo
   var uniqueFileName = $"{model.PrestamoId}_{model.Tipo}_{Guid.NewGuid()}{extension}";
     var filePath = Path.Combine(folderPath, uniqueFileName);

    // Guardar archivo
     using (var stream = new FileStream(filePath, FileMode.Create))
{
          await model.Archivo.CopyToAsync(stream);
  }

// Generar URL pública
      var httpContext = _httpContextAccessor.HttpContext;
        var baseUrl = httpContext != null
      ? $"{httpContext.Request.Scheme}://{httpContext.Request.Host}"
  : "https://localhost:7280";

  var urlPublica = $"{baseUrl}/uploads/documentos/{uniqueFileName}";

           // Crear registro en base de datos
  var newDoc = new Documento
     {
        PrestamoId = model.PrestamoId,
      Tipo = model.Tipo,
           Url = urlPublica,
      NombreArchivo = model.Archivo.FileName,
          TamanoBytes = model.Archivo.Length,
      TipoMime = model.Archivo.ContentType
                };

            _context.Documentos.Add(newDoc);
       await _context.SaveChangesAsync();

     Console.WriteLine($"📎 Documento guardado: {newDoc.NombreArchivo} -> {urlPublica}");

             return (true, "Documento subido correctamente.", newDoc);
     }
         catch (Exception ex)
            {
             Console.WriteLine($"❌ Error al subir documento: {ex.Message}");
    return (false, $"Error al guardar el archivo: {ex.Message}", null);
   }
        }

  /// <summary>
    /// Obtiene la URL de un documento por su ID
        /// </summary>
        public async Task<string?> GetDocumentUrlAsync(int documentoId)
        {
            var doc = await _context.Documentos
    .AsNoTracking()
   .FirstOrDefaultAsync(d => d.Id == documentoId);

        return doc?.Url;
        }

        /// <summary>
     /// Obtiene todos los documentos de un usuario
        /// </summary>
        public async Task<IEnumerable<DocumentoDto>> GetDocumentsByUserIdAsync(int userId)
        {
         var docs = await _context.Documentos
           .Include(d => d.Prestamo)
   .Where(d => d.Prestamo != null && d.Prestamo.UsuarioId == userId)
 .AsNoTracking()
       .ToListAsync();

            return docs.Select(MapToDto);
}

        /// <summary>
        /// Obtiene todos los documentos de un préstamo específico
        /// </summary>
        public async Task<IEnumerable<DocumentoDto>> GetDocumentsByPrestamoIdAsync(int prestamoId)
      {
      var docs = await _context.Documentos
    .Where(d => d.PrestamoId == prestamoId)
     .AsNoTracking()
           .ToListAsync();

            return docs.Select(MapToDto);
        }

        private static DocumentoDto MapToDto(Documento d) => new()
      {
 Id = d.Id,
      PrestamoId = d.PrestamoId,
            Tipo = d.Tipo,
            NombreArchivo = d.NombreArchivo,
 Url = d.Url,
 TamanoBytes = d.TamanoBytes,
TipoMime = d.TipoMime
        };
    }
}
