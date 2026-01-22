// DTO que consolida la información completa de un préstamo
// Incluye todos los campos financieros para auditoría
using System.Text.Json.Serialization;

namespace Servicios.Dto
{
    public class PrestamoDetalleDto
  {
        // ═══════════════════════════════════════════════════════════
        // 📋 DATOS PRINCIPALES DEL CONTRATO
  // ═══════════════════════════════════════════════════════════
        public int Id { get; set; }
        public string Estado { get; set; } = string.Empty;
        public decimal MontoSolicitado { get; set; }
     public decimal MontoAprobado { get; set; }

        // ═══════════════════════════════════════════════════════════
        // 💰 PARÁMETROS FINANCIEROS
    // ═══════════════════════════════════════════════════════════

        /// <summary>
        /// Tasa de interés aplicada al préstamo (%)
        /// </summary>
        public decimal TasaInteresAplicada { get; set; }

        /// <summary>
        /// Plazo del préstamo en cuotas (número de cuotas)
        /// </summary>
        public int PlazoMeses { get; set; }

     /// <summary>
   /// Número total de cuotas
        /// </summary>
        public int TotalCuotas { get; set; }

        /// <summary>
        /// Periodicidad de pago en días (1=Diario, 7=Semanal, 15=Quincenal, 30=Mensual)
  /// </summary>
        public int PeriodicidadDias { get; set; }

    /// <summary>
        /// Tipo de pago: Diario, Semanal, Quincenal, Mensual
/// </summary>
     public string TipoPago { get; set; } = "Mensual";

        /// <summary>
        /// Ganancia total fija del préstamo
        /// </summary>
        public decimal GananciaTotal { get; set; }

        /// <summary>
    /// Valor de cada cuota base (sin mora)
        /// </summary>
        public decimal ValorCuotaBase { get; set; }

        /// <summary>
        /// Tasa de mora aplicada (ej: 0.05 = 5%)
        /// </summary>
        public decimal TasaMoraAplicada { get; set; }

        // ═══════════════════════════════════════════════════════════
        // 📊 INFORMACIÓN DE PLAZO SEGÚN TIPO DE PAGO
        // ═══════════════════════════════════════════════════════════

        /// <summary>
        /// Número de cuotas (igual que PlazoMeses pero más explícito)
  /// </summary>
        [JsonPropertyName("numeroCuotas")]
        public int NumeroCuotas => PlazoMeses > 0 ? PlazoMeses : TotalCuotas;

     /// <summary>
   /// Unidad de plazo según el tipo de pago: día, semana, quincena, mes
        /// </summary>
        [JsonPropertyName("unidadPlazo")]
  public string UnidadPlazo => TipoPago?.ToLower() switch
    {
            "diario" => "día",
   "semanal" => "semana",
   "quincenal" => "quincena",
        "mensual" => "mes",
            _ => "cuota"
    };

        /// <summary>
 /// Unidad de plazo en plural
        /// </summary>
        [JsonPropertyName("unidadPlazoPlural")]
     public string UnidadPlazoPlural => TipoPago?.ToLower() switch
        {
          "diario" => "días",
            "semanal" => "semanas",
            "quincenal" => "quincenas",
            "mensual" => "meses",
            _ => "cuotas"
        };

        // ═══════════════════════════════════════════════════════════
 // 📊 CÁLCULOS DE MORA
        // ═══════════════════════════════════════════════════════════

        /// <summary>
        /// Monto total de mora acumulada en el préstamo
     /// </summary>
        public decimal MontoMora { get; set; }

        /// <summary>
   /// Días totales en mora
        /// </summary>
     public int DiasEnMora { get; set; }

        /// <summary>
        /// Indica si el préstamo tiene cuotas en mora
        /// </summary>
        public bool TieneMora { get; set; }

        /// <summary>
        /// Número de cuotas vencidas/atrasadas
        /// </summary>
        public int CuotasEnMora { get; set; }

        // ═══════════════════════════════════════════════════════════
  // 📈 PROGRESO DE PAGOS
        // ═══════════════════════════════════════════════════════════
    public decimal MontoTotalPagado { get; set; }
        public decimal TotalPagado { get; set; }
        public decimal MoraTotal { get; set; }
        public decimal MontoActualPendiente { get; set; }
        public decimal TotalAPagar { get; set; }
        public int CuotasPagadas { get; set; }
        public int CuotasPendientes { get; set; }
    public decimal PorcentajeAvance { get; set; }

        // ═══════════════════════════════════════════════════════════
      // 📅 FECHAS
        // ═══════════════════════════════════════════════════════════
     public DateTime FechaSolicitud { get; set; }
     public DateTime? FechaAprobacion { get; set; }
  public DateTime? FechaDesembolso { get; set; }
    public DateTime? FechaProximaCuota { get; set; }

        // ═══════════════════════════════════════════════════════════
        // 💲 CAMPOS FORMATEADOS PARA FRONTEND
        // ═══════════════════════════════════════════════════════════

        [JsonPropertyName("montoSolicitadoFormateado")]
        public string MontoSolicitadoFormateado => $"RD$ {MontoSolicitado:N2}";

        [JsonPropertyName("montoAprobadoFormateado")]
        public string MontoAprobadoFormateado => $"RD$ {MontoAprobado:N2}";

        [JsonPropertyName("tasaInteresFormateada")]
   public string TasaInteresFormateada => FormatearTasa(TasaInteresAplicada);

        [JsonPropertyName("tasaMoraFormateada")]
        public string TasaMoraFormateada => FormatearTasa(TasaMoraAplicada * 100);

        /// <summary>
        /// Plazo formateado según periodicidad:
        /// - Diario → "10 días"
        /// - Semanal → "6 semanas"  
      /// - Quincenal → "4 quincenas"
        /// - Mensual → "6 meses"
        /// </summary>
        [JsonPropertyName("plazoFormateado")]
        public string PlazoFormateado => FormatearPlazo(NumeroCuotas, TipoPago);

        /// <summary>
 /// Plazo con etiqueta (ej: "Plazo: 10 días")
        /// </summary>
        [JsonPropertyName("plazoConEtiqueta")]
     public string PlazoConEtiqueta => $"Plazo: {PlazoFormateado}";

        /// <summary>
        /// Solo el número y unidad sin formato adicional
  /// </summary>
        [JsonPropertyName("plazoTexto")]
  public string PlazoTexto => PlazoFormateado;

        /// <summary>
        /// Descripción del tipo de pago para mostrar al cliente
        /// Ej: "Pago Diario", "Pago Semanal", "Pago Quincenal", "Pago Mensual"
        /// </summary>
      [JsonPropertyName("tipoPagoDescripcion")]
        public string TipoPagoDescripcion => TipoPago?.ToLower() switch
        {
            "diario" => "Pago Diario",
    "semanal" => "Pago Semanal",
            "quincenal" => "Pago Quincenal",
            "mensual" => "Pago Mensual",
_ => "Pago Mensual"
        };

  /// <summary>
        /// Frecuencia de pago formateada
      /// Ej: "Cada día", "Cada 7 días", "Cada 15 días", "Cada 30 días"
    /// </summary>
        [JsonPropertyName("frecuenciaPago")]
        public string FrecuenciaPago => TipoPago?.ToLower() switch
    {
          "diario" => "Cada día",
"semanal" => "Cada 7 días",
        "quincenal" => "Cada 15 días",
          "mensual" => "Cada 30 días",
      _ => $"Cada {PeriodicidadDias} días"
   };

        /// <summary>
        /// Cuota mensual/semanal/diaria formateada según tipo de pago
        /// </summary>
        [JsonPropertyName("cuotaSegunTipo")]
        public string CuotaSegunTipo => TipoPago?.ToLower() switch
        {
   "diario" => "Cuota Diaria",
          "semanal" => "Cuota Semanal",
   "quincenal" => "Cuota Quincenal",
         "mensual" => "Cuota Mensual",
            _ => "Cuota"
        };

        /// <summary>
        /// Texto descriptivo completo del préstamo
      /// Ej: "Préstamo de RD$ 1,000.00 con 10 cuotas de pago diario"
   /// </summary>
     [JsonPropertyName("descripcionCompleta")]
        public string DescripcionCompleta => 
  $"Préstamo de RD$ {MontoSolicitado:N2} con {NumeroCuotas} cuotas de pago {TipoPago?.ToLower() ?? "mensual"}";

        /// <summary>
        /// Resumen corto para tarjetas
        /// Ej: "RD$ 1,000 - 10 días - Diario"
        /// </summary>
    [JsonPropertyName("resumenCorto")]
        public string ResumenCorto => $"RD$ {MontoSolicitado:N0} - {PlazoFormateado} - {TipoPago}";

        [JsonPropertyName("tipoPagoTexto")]
        public string TipoPagoTexto => TipoPago ?? "Mensual";

        [JsonPropertyName("valorCuotaFormateado")]
        public string ValorCuotaFormateado => $"RD$ {ValorCuotaBase:N2}";

   [JsonPropertyName("gananciaTotalFormateada")]
        public string GananciaTotalFormateada => $"RD$ {GananciaTotal:N2}";

        [JsonPropertyName("montoMoraFormateado")]
        public string MontoMoraFormateado => $"RD$ {MontoMora:N2}";

 [JsonPropertyName("totalAPagarFormateado")]
        public string TotalAPagarFormateado => $"RD$ {TotalAPagar:N2}";

        [JsonPropertyName("montoPendienteFormateado")]
        public string MontoPendienteFormateado => $"RD$ {MontoActualPendiente:N2}";

    [JsonPropertyName("montoPagadoFormateado")]
        public string MontoPagadoFormateado => $"RD$ {MontoTotalPagado:N2}";

[JsonPropertyName("porcentajeAvanceFormateado")]
        public string PorcentajeAvanceFormateado => $"{PorcentajeAvance:N1}%";

        [JsonPropertyName("progresoCuotas")]
        public string ProgresoCuotas => $"{CuotasPagadas} de {(TotalCuotas > 0 ? TotalCuotas : NumeroCuotas)}";

        /// <summary>
  /// Progreso con unidad de plazo
     /// Ej: "6 de 10 cuotas", "3 de 10 días pagados"
  /// </summary>
        [JsonPropertyName("progresoCuotasCompleto")]
        public string ProgresoCuotasCompleto => $"{CuotasPagadas} de {NumeroCuotas} cuotas";

        // ═══════════════════════════════════════════════════════════
  // 📊 INFORMACIÓN DE MORA SEGÚN TIPO DE PAGO
   // ═══════════════════════════════════════════════════════════

        /// <summary>
        /// Etiqueta de mora según tipo de préstamo
   /// </summary>
        [JsonPropertyName("etiquetaMora")]
        public string EtiquetaMora => TipoPago?.ToLower() switch
  {
            "diario" => $"Mora Diaria ({TasaMoraAplicada * 100:0}%)",
 "semanal" => $"Mora Semanal ({TasaMoraAplicada * 100:0}%)",
    "quincenal" => $"Mora Quincenal ({TasaMoraAplicada * 100:0}%)",
        "mensual" => $"Mora Mensual ({TasaMoraAplicada * 100:0}%)",
     _ => $"Mora ({TasaMoraAplicada * 100:0}%)"
        };

        /// <summary>
        /// Descripción de cómo se aplica la mora
        /// </summary>
        [JsonPropertyName("descripcionMora")]
        public string DescripcionMora => TipoPago?.ToLower() switch
        {
    "diario" => $"Se cobra {TasaMoraAplicada * 100:0}% por cada día de atraso",
    "semanal" => $"Se cobra {TasaMoraAplicada * 100:0}% por cada semana de atraso",
            "quincenal" => $"Se cobra {TasaMoraAplicada * 100:0}% por cada quincena de atraso",
 "mensual" => $"Se cobra {TasaMoraAplicada * 100:0}% por cada mes de atraso",
   _ => $"Se cobra {TasaMoraAplicada * 100:0}% por período de atraso"
        };

        // ═══════════════════════════════════════════════════════════
      // 👥 RELACIONES
        // ═══════════════════════════════════════════════════════════
        public int ClienteId { get; set; }
        public ProductoPrestamoDto? Producto { get; set; }
      public UserResponseDto? Cliente { get; set; }
public UserResponseDto? Analista { get; set; }
     public List<CuotaDto> PlanPagos { get; set; } = [];
        public List<CuotaDto> Cuotas { get; set; } = [];
     public List<DocumentoDto> Documentos { get; set; } = [];
        public List<DocumentoDto> DocumentosSubidos { get; set; } = [];

        // ═══════════════════════════════════════════════════════════
        // 📝 INFORMACIÓN DE SOLICITUD
        // ═══════════════════════════════════════════════════════════
        public decimal IngresoMensual { get; set; }
 public string TipoVivienda { get; set; } = string.Empty;
    public bool TieneOtrasDeudas { get; set; }
        public bool EsEmprendedor { get; set; }
        public string? DescripcionNegocio { get; set; }

        // ═══════════════════════════════════════════════════════════
    // 🔧 MÉTODOS AUXILIARES
        // ═══════════════════════════════════════════════════════════

        /// <summary>
        /// Formatea el plazo según la periodicidad
        /// </summary>
      private static string FormatearPlazo(int cuotas, string? tipoPago)
   {
      return tipoPago?.ToLower() switch
            {
      "diario" => $"{cuotas} {(cuotas == 1 ? "día" : "días")}",
            "semanal" => $"{cuotas} {(cuotas == 1 ? "semana" : "semanas")}",
      "quincenal" => $"{cuotas} {(cuotas == 1 ? "quincena" : "quincenas")}",
            "mensual" => $"{cuotas} {(cuotas == 1 ? "mes" : "meses")}",
_ => $"{cuotas} {(cuotas == 1 ? "cuota" : "cuotas")}"
            };
        }

   private static string FormatearTasa(decimal tasa)
        {
            if (tasa == Math.Truncate(tasa))
       return $"{tasa:N0}%";
            if (tasa * 10 == Math.Truncate(tasa * 10))
       return $"{tasa:N1}%";
            return $"{tasa:N2}%";
        }

        public void CalcularMora(IEnumerable<CuotaDto> cuotas)
        {
            var cuotasVencidas = cuotas.Where(c =>
     c.Estado != "Pagada" &&
                c.Estado != "Pagada con Mora" &&
       c.FechaVencimiento < DateTime.UtcNow).ToList();

   CuotasEnMora = cuotasVencidas.Count;
        TieneMora = CuotasEnMora > 0;

 if (TieneMora)
    {
    var cuotaMasAntigua = cuotasVencidas.OrderBy(c => c.FechaVencimiento).First();
DiasEnMora = (DateTime.UtcNow - cuotaMasAntigua.FechaVencimiento).Days;
         MontoMora = cuotasVencidas.Sum(c => c.MontoMoraAcumulada);

  if (MontoMora == 0 && TasaMoraAplicada > 0)
                {
        foreach (var cuota in cuotasVencidas)
                 {
      var diasMora = (DateTime.UtcNow - cuota.FechaVencimiento).Days;
       var saldoPendiente = cuota.MontoTotal - cuota.MontoPagado;
MontoMora += saldoPendiente * TasaMoraAplicada * diasMora;
   }
          }
            }
}

        public void CalcularProgreso(IEnumerable<CuotaDto> cuotas)
      {
            var listaCuotas = cuotas.ToList();
  TotalCuotas = listaCuotas.Count;
            CuotasPagadas = listaCuotas.Count(c => c.Estado == "Pagada" || c.Estado == "Pagada con Mora");
  CuotasPendientes = TotalCuotas - CuotasPagadas;

       MontoTotalPagado = listaCuotas.Sum(c => c.MontoPagado);
            TotalAPagar = listaCuotas.Sum(c => c.MontoTotal);
  MontoActualPendiente = TotalAPagar - MontoTotalPagado;

    PorcentajeAvance = TotalAPagar > 0
  ? Math.Round((MontoTotalPagado / TotalAPagar) * 100, 2)
: 0;

       var proximaCuota = listaCuotas
  .Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora")
   .OrderBy(c => c.FechaVencimiento)
    .FirstOrDefault();

            FechaProximaCuota = proximaCuota?.FechaVencimiento;
        }
    }
}
