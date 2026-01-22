using System.ComponentModel.DataAnnotations;

namespace Datos
{
    /// <summary>
    /// Representa una cuota individual dentro de un contrato de Préstamo.
    /// ═══════════════════════════════════════════════════════════════
    /// CÁLCULO DE MORA:
    /// - Mora = MontoCuota * TasaMora * DíasEnMora
    /// - DíasEnMora = FechaActual - FechaVencimiento (solo si > 0)
    /// - La mora se recalcula en cada consulta
    /// ═══════════════════════════════════════════════════════════════
    /// </summary>
    public class Cuota
    {
        public int Id { get; set; }

        // RELACIÓN con el Prestamo (Muchos a Uno)
        [Required]
        public int PrestamoId { get; set; }
        public virtual Prestamo? Prestamo { get; set; }

        // Identificación y Estado
        [Required]
        public int NumeroCuota { get; set; }

        /// <summary>
        /// Estados posibles: Pendiente, Pagada, Atrasada, Pagada con Mora
        /// </summary>
        [Required, MaxLength(50)]
        public string Estado { get; set; } = "Pendiente";

        // ═══════════════════════════════════════════════════════════════
        // FECHAS CRÍTICAS
        // ═══════════════════════════════════════════════════════════════

        [Required]
        public DateTime FechaVencimiento { get; set; }
        public DateTime? FechaPagoReal { get; set; }

        // ═══════════════════════════════════════════════════════════════
        // DESGLOSE FINANCIERO (Fijo al crear la cuota)
        // ═══════════════════════════════════════════════════════════════

        [Required]
        public decimal MontoPrincipal { get; set; }

        [Required]
        public decimal MontoInteres { get; set; }

        /// <summary>
        /// Suma de Principal + Interés (sin mora)
        /// </summary>
        [Required]
        public decimal MontoTotal { get; set; }

        /// <summary>
        /// Abono a Capital - Monto adicional que el cliente paga para reducir el capital
        /// Por defecto es 0.00 para todos los clientes
        /// </summary>
        public decimal AbonoCapital { get; set; } = 0m;

        // ═══════════════════════════════════════════════════════════════
        // MORA Y PENALIZACIONES
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Días transcurridos desde el vencimiento (calculado dinámicamente)
        /// </summary>
        public int DiasMora { get; set; } = 0;

        /// <summary>
        /// Monto de mora calculado: MontoCuota * TasaMora * DíasMora
        /// </summary>
        public decimal MontoMora { get; set; } = 0m;

        /// <summary>
        /// Mora acumulada histórica (para referencia)
        /// </summary>
        public decimal MontoMoraAcumulada { get; set; } = 0m;

        /// <summary>
        /// Legacy: Mora acumulada (mantener compatibilidad)
        /// </summary>
        public decimal MoraAcumulada { get; set; } = 0m;

        /// <summary>
        /// Indica si ya se aplicó mora a esta cuota
        /// </summary>
        public bool MoraAplicada { get; set; } = false;

        /// <summary>
        /// Monto total pagado (puede incluir mora)
        /// </summary>
        public decimal MontoPagado { get; set; } = 0m;

        // ═══════════════════════════════════════════════════════════════
        // FLAGS DE ESTADO (Calculados en backend)
        // ═══════════════════════════════════════════════════════════════

        public bool EstaVencida { get; set; }
        public bool EsPrimeraPendiente { get; set; }

        // ═══════════════════════════════════════════════════════════════
        // INFORMACIÓN DEL PAGO (Solo si está pagada)
        // ═══════════════════════════════════════════════════════════════

        public int? PagadoPorAnalistaId { get; set; }
        public virtual Usuario? PagadoPorAnalista { get; set; }

        [MaxLength(50)]
        public string? MetodoPago { get; set; }

        [MaxLength(100)]
        public string? ReferenciaPago { get; set; }

        [MaxLength(500)]
        public string? ComentariosPago { get; set; }

        /// <summary>
        /// Fecha en que se registró el último cálculo de mora
        /// </summary>
        public DateTime? FechaUltimoCalculoMora { get; set; }
    }
}

