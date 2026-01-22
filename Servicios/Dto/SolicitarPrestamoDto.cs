using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Servicios.Dto
{
    // ═══════════════════════════════════════════════════════════════
    // CLASE BASE PARA VALIDACIÓN DE DOCUMENTOS
    // Elimina duplicación de código de validación
    // ═══════════════════════════════════════════════════════════════
    
    /// <summary>
    /// Clase base con documentos y métodos de validación comunes
    /// </summary>
    public abstract class DocumentosSolicitudBase
    {
        /// <summary>
        /// Cédula frontal (JPEG, PNG - Max 5MB)
        /// </summary>
        public IFormFile? CedulaFrontal { get; set; }

        /// <summary>
        /// Cédula reverso (JPEG, PNG - Max 5MB)
 /// </summary>
        public IFormFile? CedulaReverso { get; set; }

        /// <summary>
        /// Comprobante de ingresos (PDF - Max 5MB)
        /// </summary>
        public IFormFile? ComprobanteIngresos { get; set; }

        /// <summary>
    /// Valida que los documentos obligatorios estén presentes.
   /// </summary>
        public (bool esValido, string mensaje) ValidarDocumentosObligatorios()
        {
   var documentosFaltantes = new List<string>();

            if (CedulaFrontal == null || CedulaFrontal.Length == 0)
      documentosFaltantes.Add("Cédula Frontal");

    if (CedulaReverso == null || CedulaReverso.Length == 0)
         documentosFaltantes.Add("Cédula Reverso");

     if (ComprobanteIngresos == null || ComprobanteIngresos.Length == 0)
        documentosFaltantes.Add("Comprobante de Ingresos");

            if (documentosFaltantes.Any())
                return (false, $"Documentos obligatorios faltantes: {string.Join(", ", documentosFaltantes)}");

         return (true, "Todos los documentos están presentes");
 }

      /// <summary>
        /// Verifica si al menos hay algún documento adjunto
        /// </summary>
     public bool TieneAlgunDocumento()
        {
            return (CedulaFrontal != null && CedulaFrontal.Length > 0) ||
   (CedulaReverso != null && CedulaReverso.Length > 0) ||
         (ComprobanteIngresos != null && ComprobanteIngresos.Length > 0);
}

        /// <summary>
        /// Obtiene lista de documentos presentes
        /// </summary>
        public List<string> ObtenerDocumentosPresentes()
        {
            var presentes = new List<string>();

     if (CedulaFrontal != null && CedulaFrontal.Length > 0)
        presentes.Add("Cédula Frontal");

        if (CedulaReverso != null && CedulaReverso.Length > 0)
           presentes.Add("Cédula Reverso");

  if (ComprobanteIngresos != null && ComprobanteIngresos.Length > 0)
             presentes.Add("Comprobante de Ingresos");

    return presentes;
        }
    }

    // ═══════════════════════════════════════════════════════════════
    // DTOs DE SOLICITUD DE PRÉSTAMO
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// DTO para solicitar préstamo con productos FIJOS (los 4 base).
    /// Solo requiere documentos, los demás datos vienen del producto.
  /// </summary>
    public class SolicitarPrestamoFijoDto : DocumentosSolicitudBase
    {
        [Required(ErrorMessage = "El producto de préstamo es requerido")]
        public int ProductoPrestamoId { get; set; }

        [MaxLength(500)]
        public string Motivo { get; set; } = "Solicitud de préstamo";
    }

    /// <summary>
    /// DTO para solicitar préstamo con productos PERSONALIZADOS (creados por SuperAdmin).
    /// Requiere todos los datos del formulario completo + documentos.
    /// </summary>
    public class SolicitarPrestamoPersonalizadoDto : DocumentosSolicitudBase
  {
        [Required(ErrorMessage = "El producto de préstamo es requerido")]
        public int ProductoPrestamoId { get; set; }

        [Required(ErrorMessage = "El monto solicitado es requerido")]
  [Range(500, 1000000, ErrorMessage = "El monto debe estar entre RD$ 500 y RD$ 1,000,000")]
        public decimal MontoSolicitado { get; set; }

        [Required(ErrorMessage = "El plazo es requerido")]
        [Range(1, 60, ErrorMessage = "El plazo debe estar entre 1 y 60")]
        public int PlazoMeses { get; set; }

        [Required(ErrorMessage = "El ingreso mensual es requerido")]
        [Range(1, 10000000, ErrorMessage = "El ingreso mensual debe ser mayor a 0")]
        public decimal IngresoMensual { get; set; }

        public bool TieneOtrasDeudas { get; set; } = false;

        [MaxLength(50)]
        public string TipoVivienda { get; set; } = "Propia";

   public bool EsEmprendedor { get; set; } = false;

    [MaxLength(500)]
        public string? DescripcionNegocio { get; set; }

        [Required(ErrorMessage = "El motivo es requerido")]
        [MaxLength(500)]
  public string Motivo { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? OrigenDinero { get; set; }
    }

    /// <summary>
    /// DTO genérico para solicitar préstamo (mantener compatibilidad)
    /// </summary>
 public class SolicitarPrestamoDto : DocumentosSolicitudBase
  {
        [Required(ErrorMessage = "El producto de préstamo es requerido")]
      public int ProductoPrestamoId { get; set; }

        public decimal? MontoSolicitado { get; set; }
    public int? PlazoMeses { get; set; }
        public decimal? TasaInteres { get; set; }
     public decimal IngresoMensual { get; set; } = 0;
        public bool TieneOtrasDeudas { get; set; } = false;

    [MaxLength(50)]
        public string TipoVivienda { get; set; } = "Propia";

        public bool EsEmprendedor { get; set; } = false;
     public string? DescripcionNegocio { get; set; }

    [MaxLength(500)]
        public string Motivo { get; set; } = "Solicitud de préstamo";

    public string? OrigenDinero { get; set; }

    public List<UploadDocumentoDto>? DocumentosMetadata { get; set; }
    }

    /// <summary>
    /// DTO simplificado para pruebas JSON sin documentos
    /// </summary>
    public class SolicitarPrestamoSimpleDto
    {
    [Required(ErrorMessage = "El producto de préstamo es requerido")]
        public int ProductoPrestamoId { get; set; }

        public decimal? MontoSolicitado { get; set; }
      public int? PlazoMeses { get; set; }
    public decimal? TasaInteres { get; set; }
        public decimal IngresoMensual { get; set; } = 0;
        public bool TieneOtrasDeudas { get; set; } = false;
        public string? TipoVivienda { get; set; }
        public bool EsEmprendedor { get; set; } = false;
        public string? DescripcionNegocio { get; set; }
        public string? Motivo { get; set; }
    }

    // ═══════════════════════════════════════════════════════════════
    // DTO DE RESPUESTA - PRODUCTO SELECCIONADO
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// DTO para respuesta con información del producto seleccionado
    /// </summary>
    public class ProductoSeleccionadoDto
    {
        public int ProductoId { get; set; }
  public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

        public bool EsProductoFijo { get; set; }
        public decimal Monto { get; set; }
        public string MontoFormateado => $"RD$ {Monto:N2}";
      public decimal? MontoMinimo { get; set; }
        public decimal? MontoMaximo { get; set; }
        public string RangoMonto => MontoMinimo.HasValue && MontoMaximo.HasValue
  ? $"RD$ {MontoMinimo:N2} - RD$ {MontoMaximo:N2}"
            : MontoFormateado;

        public decimal TasaInteres { get; set; }
        public string TasaInteresFormateada => $"{TasaInteres:N2}%";
        public string MensajeTasa => $"Tasa de interés actual: {TasaInteresFormateada}";

        public int Cuotas { get; set; }
        public string TipoPago { get; set; } = string.Empty;
   public int PeriodicidadDias { get; set; }
        public decimal ValorCuota { get; set; }
        public string ValorCuotaFormateado => $"RD$ {ValorCuota:N2}";

        public decimal GananciaTotal { get; set; }
        public string GananciaTotalFormateada => $"RD$ {GananciaTotal:N2}";
        public decimal TotalAPagar => Monto + GananciaTotal;
        public string TotalAPagarFormateado => $"RD$ {TotalAPagar:N2}";

        public decimal TasaMora { get; set; }
        public string TasaMoraFormateada => $"{TasaMora * 100:N0}%";
        public decimal MoraPorCuota => ValorCuota * TasaMora;
        public string MoraPorCuotaFormateada => $"RD$ {MoraPorCuota:N2}";

     public List<string> CamposRequeridos { get; set; } = [];
     public List<string> DocumentosRequeridos { get; set; } =
        [
            "Cédula Frontal (JPEG/PNG, máx 5MB)",
   "Cédula Reverso (JPEG/PNG, máx 5MB)",
    "Comprobante de Ingresos (PDF, máx 5MB)"
        ];

        public string InstruccionesSolicitud => EsProductoFijo
  ? "Para solicitar este préstamo solo necesita subir los documentos requeridos."
       : "Complete todos los campos del formulario y suba los documentos requeridos.";
    }
}
