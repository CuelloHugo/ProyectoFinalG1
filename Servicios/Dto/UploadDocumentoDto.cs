using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Servicios.Dto
{
    /// <summary>
    /// DTO para subir documento a un préstamo existente
    /// </summary>
    public class UploadDocumentoDto
    {
        /// <summary>
        /// ID del préstamo al que pertenece el documento
        /// </summary>
        public int PrestamoId { get; set; }

        /// <summary>
        /// Tipo de documento: CedulaFrontal, CedulaReverso, ComprobanteIngresos, Otro
        /// </summary>
        [Required(ErrorMessage = "El tipo de documento es requerido")]
        [MaxLength(50)]
        public string Tipo { get; set; } = string.Empty;

        /// <summary>
        /// El archivo binario subido desde el frontend
        /// </summary>
        [Required(ErrorMessage = "El archivo es requerido")]
        public IFormFile Archivo { get; set; } = null!;
    }

    /// <summary>
    /// DTO para subir documentos junto con la solicitud de préstamo
    /// </summary>
    public class DocumentoSolicitudDto
    {
        /// <summary>
        /// Tipo de documento: CedulaFrontal, CedulaReverso, ComprobanteIngresos
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Tipo { get; set; } = string.Empty;

        /// <summary>
        /// El archivo binario
        /// </summary>
        [Required]
        public IFormFile Archivo { get; set; } = null!;
    }
}
