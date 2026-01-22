using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Servicios.Dto
{
    public class PagarCuotaDto
    {
        [Required]
  public int CuotaId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a cero.")]
  public decimal MontoAPagar { get; set; }

        [Required]
        public int CarteraVirtualOrigenId { get; set; }

        public DateTime? FechaPagoSimulada { get; set; }

        /// <summary>
        /// Abono adicional a capital (opcional, por defecto 0)
        /// </summary>
        public decimal AbonoCapital { get; set; } = 0m;
    }

    /// <summary>
    /// DTO para pago de cuota ejecutado por Analista
    /// </summary>
    public class PagarCuotaAnalistaDto
    {
     /// <summary>
        /// Monto a pagar (debe cubrir cuota + mora si aplica)
      /// </summary>
        [Required(ErrorMessage = "El monto es requerido")]
      [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a cero")]
 public decimal MontoAPagar { get; set; }

        /// <summary>
 /// Método de pago utilizado
        /// </summary>
        public string MetodoPago { get; set; } = "Efectivo";

        /// <summary>
   /// Referencia del pago (número de recibo, etc.)
   /// </summary>
        public string? Referencia { get; set; }

        /// <summary>
   /// Comentarios adicionales del analista
 /// </summary>
        public string? Comentarios { get; set; }

        /// <summary>
        /// Abono adicional a capital (opcional, por defecto 0)
        /// </summary>
        public decimal AbonoCapital { get; set; } = 0m;
    }

    /// <summary>
    /// DTO de respuesta cuando se registra un pago
    /// </summary>
    public class PagoRegistradoDto
    {
        public int PagoId { get; set; }
        public int PrestamoId { get; set; }
        public int CuotaId { get; set; }
        public int NumeroCuota { get; set; }
        public decimal MontoPagado { get; set; }
        public decimal MontoCuota { get; set; }
  public decimal MontoMora { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal AbonoCapital { get; set; } = 0m;
     public DateTime FechaPago { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public string? Referencia { get; set; }

  // Información del analista que procesó
        public int AnalistaId { get; set; }
        public string AnalistaNombre { get; set; } = string.Empty;

        // Información del cliente
      public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;

        // Estado del préstamo después del pago
        public string EstadoPrestamo { get; set; } = string.Empty;
        public int CuotasRestantes { get; set; }
        public decimal SaldoPendiente { get; set; }
        public bool PrestamoFinalizado { get; set; }

        // ═══════════════════════════════════════════════════════════════
     // NUEVOS CAMPOS PARA MORA POR TIPO DE PRÉSTAMO
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Tipo de préstamo: Diario, Semanal, Quincenal, Mensual
        /// </summary>
        public string TipoPrestamo { get; set; } = string.Empty;

        /// <summary>
        /// Descripción de la mora aplicada: "2 semanas de mora", etc.
        /// </summary>
   public string DescripcionMora { get; set; } = "Sin mora";

        // Campos formateados
        [JsonPropertyName("montoPagadoFormateado")]
        public string MontoPagadoFormateado => $"RD${MontoPagado:N2}";

        [JsonPropertyName("montoMoraFormateado")]
        public string MontoMoraFormateado => $"RD${MontoMora:N2}";

     [JsonPropertyName("abonoCapitalFormateado")]
     public string AbonoCapitalFormateado => $"RD${AbonoCapital:N2}";

   [JsonPropertyName("saldoPendienteFormateado")]
        public string SaldoPendienteFormateado => $"RD${SaldoPendiente:N2}";

 [JsonPropertyName("fechaPagoFormateada")]
 public string FechaPagoFormateada => FechaPago.ToString("dd/MM/yyyy HH:mm");
    }

    /// <summary>
    /// DTO para historial completo de cuotas (Analista/SuperAdmin)
  /// </summary>
    public class HistorialCuotasDto
    {
        public int PrestamoId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
   public string ProductoNombre { get; set; } = string.Empty;
        public string TipoPago { get; set; } = string.Empty;
        public string EstadoPrestamo { get; set; } = string.Empty;

        // Resumen
        public int TotalCuotas { get; set; }
        public int CuotasPagadas { get; set; }
  public int CuotasPendientes { get; set; }
        public int CuotasEnMora { get; set; }

        public decimal MontoTotal { get; set; }
  public decimal TotalPagado { get; set; }
  public decimal TotalMora { get; set; }
   public decimal TotalAbonoCapital { get; set; } = 0m;
        public decimal SaldoPendiente { get; set; }
        public decimal PorcentajeAvance { get; set; }

        // Lista de cuotas
        public List<CuotaDetalleDto> Cuotas { get; set; } = [];

  // Campos formateados
   [JsonPropertyName("montoTotalFormateado")]
        public string MontoTotalFormateado => $"RD${MontoTotal:N2}";

        [JsonPropertyName("totalPagadoFormateado")]
        public string TotalPagadoFormateado => $"RD${TotalPagado:N2}";

    [JsonPropertyName("totalMoraFormateado")]
        public string TotalMoraFormateado => $"RD${TotalMora:N2}";

        [JsonPropertyName("totalAbonoCapitalFormateado")]
        public string TotalAbonoCapitalFormateado => $"RD${TotalAbonoCapital:N2}";

        [JsonPropertyName("saldoPendienteFormateado")]
        public string SaldoPendienteFormateado => $"RD${SaldoPendiente:N2}";

        [JsonPropertyName("porcentajeAvanceFormateado")]
        public string PorcentajeAvanceFormateado => $"{PorcentajeAvance:N1}%";

        /// <summary>
      /// Descripción del tipo de mora aplicable
        /// </summary>
   [JsonPropertyName("tipoMoraDescripcion")]
   public string TipoMoraDescripcion => TipoPago switch
        {
            "Diario" => "Mora diaria (por cada día de atraso)",
  "Semanal" => "Mora semanal (por cada semana de atraso)",
 "Quincenal" => "Mora semanal (por cada semana de atraso)",
            "Mensual" => "Mora mensual (por cada mes de atraso)",
     _ => "Mora estándar"
        };
    }

    /// <summary>
    /// DTO detalle de una cuota individual
    /// </summary>
    public class CuotaDetalleDto
    {
        public int Id { get; set; }
        public int NumeroCuota { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaVencimiento { get; set; }
        public DateTime? FechaPago { get; set; }

     public decimal MontoPrincipal { get; set; }
        public decimal MontoInteres { get; set; }
    public decimal MontoTotal { get; set; }
        public decimal MontoMora { get; set; }
    public decimal AbonoCapital { get; set; } = 0m;
 public decimal MontoPagado { get; set; }
    public decimal SaldoPendiente { get; set; }

public bool EstaVencida { get; set; }
        public int DiasVencida { get; set; }
  public bool PuedeSerPagada { get; set; }

        // Información del pago (si está pagada)
     public string? AnalistaQuePago { get; set; }
        public string? MetodoPago { get; set; }
        public string? Referencia { get; set; }

        // ═══════════════════════════════════════════════════════════════
      // NUEVOS CAMPOS PARA MORA POR TIPO DE PRÉSTAMO
   // ═══════════════════════════════════════════════════════════════

        /// <summary>
      /// Cantidad de períodos en mora (días, semanas o meses según tipo)
      /// </summary>
        public int PeriodosEnMora { get; set; }

     /// <summary>
        /// Tipo de período: días, semanas, meses
        /// </summary>
   public string TipoPeriodoMora { get; set; } = "ninguno";

      /// <summary>
 /// Descripción legible: "2 semanas de mora"
        /// </summary>
        public string DescripcionMora { get; set; } = "Sin mora";

   // Campos formateados
        [JsonPropertyName("montoTotalFormateado")]
   public string MontoTotalFormateado => $"RD${MontoTotal:N2}";

        [JsonPropertyName("montoPagadoFormateado")]
        public string MontoPagadoFormateado => $"RD${MontoPagado:N2}";

        [JsonPropertyName("montoMoraFormateado")]
        public string MontoMoraFormateado => $"RD${MontoMora:N2}";

        [JsonPropertyName("abonoCapitalFormateado")]
        public string AbonoCapitalFormateado => $"RD${AbonoCapital:N2}";

      [JsonPropertyName("fechaVencimientoFormateada")]
        public string FechaVencimientoFormateada => FechaVencimiento.ToString("dd/MM/yyyy");

        [JsonPropertyName("fechaPagoFormateada")]
        public string? FechaPagoFormateada => FechaPago?.ToString("dd/MM/yyyy HH:mm");

        [JsonPropertyName("estadoTexto")]
        public string EstadoTexto => Estado switch
        {
  "Pagada" => "✅ Pagada",
   "Pagada con Mora" => "⚠️ Pagada con Mora",
            "Pendiente" => "🕐 Pendiente",
            "Atrasada" => "❌ Atrasada",
         _ => Estado
        };
    }

    /// <summary>
    /// DTO resumen de cuotas para Cliente (solo visualización)
    /// </summary>
    public class ResumenCuotasClienteDto
    {
        public int PrestamoId { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
      public string TipoPago { get; set; } = string.Empty;
        public string EstadoPrestamo { get; set; } = string.Empty;

 // Resumen
        public int TotalCuotas { get; set; }
      public int CuotasPagadas { get; set; }
        public int CuotasPendientes { get; set; }

        public decimal TotalAPagar { get; set; }
        public decimal TotalPagado { get; set; }
        public decimal TotalAbonoCapital { get; set; } = 0m;
 public decimal TotalRestante { get; set; }
        public decimal PorcentajeAvance { get; set; }

     // Próxima cuota (si hay)
        public ProximaCuotaDto? ProximaCuota { get; set; }

        // Lista simplificada de cuotas (sin botón de pago)
        public List<CuotaClienteDto> Cuotas { get; set; } = [];

        // Campos formateados
        [JsonPropertyName("totalAPagarFormateado")]
  public string TotalAPagarFormateado => $"RD${TotalAPagar:N2}";

        [JsonPropertyName("totalPagadoFormateado")]
      public string TotalPagadoFormateado => $"RD${TotalPagado:N2}";

        [JsonPropertyName("totalAbonoCapitalFormateado")]
        public string TotalAbonoCapitalFormateado => $"RD${TotalAbonoCapital:N2}";

        [JsonPropertyName("totalRestanteFormateado")]
        public string TotalRestanteFormateado => $"RD${TotalRestante:N2}";

        [JsonPropertyName("progresoCuotas")]
        public string ProgresoCuotas => $"{CuotasPagadas} de {TotalCuotas}";

        /// <summary>
    /// Descripción del tipo de mora aplicable
        /// </summary>
      [JsonPropertyName("tipoMoraDescripcion")]
        public string TipoMoraDescripcion => TipoPago switch
        {
            "Diario" => "Se aplica mora diaria por cada día de atraso",
            "Semanal" => "Se aplica mora semanal por cada semana de atraso",
   "Quincenal" => "Se aplica mora semanal por cada semana de atraso",
   "Mensual" => "Se aplica mora mensual por cada mes de atraso",
      _ => "Se aplica mora por atraso"
      };
    }

    /// <summary>
    /// DTO cuota simplificada para Cliente
    /// </summary>
    public class CuotaClienteDto
    {
 public int NumeroCuota { get; set; }
        public string Estado { get; set; } = string.Empty;
   public DateTime FechaVencimiento { get; set; }
        public decimal MontoTotal { get; set; }
     public decimal MontoMora { get; set; }
        public decimal AbonoCapital { get; set; } = 0m;
      public bool EstaPagada { get; set; }
        public DateTime? FechaPago { get; set; }

        [JsonPropertyName("montoTotalFormateado")]
        public string MontoTotalFormateado => $"RD${MontoTotal:N2}";

        [JsonPropertyName("abonoCapitalFormateado")]
        public string AbonoCapitalFormateado => $"RD${AbonoCapital:N2}";

  [JsonPropertyName("fechaVencimientoFormateada")]
        public string FechaVencimientoFormateada => FechaVencimiento.ToString("dd/MM/yyyy");
    }

    /// <summary>
    /// DTO próxima cuota a pagar
    /// </summary>
    public class ProximaCuotaDto
    {
        public int CuotaId { get; set; }
        public int NumeroCuota { get; set; }
        public DateTime FechaVencimiento { get; set; }
  public decimal MontoTotal { get; set; }
        public decimal MontoMora { get; set; }
   public decimal AbonoCapital { get; set; } = 0m;
     public decimal TotalAPagar { get; set; }
        public bool EstaVencida { get; set; }
        public int DiasParaVencer { get; set; }

        // ═══════════════════════════════════════════════════════════════
        // NUEVOS CAMPOS PARA MORA POR TIPO DE PRÉSTAMO
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
 /// Cantidad de períodos en mora
        /// </summary>
    public int PeriodosEnMora { get; set; }

        /// <summary>
      /// Tipo de período: días, semanas, meses
        /// </summary>
        public string TipoPeriodoMora { get; set; } = "ninguno";

        /// <summary>
        /// Descripción legible de la mora
        /// </summary>
   public string DescripcionMora { get; set; } = "Sin mora";

    [JsonPropertyName("totalAPagarFormateado")]
        public string TotalAPagarFormateado => $"RD${TotalAPagar:N2}";

   [JsonPropertyName("montoMoraFormateado")]
        public string MontoMoraFormateado => $"RD${MontoMora:N2}";

        [JsonPropertyName("abonoCapitalFormateado")]
    public string AbonoCapitalFormateado => $"RD${AbonoCapital:N2}";

        [JsonPropertyName("fechaVencimientoFormateada")]
        public string FechaVencimientoFormateada => FechaVencimiento.ToString("dd/MM/yyyy");

    [JsonPropertyName("estadoTexto")]
      public string EstadoTexto => EstaVencida
            ? $"⚠️ Vencida - {DescripcionMora}"
: DiasParaVencer == 0 ? "Vence hoy" : $"Vence en {DiasParaVencer} días";
    }

    /// <summary>
    /// DTO historial de pagos para SuperAdmin
    /// </summary>
    public class HistorialPagosSuperAdminDto
    {
   public decimal TotalRecibido { get; set; }
        public decimal TotalMoraRecibida { get; set; }
 public decimal TotalAbonoCapital { get; set; } = 0m;
        public int TotalPagos { get; set; }
public int PagosHoy { get; set; }
        public int PagosEstaSemana { get; set; }
        public int PagosEsteMes { get; set; }

        public List<PagoRecibidoDto> Pagos { get; set; } = [];

   [JsonPropertyName("totalRecibidoFormateado")]
   public string TotalRecibidoFormateado => $"RD${TotalRecibido:N2}";

  [JsonPropertyName("totalMoraRecibidaFormateado")]
public string TotalMoraRecibidaFormateado => $"RD${TotalMoraRecibida:N2}";

        [JsonPropertyName("totalAbonoCapitalFormateado")]
        public string TotalAbonoCapitalFormateado => $"RD${TotalAbonoCapital:N2}";
    }

    /// <summary>
    /// DTO pago recibido individual (SuperAdmin)
    /// </summary>
    public class PagoRecibidoDto
 {
        public int PagoId { get; set; }
   public DateTime FechaPago { get; set; }

    // Cliente
     public int ClienteId { get; set; }
   public string ClienteNombre { get; set; } = string.Empty;

        // Préstamo
        public int PrestamoId { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
   public string TipoPago { get; set; } = string.Empty;

        // Cuota
        public int NumeroCuota { get; set; }
        public int TotalCuotas { get; set; }

    // Montos
        public decimal MontoCuota { get; set; }
   public decimal MontoMora { get; set; }
        public decimal AbonoCapital { get; set; } = 0m;
        public decimal MontoTotal { get; set; }

     // Analista
        public int AnalistaId { get; set; }
  public string AnalistaNombre { get; set; } = string.Empty;

        // Método
        public string MetodoPago { get; set; } = string.Empty;
        public string? Referencia { get; set; }

     [JsonPropertyName("montoTotalFormateado")]
        public string MontoTotalFormateado => $"RD${MontoTotal:N2}";

        [JsonPropertyName("montoMoraFormateado")]
        public string MontoMoraFormateado => $"RD${MontoMora:N2}";

        [JsonPropertyName("abonoCapitalFormateado")]
public string AbonoCapitalFormateado => $"RD${AbonoCapital:N2}";

        [JsonPropertyName("fechaPagoFormateada")]
   public string FechaPagoFormateada => FechaPago.ToString("dd/MM/yyyy HH:mm");

     [JsonPropertyName("progresoCuotas")]
 public string ProgresoCuotas => $"{NumeroCuota}/{TotalCuotas}";
    }
}
