// Infrastructure/Data/DTOs/Prestamos/ProductoPrestamoDto.cs
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Servicios.Dto
{
    /// <summary>
    /// Utilidades para manejar periodicidad de prestamos
    /// </summary>
    public static class PeriodicidadHelper
    {
        public static readonly string[] TiposValidos = { "Diario", "Semanal", "Quincenal", "Mensual" };

   public static int ObtenerDias(string tipoPago) => tipoPago?.ToLower() switch
        {
            "diario" => 1,
    "semanal" => 7,
      "quincenal" => 15,
 "mensual" => 30,
 _ => 30
        };

      public static string Normalizar(string tipoPago) => tipoPago?.ToLower() switch
        {
        "diario" => "Diario",
            "semanal" => "Semanal",
            "quincenal" => "Quincenal",
 "mensual" => "Mensual",
            _ => "Mensual"
      };

  public static bool EsValido(string tipoPago) =>
     !string.IsNullOrEmpty(tipoPago) &&
            TiposValidos.Any(v => v.Equals(tipoPago, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Normaliza un valor de porcentaje a entero (0-100).
        /// Si recibe 0.05, retorna 5. Si recibe 5, retorna 5.
        /// </summary>
        public static int NormalizarPorcentajeAEntero(decimal valor)
        {
    if (valor > 0 && valor < 1)
         return (int)Math.Round(valor * 100);
            return (int)Math.Round(valor);
        }

        /// <summary>
      /// Normaliza tasa de mora o penalidad a formato decimal.
        /// Acepta 5 (=5%) o 0.05 (=5%), retorna 0.05.
        /// </summary>
        public static decimal NormalizarTasaMora(decimal valor)
        {
            if (valor >= 1)
     return valor / 100m;
  return valor;
        }

        /// <summary>
        /// Normaliza tasa de mora o penalidad desde entero a formato decimal.
        /// Acepta int 5 (=5%), retorna 0.05.
        /// </summary>
        public static decimal NormalizarTasaMora(int valor)
        {
            return valor / 100m;
    }

        /// <summary>
    /// Convierte un porcentaje entero a decimal para calculos.
        /// 5 -> 0.05
        /// </summary>
public static decimal PorcentajeADecimal(int porcentaje)
        {
       return porcentaje / 100m;
        }
    }

    public class ProductoPrestamoDto
    {
   public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del producto es requerido")]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Descripcion { get; set; }

        public decimal TasaInteres { get; set; }
        public int PlazoMinimo { get; set; }
        public int PlazoMaximo { get; set; }
        public decimal MontoMinimo { get; set; }
        public decimal MontoMaximo { get; set; }
        public decimal Monto { get; set; }
        public int Cuotas { get; set; }
        public int PeriodicidadDias { get; set; } = 30;
        public decimal GananciaTotal { get; set; }
        public decimal ValorCuotaBase { get; set; }

        /// <summary>
        /// Tasa de mora en formato decimal (0.05 = 5%).
        /// Para compatibilidad con codigo existente.
        /// </summary>
     public decimal TasaMora { get; set; } = 0.05m;

      /// <summary>
  /// Tasa de mora en porcentaje entero (5 = 5%).
        /// Para el frontend.
      /// </summary>
        [JsonPropertyName("tasaMoraPorcentaje")]
        public int TasaMoraPorcentaje => TasaMora >= 1 ? (int)TasaMora : (int)(TasaMora * 100);

        /// <summary>
        /// Penalidad por pago anticipado en formato decimal (0.05 = 5%).
        /// Para compatibilidad con codigo existente.
        /// </summary>
        public decimal PenalidadPagoAnticipado { get; set; } = 0.05m;

        /// <summary>
    /// Penalidad en porcentaje entero (5 = 5%).
        /// Para el frontend.
        /// </summary>
        [JsonPropertyName("penalidadPorcentaje")]
  public int PenalidadPorcentaje => PenalidadPagoAnticipado >= 1 
     ? (int)PenalidadPagoAnticipado 
     : (int)(PenalidadPagoAnticipado * 100);

        public string TipoPago { get; set; } = "Mensual";
        public bool EsActivo { get; set; } = true;

        // CAMPOS FORMATEADOS

        [JsonPropertyName("montoMinimoFormateado")]
        public string MontoMinimoFormateado => $"RD$ {MontoMinimo:N2}";

        [JsonPropertyName("montoMaximoFormateado")]
        public string MontoMaximoFormateado => $"RD$ {MontoMaximo:N2}";

        [JsonPropertyName("montoFormateado")]
        public string MontoFormateado => $"RD$ {Monto:N2}";

        [JsonPropertyName("gananciaTotalFormateada")]
  public string GananciaTotalFormateada => $"RD$ {GananciaTotal:N2}";

        [JsonPropertyName("valorCuotaBaseFormateado")]
     public string ValorCuotaBaseFormateado => $"RD$ {ValorCuotaBase:N2}";

      [JsonPropertyName("tasaInteresFormateada")]
        public string TasaInteresFormateada => $"{TasaInteres}%";

  [JsonPropertyName("tasaMoraFormateada")]
        public string TasaMoraFormateada => $"{TasaMoraPorcentaje}%";

   [JsonPropertyName("penalidadPagoAnticipadoFormateada")]
        public string PenalidadPagoAnticipadoFormateada => $"{PenalidadPorcentaje}%";

        [JsonPropertyName("penalidadTexto")]
  public string PenalidadTexto => $"{PenalidadPorcentaje}%";

        [JsonPropertyName("plazoFormateado")]
        public string PlazoFormateado => GetPlazoFormateado();

     [JsonPropertyName("tipoPagoDescripcion")]
  public string TipoPagoDescripcion => TipoPago?.ToLower() switch
      {
         "diario" => "Pago Diario",
        "semanal" => "Pago Semanal",
      "quincenal" => "Pago Quincenal",
            "mensual" => "Pago Mensual",
            _ => "Pago Mensual"
        };

   [JsonPropertyName("frecuenciaPago")]
        public string FrecuenciaPago => TipoPago?.ToLower() switch
        {
        "diario" => "Cada dia",
            "semanal" => "Cada 7 dias",
        "quincenal" => "Cada 15 dias",
"mensual" => "Cada 30 dias",
   _ => $"Cada {PeriodicidadDias} dias"
        };

        [JsonPropertyName("descripcionCompleta")]
    public string DescripcionCompleta =>
         $"Prestamo de RD$ {Monto:N2} con {Cuotas} cuotas de pago {TipoPago?.ToLower() ?? "mensual"} de RD$ {ValorCuotaBase:N2}";

     [JsonPropertyName("resumenCorto")]
    public string ResumenCorto => $"RD$ {Monto:N0} - {PlazoFormateado} - {TipoPago}";

        [JsonPropertyName("totalAPagarFormateado")]
     public string TotalAPagarFormateado => $"RD$ {(Monto + GananciaTotal):N2}";

        [JsonPropertyName("rangoPlazos")]
        public string RangoPlazos => GetRangoPlazos();

        [JsonPropertyName("rangoMontos")]
        public string RangoMontos => $"RD$ {MontoMinimo:N0} - RD$ {MontoMaximo:N0}";

        [JsonPropertyName("estadoTexto")]
        public string EstadoTexto => EsActivo ? "Activo" : "Inactivo";

     private string GetPlazoFormateado()
   {
     return TipoPago?.ToLower() switch
       {
     "diario" => Cuotas == 1 ? "1 dia" : $"{Cuotas} dias",
     "semanal" => Cuotas == 1 ? "1 semana" : $"{Cuotas} semanas",
   "quincenal" => Cuotas == 1 ? "1 quincena" : $"{Cuotas} quincenas",
                "mensual" => Cuotas == 1 ? "1 mes" : $"{Cuotas} meses",
      _ => $"{Cuotas} cuotas"
  };
        }

    private string GetRangoPlazos()
        {
      var unidad = TipoPago?.ToLower() switch
    {
           "diario" => "dias",
   "semanal" => "semanas",
          "quincenal" => "quincenas",
                "mensual" => "meses",
      _ => "cuotas"
   };
  return PlazoMinimo == PlazoMaximo ? $"{PlazoMinimo} {unidad}" : $"{PlazoMinimo} - {PlazoMaximo} {unidad}";
        }
    }

    /// <summary>
    /// DTO para actualizar un producto de prestamo.
    /// Acepta porcentajes como enteros (5 = 5%) o decimales (0.05 = 5%).
    /// </summary>
    public class ActualizarProductoDto : IValidatableObject
    {
        [Required(ErrorMessage = "El nombre del producto es requerido")]
[MaxLength(100)]
 public string Nombre { get; set; } = string.Empty;

        [MaxLength(500)]
    public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El tipo de pago es requerido")]
        public string TipoPago { get; set; } = "Mensual";

        public int Cuotas { get; set; }

        public decimal TasaInteres { get; set; }

        /// <summary>
 /// Tasa de mora. Acepta 5 (=5%) o 0.05 (=5%).
        /// </summary>
   public decimal TasaMora { get; set; } = 5m;

        /// <summary>
        /// Penalidad por pago anticipado. Acepta 5 (=5%) o 0.05 (=5%).
        /// </summary>
     public decimal PenalidadPagoAnticipado { get; set; } = 5m;

        public int PlazoMinimo { get; set; }
   public int PlazoMaximo { get; set; }
 public decimal MontoMinimo { get; set; }
      public decimal MontoMaximo { get; set; }
        public bool EsActivo { get; set; } = true;
        public string? Motivo { get; set; }

        public int ObtenerPeriodicidadDias() => PeriodicidadHelper.ObtenerDias(TipoPago);
        public decimal ObtenerTasaMoraNormalizada() => PeriodicidadHelper.NormalizarTasaMora(TasaMora);
        public decimal ObtenerPenalidadNormalizada() => PeriodicidadHelper.NormalizarTasaMora(PenalidadPagoAnticipado);

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
   if (!PeriodicidadHelper.EsValido(TipoPago))
            {
 yield return new ValidationResult(
         $"Periodicidad no valida: '{TipoPago}'. Use: Diario, Semanal, Quincenal o Mensual",
           new[] { nameof(TipoPago) });
         }

        if (PlazoMaximo > 0 && PlazoMinimo > 0 && PlazoMaximo < PlazoMinimo)
{
       yield return new ValidationResult(
   "El plazo maximo no puede ser menor que el plazo minimo",
 new[] { nameof(PlazoMaximo) });
       }

         if (MontoMaximo > 0 && MontoMinimo > 0 && MontoMaximo < MontoMinimo)
            {
     yield return new ValidationResult(
       "El monto maximo no puede ser menor que el monto minimo",
          new[] { nameof(MontoMaximo) });
            }
  }
    }

    /// <summary>
    /// DTO para crear un nuevo producto de prestamo.
    /// Acepta porcentajes como enteros (5 = 5%) o decimales (0.05 = 5%).
    /// </summary>
    public class CrearProductoDto : IValidatableObject
    {
        [Required(ErrorMessage = "El nombre del producto es requerido")]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

      [MaxLength(500)]
 public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El monto es requerido")]
        public decimal Monto { get; set; }

    public int Cuotas { get; set; }

        [JsonPropertyName("numeroCuotas")]
        public int? NumeroCuotas
        {
       get => Cuotas > 0 ? Cuotas : null;
   set { if (value.HasValue && value.Value > 0) Cuotas = value.Value; }
        }

        [Required(ErrorMessage = "El tipo de pago es requerido")]
  public string TipoPago { get; set; } = "Mensual";

        [JsonPropertyName("periodicidad")]
     public string? Periodicidad
     {
         get => TipoPago;
       set { if (!string.IsNullOrEmpty(value)) TipoPago = value; }
        }

        public decimal TasaInteres { get; set; }

 /// <summary>
        /// Tasa de mora. Acepta 5 (=5%) o 0.05 (=5%).
        /// </summary>
      public decimal TasaMora { get; set; } = 5m;

        /// <summary>
    /// Penalidad por pago anticipado. Acepta 5 (=5%) o 0.05 (=5%).
    /// </summary>
        public decimal PenalidadPagoAnticipado { get; set; } = 5m;

        public int PlazoMinimo { get; set; }
   public int PlazoMaximo { get; set; }
        public decimal MontoMinimo { get; set; }
        public decimal MontoMaximo { get; set; }

        public int ObtenerPeriodicidadDias() => PeriodicidadHelper.ObtenerDias(TipoPago);
        public decimal ObtenerTasaMoraNormalizada() => PeriodicidadHelper.NormalizarTasaMora(TasaMora);
     public decimal ObtenerPenalidadNormalizada() => PeriodicidadHelper.NormalizarTasaMora(PenalidadPagoAnticipado);

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
         if (!PeriodicidadHelper.EsValido(TipoPago))
            {
         yield return new ValidationResult(
$"Periodicidad no valida: '{TipoPago}'. Use: Diario, Semanal, Quincenal o Mensual",
          new[] { nameof(TipoPago) });
    }

    if (Monto < 100)
      {
    yield return new ValidationResult(
          "El monto minimo es RD$ 100",
              new[] { nameof(Monto) });
          }

            if (Cuotas < 1 || Cuotas > 365)
            {
         yield return new ValidationResult(
              "El numero de cuotas debe estar entre 1 y 365",
   new[] { nameof(Cuotas) });
  }
 }
 }

    public class PrestamoResumenDto
    {
        public int PrestamoId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public string Producto { get; set; } = string.Empty;
   public string Estado { get; set; } = string.Empty;
        public int TotalCuotas { get; set; }
        public int CuotasPagadas { get; set; }
        public decimal TotalPagado { get; set; }
      public decimal SaldoPendiente { get; set; }
 public decimal PorcentajeAvance { get; set; }

  [JsonPropertyName("totalPagadoFormateado")]
        public string TotalPagadoFormateado => $"RD$ {TotalPagado:N2}";

        [JsonPropertyName("saldoPendienteFormateado")]
        public string SaldoPendienteFormateado => $"RD$ {SaldoPendiente:N2}";

        [JsonPropertyName("porcentajeAvanceFormateado")]
        public string PorcentajeAvanceFormateado => $"{PorcentajeAvance:N1}%";

[JsonPropertyName("progresoCuotas")]
        public string ProgresoCuotas => $"{CuotasPagadas} de {TotalCuotas}";
    }

    /// <summary>
    /// DTO para modificar la penalidad por pago anticipado de un producto.
    /// Acepta valores como enteros (5 = 5%) o decimales (0.05 = 5%).
    /// </summary>
    public class ModificarPenalidadDto
    {
     /// <summary>
        /// Nueva penalidad. Acepta 5 (=5%) o 0.05 (=5%).
  /// </summary>
        [Required(ErrorMessage = "La penalidad es requerida")]
   public decimal NuevaPenalidad { get; set; }

        [MaxLength(500)]
public string? Motivo { get; set; }

        /// <summary>
  /// Obtiene la penalidad normalizada a decimal. 5 -> 0.05
        /// </summary>
        public decimal ObtenerPenalidadNormalizada() => PeriodicidadHelper.NormalizarTasaMora(NuevaPenalidad);
    }

    /// <summary>
    /// DTO para modificar la tasa de interes
    /// </summary>
    public class ModificarTasaDto
    {
        [Required(ErrorMessage = "La nueva tasa es requerida")]
        [Range(0.01, 100, ErrorMessage = "La tasa debe estar entre 0.01% y 100%")]
        public decimal NuevaTasaInteres { get; set; }

 [MaxLength(500)]
        public string? Motivo { get; set; }
 }

    /// <summary>
  /// DTO para cambiar estado de un producto
    /// </summary>
    public class CambiarEstadoProductoDto
    {
        public bool Activo { get; set; }

  [MaxLength(500)]
        public string? Motivo { get; set; }
    }
}
