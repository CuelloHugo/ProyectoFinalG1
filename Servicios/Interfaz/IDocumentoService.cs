using Datos;
using Servicios.Dto;

namespace Application.Services.Interfaces
{
    public interface IDocumentoService
    {
        Task<(bool success, string message, Documento? doc)> UploadDocumentAsync(UploadDocumentoDto model);
        Task<string?> GetDocumentUrlAsync(int documentoId);
        Task<IEnumerable<DocumentoDto>> GetDocumentsByPrestamoIdAsync(int prestamoId);
        Task<IEnumerable<DocumentoDto>> GetDocumentsByUserIdAsync(int userId);
    }
}