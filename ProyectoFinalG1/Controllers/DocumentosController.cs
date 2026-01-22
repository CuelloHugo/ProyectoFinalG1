using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Servicios.Dto;
using System.Security.Claims;

[Authorize]
[Route("api/documentos")]
[ApiController]
public class DocumentosController : ControllerBase
{
    private readonly IDocumentoService _documentoService;

    public DocumentosController(IDocumentoService documentoService)
    {
        _documentoService = documentoService;
    }

    /// <summary>
    /// Sube un documento asociado a un préstamo. Permitido a todos los roles que participan en el proceso.
    /// </summary>
    [HttpPost("prestamo/{prestamoId}")]
    [Authorize(Roles = "Cliente, SuperAdmin, Analista")]
    // Usamos FromForm porque el DTO debe recibir un IFormFile.
    public async Task<IActionResult> UploadDocument([FromForm] UploadDocumentoDto model)
    {
        var (success, message, doc) = await _documentoService.UploadDocumentAsync(model);

        if (!success) return BadRequest(new { message });
        return Created("", new { message = "Documento subido con éxito", doc });
    }
    /// <summary>
    /// Obtiene los documentos subidos por el usuario autenticado (solo CLIENTE).
    /// </summary>
    [HttpGet("mios")]
    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> GetMyDocuments()
    {
        var userIdClaim =
            User.FindFirst("id")?.Value ??
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
            User.FindFirst("nameid")?.Value ??
            User.FindFirst("sub")?.Value;

        if (userIdClaim == null)
            return Unauthorized(new { message = "No se pudo identificar el usuario autenticado." });

        int userId = int.Parse(userIdClaim);

        var docs = await _documentoService.GetDocumentsByUserIdAsync(userId);
        return Ok(docs);
    }


    /// <summary>
    /// Obtiene la lista de documentos subidos para un préstamo.
    /// </summary>
    [HttpGet("prestamo/{prestamoId}")]
    [Authorize(Roles = "Cliente, SuperAdmin, Analista")]
    public async Task<IActionResult> GetDocumentsByPrestamo(int prestamoId)
    {
        var docs = await _documentoService.GetDocumentsByPrestamoIdAsync(prestamoId);
        return Ok(docs);
    }

    /// <summary>
    /// Obtiene la URL de descarga para un documento. Restringido a personal interno.
    /// </summary>
    [HttpGet("{documentoId}/descargar")]
    [Authorize(Roles = "SuperAdmin, Analista")]
    public async Task<IActionResult> DownloadDocument(int documentoId)
    {
        var url = await _documentoService.GetDocumentUrlAsync(documentoId);

        if (url == null) return NotFound("Documento no encontrado.");

        return Ok(new { url });
    }
}
