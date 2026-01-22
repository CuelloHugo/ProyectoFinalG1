using Datos;

namespace Servicios.Implementacion
{
/// <summary>
    /// Servicio especializado para el cálculo de moras según el tipo de préstamo.
    /// 
    /// ???????????????????????????????????????????????????????????????????????????????????
    /// REGLA FUNDAMENTAL (CRÍTICA): 
    /// ?? El día de vencimiento NO cuenta como día de mora
    /// La mora comienza a contarse a partir del día SIGUIENTE al vencimiento.
    /// 
    /// inicioMora = fechaVencimiento + 1 día
    /// Si fechaActual <= fechaVencimiento ? díasMora = 0
    /// ???????????????????????????????????????????????????????????????????????????????????
    /// 
    /// REGLAS DE CÁLCULO POR TIPO DE PRÉSTAMO:
    /// 
    /// DIARIO: La mora se calcula por cada día de atraso.
    ///    - Vence cada día
    ///    - Si no paga hoy, mañana tiene 1 mora
    ///    - Si no paga mañana, tiene 2 moras de atraso
  ///    - Mora acumulada = MontoCuota × TasaMora × DíasMora
    /// 
    /// SEMANAL: La mora se calcula cada 7 días de atraso.
    ///    - Vence cada 7 días
    ///    - Mora se genera cada 7 días completos de atraso
    ///    - Mora acumulada = MontoCuota × TasaMora × SemanasVencidas
    /// 
    /// QUINCENAL: La mora se calcula cada 15 días de atraso.
 ///    - Vence cada 15 días
    ///    - Mora se genera cada 15 días completos de atraso
    ///    - Mora acumulada = MontoCuota × TasaMora × QuincenasVencidas
    /// 
    /// MENSUAL: La mora se calcula cada 30 días de atraso.
    ///    - Vence cada 30 días
    ///    - Mora se genera cada 30 días completos de atraso
    ///    - Mora acumulada = MontoCuota × TasaMora × MesesVencidos
    /// 
    /// ???????????????????????????????????????????????????????????????????????????????????
    /// </summary>
  public static class MoraCalculatorService
    {
        /// <summary>
        /// Calcula la mora de una cuota basándose en el tipo de préstamo.
  /// REGLA CRÍTICA: El día de vencimiento NO cuenta como mora.
      /// </summary>
  public static MoraCalculoResultado CalcularMora(
      Cuota cuota,
  string tipoPago,
          decimal tasaMoraPorcentaje,
    DateTime? fechaActual = null)
     {
            // ???????????????????????????????????????????????????????????????
            // USAR SOLO FECHAS (SIN HORA) PARA EVITAR ERRORES
         // ???????????????????????????????????????????????????????????????
        var ahora = (fechaActual ?? DateTime.UtcNow).Date;
    var fechaVencimiento = cuota.FechaVencimiento.Date;
       
            var resultado = new MoraCalculoResultado
  {
     CuotaId = cuota.Id,
      NumeroCuota = cuota.NumeroCuota,
           FechaVencimiento = fechaVencimiento,
            FechaCalculo = ahora,
   FechaActual = ahora, // Nueva propiedad para el frontend
  TipoPrestamo = tipoPago,
      MontoCuota = cuota.MontoTotal
         };

            // Si la cuota ya está pagada, no hay mora
            if (cuota.Estado == "Pagada" || cuota.Estado == "Pagada con Mora")
            {
       resultado.EstaPagada = true;
 resultado.MensajeMora = "Cuota pagada";
        return resultado;
      }

  // ???????????????????????????????????????????????????????????????
          // REGLA CRÍTICA: Si fechaActual <= fechaVencimiento ? NO HAY MORA
  // ???????????????????????????????????????????????????????????????
            if (ahora <= fechaVencimiento)
          {
     resultado.DiasParaVencer = (int)(fechaVencimiento - ahora).TotalDays;
        resultado.MensajeMora = resultado.DiasParaVencer == 0 
   ? "Vence hoy" 
   : $"Vence en {resultado.DiasParaVencer} día(s)";
       return resultado;
   }

      // ???????????????????????????????????????????????????????????????
      // CÁLCULO DE DÍAS DE MORA
            // REGLA: El día de vencimiento NO cuenta como mora
        // inicioMora = fechaVencimiento + 1 día
       // diasMora = fechaActual - inicioMora + 1
      // Simplificado: diasMora = fechaActual - fechaVencimiento
  // ???????????????????????????????????????????????????????????????
         DateTime inicioMora = fechaVencimiento.AddDays(1);
      int diasMora = (int)(ahora - fechaVencimiento).TotalDays;
            
            resultado.DiasTranscurridos = diasMora; // Días desde el vencimiento (sin contar el día de vencimiento)
            resultado.DiasMora = diasMora; // Días de mora reales
   resultado.EstaVencida = true;
            resultado.MensajeMora = $"Vencida hace {diasMora} día(s)";

            // ???????????????????????????????????????????????????????????????
          // CALCULAR PERÍODOS DE MORA SEGÚN EL TIPO DE PRÉSTAMO
         // ???????????????????????????????????????????????????????????????
  var (periodosEnMora, tipoPeriodo, descripcionDetallada) = CalcularPeriodosEnMora(diasMora, tipoPago);
            resultado.PeriodosEnMora = periodosEnMora;
  resultado.TipoPeriodoMora = tipoPeriodo;
       resultado.DescripcionDetalladaMora = descripcionDetallada;

            // Si no hay períodos en mora, puede estar vencida pero aún no genera mora
            if (periodosEnMora <= 0)
            {
    return resultado;
 }

         // ???????????????????????????????????????????????????????????????
     // CÁLCULO DEL MONTO DE MORA
   // Fórmula: MontoCuota × (TasaMora/100) × PeriodosEnMora
    // ???????????????????????????????????????????????????????????????
   decimal tasaMoraDecimal = tasaMoraPorcentaje / 100m;
   decimal montoMoraPorPeriodo = cuota.MontoTotal * tasaMoraDecimal;
            decimal montoMoraTotal = montoMoraPorPeriodo * periodosEnMora;

  // Limitar la mora máxima al 100% del monto de la cuota
            decimal moraMaxima = cuota.MontoTotal;
          if (montoMoraTotal > moraMaxima)
      {
      montoMoraTotal = moraMaxima;
 }

            resultado.MontoMoraPorPeriodo = Math.Round(montoMoraPorPeriodo, 2);
  resultado.MontoMoraTotal = Math.Round(montoMoraTotal, 2);
            resultado.TotalAPagar = cuota.MontoTotal + resultado.MontoMoraTotal;

    // Para compatibilidad, también calculamos días de mora equivalentes
          resultado.DiasMoraEquivalente = CalcularDiasMoraEquivalente(periodosEnMora, tipoPago);

            return resultado;
        }

 /// <summary>
        /// Calcula los períodos en mora según el tipo de préstamo.
        /// COHERENTE: El período de mora = período de pago
/// </summary>
        private static (int periodos, string tipoPeriodo, string descripcion) CalcularPeriodosEnMora(int diasMora, string tipoPago)
        {
            if (diasMora <= 0)
         return (0, "ninguno", "Sin atraso");

     return tipoPago.ToLower() switch
{
      // ???????????????????????????????????????????????????????????????
         // DIARIO: Cada día es un período de mora
     // ???????????????????????????????????????????????????????????????
         "diario" => CalcularMoraDiaria(diasMora),

          // ???????????????????????????????????????????????????????????????
        // SEMANAL: Cada 7 días completos es un período de mora
        // ???????????????????????????????????????????????????????????????
         "semanal" => CalcularMoraSemanal(diasMora),

           // ???????????????????????????????????????????????????????????????
                // QUINCENAL: Cada 15 días completos es un período de mora
         // ???????????????????????????????????????????????????????????????
      "quincenal" => CalcularMoraQuincenal(diasMora),

        // ???????????????????????????????????????????????????????????????
     // MENSUAL: Cada 30 días completos es un período de mora
    // ???????????????????????????????????????????????????????????????
    "mensual" => CalcularMoraMensual(diasMora),

    // Por defecto, usar cálculo diario
       _ => CalcularMoraDiaria(diasMora)
            };
        }

        /// <summary>
      /// DIARIO: Mora por cada día de atraso
        /// </summary>
        private static (int periodos, string tipoPeriodo, string descripcion) CalcularMoraDiaria(int diasMora)
{
      string descripcion = diasMora == 1
          ? $"1 día de mora - 1 mora aplicada"
         : $"{diasMora} días de mora - {diasMora} moras acumuladas";

            return (diasMora, "días", descripcion);
        }

    /// <summary>
        /// SEMANAL: Mora por cada 7 días completos de atraso
        /// </summary>
  private static (int periodos, string tipoPeriodo, string descripcion) CalcularMoraSemanal(int diasMora)
    {
      int semanas = diasMora / 7;
  int diasRestantes = diasMora % 7;

     string descripcion;
 if (semanas == 0)
  {
       descripcion = $"Vencido hace {diasMora} día(s). " +
          $"Primera mora se genera a los 7 días. " +
            $"Faltan {7 - diasMora} día(s).";
       }
            else if (semanas == 1)
        {
            descripcion = $"1 semana de mora (vencido hace {diasMora} días). " +
        (diasRestantes > 0 ? $"Próxima mora en {7 - diasRestantes} día(s)." : "");
     }
      else
            {
   descripcion = $"{semanas} semanas de mora acumuladas (vencido hace {diasMora} días). " +
      (diasRestantes > 0 ? $"Próxima mora en {7 - diasRestantes} día(s)." : "");
    }

            return (semanas, "semanas", descripcion);
     }

        /// <summary>
      /// QUINCENAL: Mora por cada 15 días completos de atraso
        /// </summary>
     private static (int periodos, string tipoPeriodo, string descripcion) CalcularMoraQuincenal(int diasMora)
  {
            int quincenas = diasMora / 15;
    int diasRestantes = diasMora % 15;

        string descripcion;
            if (quincenas == 0)
            {
       descripcion = $"Vencido hace {diasMora} día(s). " +
       $"Primera mora se genera a los 15 días. " +
   $"Faltan {15 - diasMora} día(s).";
       }
   else if (quincenas == 1)
            {
                descripcion = $"1 quincena de mora (vencido hace {diasMora} días). " +
     (diasRestantes > 0 ? $"Próxima mora en {15 - diasRestantes} día(s)." : "");
      }
     else
    {
                descripcion = $"{quincenas} quincenas de mora acumuladas (vencido hace {diasMora} días). " +
     (diasRestantes > 0 ? $"Próxima mora en {15 - diasRestantes} día(s)." : "");
   }

    return (quincenas, "quincenas", descripcion);
        }

        /// <summary>
        /// MENSUAL: Mora por cada 30 días completos de atraso
   /// </summary>
        private static (int periodos, string tipoPeriodo, string descripcion) CalcularMoraMensual(int diasMora)
        {
            int meses = diasMora / 30;
 int diasRestantes = diasMora % 30;

 string descripcion;
            if (meses == 0)
            {
       descripcion = $"Vencido hace {diasMora} día(s). " +
      $"Primera mora se genera a los 30 días. " +
            $"Faltan {30 - diasMora} día(s).";
        }
         else if (meses == 1)
   {
      descripcion = $"1 mes de mora (vencido hace {diasMora} días). " +
    (diasRestantes > 0 ? $"Próxima mora en {30 - diasRestantes} día(s)." : "");
      }
            else
{
  descripcion = $"{meses} meses de mora acumulados (vencido hace {diasMora} días). " +
        (diasRestantes > 0 ? $"Próxima mora en {30 - diasRestantes} día(s)." : "");
   }

    return (meses, "meses", descripcion);
        }

        /// <summary>
        /// Calcula los días de mora equivalente para mantener compatibilidad.
    /// </summary>
        private static int CalcularDiasMoraEquivalente(int periodos, string tipoPago)
        {
            return tipoPago.ToLower() switch
            {
         "diario" => periodos,   // 1 período = 1 día
   "semanal" => periodos * 7,    // 1 período = 7 días
     "quincenal" => periodos * 15, // 1 período = 15 días
         "mensual" => periodos * 30,   // 1 período = 30 días
          _ => periodos
};
        }

        /// <summary>
    /// Calcula la mora para todas las cuotas de un préstamo.
        /// </summary>
    public static MoraPrestamoResultado CalcularMoraPrestamo(
        Prestamo prestamo,
         DateTime? fechaActual = null)
        {
     var ahora = (fechaActual ?? DateTime.UtcNow).Date;
    
    var resultado = new MoraPrestamoResultado
     {
                PrestamoId = prestamo.Id,
        TipoPrestamo = prestamo.ProductoPrestamo?.TipoPago ?? "Mensual",
      TasaMora = prestamo.ProductoPrestamo?.TasaMora ?? 0.05m,
        FechaCalculo = ahora
        };

            if (prestamo.Cuotas == null || !prestamo.Cuotas.Any())
            {
           return resultado;
       }

         string tipoPago = prestamo.ProductoPrestamo?.TipoPago ?? "Mensual";
        decimal tasaMora = (prestamo.ProductoPrestamo?.TasaMora ?? 0.05m) * 100; // Convertir a porcentaje

         var cuotasPendientes = prestamo.Cuotas
   .Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora")
     .OrderBy(c => c.NumeroCuota)
                .ToList();

     foreach (var cuota in cuotasPendientes)
            {
                var calculoMora = CalcularMora(cuota, tipoPago, tasaMora, ahora);
              resultado.DetallesCuotas.Add(calculoMora);

   if (calculoMora.EstaVencida && calculoMora.PeriodosEnMora > 0)
         {
           resultado.CuotasEnMora++;
       resultado.TotalMoraAcumulada += calculoMora.MontoMoraTotal;
      }
    }

            resultado.TotalCuotasPendientes = cuotasPendientes.Count;
  resultado.MontoCuotasPendientes = cuotasPendientes.Sum(c => c.MontoTotal);
   resultado.TotalAdeudado = resultado.MontoCuotasPendientes + resultado.TotalMoraAcumulada;

            // Obtener próxima cuota
            var proximaCuota = resultado.DetallesCuotas.FirstOrDefault();
       if (proximaCuota != null)
       {
   resultado.ProximaCuota = proximaCuota;
            }

  return resultado;
        }

        /// <summary>
        /// Obtiene descripción legible del período de mora.
        /// </summary>
  public static string ObtenerDescripcionMora(int periodos, string tipoPeriodo)
        {
      if (periodos <= 0)
           return "Sin mora";

            return tipoPeriodo.ToLower() switch
            {
            "días" => periodos == 1 ? "1 día de mora" : $"{periodos} días de mora",
        "semanas" => periodos == 1 ? "1 semana de mora" : $"{periodos} semanas de mora",
        "quincenas" => periodos == 1 ? "1 quincena de mora" : $"{periodos} quincenas de mora",
     "meses" => periodos == 1 ? "1 mes de mora" : $"{periodos} meses de mora",
       _ => $"{periodos} períodos de mora"
     };
     }

        /// <summary>
        /// Obtiene información detallada del cálculo de mora para fines informativos.
 /// </summary>
      public static string ObtenerExplicacionCalculo(string tipoPago)
   {
            return tipoPago.ToLower() switch
     {
       "diario" => "Préstamo DIARIO: Vence cada día. " +
     "La mora se genera por cada día de atraso (el día de vencimiento NO cuenta). " +
                    "Si vence el 15 y paga el 17, tiene 2 días de mora. " +
       "Fórmula: MontoCuota × TasaMora × DíasMora",

         "semanal" => "Préstamo SEMANAL: Vence cada 7 días. " +
           "La mora se genera por cada semana completa (7 días) de atraso. " +
          "El día de vencimiento NO cuenta. " +
         "Fórmula: MontoCuota × TasaMora × SemanasVencidas",

      "quincenal" => "Préstamo QUINCENAL: Vence cada 15 días. " +
  "La mora se genera por cada quincena completa (15 días) de atraso. " +
  "El día de vencimiento NO cuenta. " +
          "Fórmula: MontoCuota × TasaMora × QuincenasVencidas",

    "mensual" => "Préstamo MENSUAL: Vence cada 30 días. " +
          "La mora se genera por cada mes completo (30 días) de atraso. " +
    "El día de vencimiento NO cuenta. " +
   "Fórmula: MontoCuota × TasaMora × MesesVencidos",

                _ => "Mora estándar por período vencido. El día de vencimiento NO cuenta como mora."
            };
   }
    }

    /// <summary>
    /// Resultado del cálculo de mora para una cuota individual.
    /// </summary>
    public class MoraCalculoResultado
    {
      public int CuotaId { get; set; }
  public int NumeroCuota { get; set; }
   public DateTime FechaVencimiento { get; set; }
        public DateTime FechaCalculo { get; set; }
        
        /// <summary>
   /// Fecha actual del sistema (sin hora) - NUEVA PROPIEDAD
        /// </summary>
        public DateTime FechaActual { get; set; }
        
        public string TipoPrestamo { get; set; } = string.Empty;
 public decimal MontoCuota { get; set; }

        // Estado
   public bool EstaPagada { get; set; }
        public bool EstaVencida { get; set; }
      public int DiasParaVencer { get; set; }
        public int DiasTranscurridos { get; set; }
        
    /// <summary>
        /// Días de mora REALES (sin contar el día de vencimiento) - NUEVA PROPIEDAD
        /// </summary>
   public int DiasMora { get; set; }
        
        /// <summary>
        /// Mensaje descriptivo para el frontend - NUEVA PROPIEDAD
        /// Ejemplos: "Vencida hace 2 días", "Vence en 3 días", "Cuota pagada"
        /// </summary>
    public string MensajeMora { get; set; } = string.Empty;

        // Cálculo de mora
  public int PeriodosEnMora { get; set; }
        public string TipoPeriodoMora { get; set; } = "ninguno";
        public decimal MontoMoraPorPeriodo { get; set; }
   public decimal MontoMoraTotal { get; set; }
    public decimal TotalAPagar { get; set; }

        // Descripción detallada del cálculo
        public string DescripcionDetalladaMora { get; set; } = string.Empty;

   // Compatibilidad
   public int DiasMoraEquivalente { get; set; }

        // Propiedades calculadas
        public string DescripcionMora => MoraCalculatorService.ObtenerDescripcionMora(PeriodosEnMora, TipoPeriodoMora);
        public string MontoMoraFormateado => $"RD$ {MontoMoraTotal:N2}";
        public string TotalAPagarFormateado => $"RD$ {TotalAPagar:N2}";
        public string FechaVencimientoFormateada => FechaVencimiento.ToString("dd/MM/yyyy");
        public string FechaActualFormateada => FechaActual.ToString("dd/MM/yyyy");
        public string ExplicacionCalculo => MoraCalculatorService.ObtenerExplicacionCalculo(TipoPrestamo);
    }

    /// <summary>
    /// Resultado del cálculo de mora para todo un préstamo.
    /// </summary>
    public class MoraPrestamoResultado
    {
        public int PrestamoId { get; set; }
        public string TipoPrestamo { get; set; } = string.Empty;
        public decimal TasaMora { get; set; }
        public DateTime FechaCalculo { get; set; }

        // Totales
   public int TotalCuotasPendientes { get; set; }
     public int CuotasEnMora { get; set; }
        public decimal MontoCuotasPendientes { get; set; }
   public decimal TotalMoraAcumulada { get; set; }
        public decimal TotalAdeudado { get; set; }

   // Próxima cuota
        public MoraCalculoResultado? ProximaCuota { get; set; }

   // Detalle por cuota
        public List<MoraCalculoResultado> DetallesCuotas { get; set; } = new();

      // Propiedades formateadas
        public string TotalMoraFormateada => $"RD$ {TotalMoraAcumulada:N2}";
  public string TotalAdeudadoFormateada => $"RD$ {TotalAdeudado:N2}";
        public string FechaCalculoFormateada => FechaCalculo.ToString("dd/MM/yyyy");

        public string TipoPrestamoDescripcion => TipoPrestamo switch
        {
  "Diario" => "Préstamo Diario (vence cada día, mora diaria)",
            "Semanal" => "Préstamo Semanal (vence cada 7 días, mora cada 7 días)",
            "Quincenal" => "Préstamo Quincenal (vence cada 15 días, mora cada 15 días)",
     "Mensual" => "Préstamo Mensual (vence cada 30 días, mora cada 30 días)",
  _ => TipoPrestamo
        };

     public string ExplicacionCalculo => MoraCalculatorService.ObtenerExplicacionCalculo(TipoPrestamo);
 }
}
