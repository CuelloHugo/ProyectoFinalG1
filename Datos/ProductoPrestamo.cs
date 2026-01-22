using System.ComponentModel.DataAnnotations;

namespace Datos
{
    /// <summary>
    /// Define los parámetros fijos de un tipo de préstamo.
    /// Los 4 productos base son creados exclusivamente desde el backend.
    /// Solo el SuperAdmin puede modificar tasas o activar/desactivar productos.
    /// </summary>
    public class ProductoPrestamo
    {
      public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Descripcion { get; set; }

        // ═══════════════════════════════════════════════════════════════
        // PARÁMETROS DE CAPITAL Y PLAZO
        // ═══════════════════════════════════════════════════════════════
        
  /// <summary>
     /// Monto fijo del préstamo (RD$ 1,000 | 3,000 | 5,000 | 20,000)
        /// </summary>
    public decimal Monto { get; set; }

        /// <summary>
     /// Monto mínimo permitido (igual al monto fijo para productos base)
        /// </summary>
        public decimal MontoMinimo { get; set; }

        /// <summary>
        /// Monto máximo permitido (igual al monto fijo para productos base)
        /// </summary>
        public decimal MontoMaximo { get; set; }

     /// <summary>
        /// Cantidad de cuotas fijas del préstamo
        /// </summary>
    public int Cuotas { get; set; }

        /// <summary>
        /// Días entre pagos: 1=Diario, 7=Semanal, 15=Quincenal, 30=Mensual
        /// </summary>
        public int PeriodicidadDias { get; set; }

 /// <summary>
        /// Tipo de pago: "Diario", "Semanal", "Quincenal", "Mensual"
        /// </summary>
 [MaxLength(20)]
   public string TipoPago { get; set; } = "Mensual";

        /// <summary>
  /// Plazo mínimo en número de cuotas
        /// </summary>
        public int PlazoMinimo { get; set; }

        /// <summary>
        /// Plazo máximo en número de cuotas
        /// </summary>
        public int PlazoMaximo { get; set; }

   // ═══════════════════════════════════════════════════════════════
        // PARÁMETROS FINANCIEROS
   // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Tasa de interés del préstamo (porcentaje). 
        /// Solo el SuperAdmin puede modificarla.
        /// Los cambios NO afectan préstamos ya creados.
        /// </summary>
        public decimal TasaInteres { get; set; }

        /// <summary>
        /// Ganancia total fija: Monto × (TasaInteres / 100)
        /// </summary>
        public decimal GananciaTotal { get; set; }

        /// <summary>
        /// Valor de cada cuota: (Monto + GananciaTotal) / Cuotas
        /// </summary>
        public decimal ValorCuotaBase { get; set; }

        // ═══════════════════════════════════════════════════════════════
   // PARÁMETROS DE MORA
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Tasa de mora como porcentaje entero (0-100).
        /// Por defecto 5 = 5% por cuota vencida.
        /// Se calcula: ValorCuota × (TasaMoraEntero / 100)
        /// </summary>
        public int TasaMoraEntero { get; set; } = 5;

        /// <summary>
     /// [OBSOLETO - Usar TasaMoraEntero] Tasa de mora decimal.
   /// Mantenido para compatibilidad con datos existentes.
   /// </summary>
        public decimal TasaMora { get; set; } = 0.05m;

        /// <summary>
        /// Penalidad por pago anticipado como porcentaje entero (0-100).
        /// Por defecto 5 = 5% sobre el capital pendiente.
        /// Solo aplica si el cliente paga todo antes de finalizar.
        /// </summary>
        [Range(0, 100, ErrorMessage = "La penalidad debe ser un valor entre 0 y 100")]
   public int PenalidadPagoAnticipadoEntero { get; set; } = 5;

        /// <summary>
  /// [OBSOLETO - Usar PenalidadPagoAnticipadoEntero] Penalidad decimal.
        /// Mantenido para compatibilidad con datos existentes.
        /// </summary>
     public decimal PenalidadPagoAnticipado { get; set; } = 0.05m;

        // ═══════════════════════════════════════════════════════════════
      // ESTADO Y CONTROL
        // ═══════════════════════════════════════════════════════════════

    /// <summary>
        /// Indica si el producto está activo y disponible para solicitudes.
        /// Solo el SuperAdmin puede activar/desactivar productos.
      /// </summary>
        public bool? EsActivo { get; set; } = true;

     /// <summary>
     /// Indica si es un producto base del sistema (NO se puede eliminar).
        /// Los 4 productos iniciales tienen EsProductoBase = true.
        /// </summary>
        public bool EsProductoBase { get; set; } = false;

        /// <summary>
   /// Fecha de creación del producto
        /// </summary>
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Fecha de última modificación (para auditoría)
   /// </summary>
        public DateTime? FechaModificacion { get; set; }

        /// <summary>
        /// ID del usuario que realizó la última modificación (auditoría)
        /// </summary>
    public int? ModificadoPorUsuarioId { get; set; }

        // ═══════════════════════════════════════════════════════════════
     // NAVEGACIÓN
// ═══════════════════════════════════════════════════════════════

    /// <summary>
        /// Préstamos asociados a este producto
 /// </summary>
        public virtual ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();

        // ═══════════════════════════════════════════════════════════════
        // PROPIEDADES CALCULADAS (Para compatibilidad)
  // ═══════════════════════════════════════════════════════════════

    /// <summary>
        /// Obtiene la tasa de mora como decimal para cálculos internos
        /// </summary>
        public decimal TasaMoraDecimal => TasaMoraEntero / 100m;

  /// <summary>
     /// Obtiene la penalidad como decimal para cálculos internos
 /// </summary>
        public decimal PenalidadDecimal => PenalidadPagoAnticipadoEntero / 100m;

        /// <summary>
        /// Texto formateado de la penalidad (ej: "5%")
        /// </summary>
        public string PenalidadTexto => $"{PenalidadPagoAnticipadoEntero}%";

      /// <summary>
      /// Texto formateado de la tasa de mora (ej: "5%")
        /// </summary>
   public string TasaMoraTexto => $"{TasaMoraEntero}%";
    }
}

