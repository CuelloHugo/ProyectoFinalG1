using System;

namespace Servicios.Dto
{
    public class CuotaDto
    {
        public int Id { get; set; }
        public int NumeroCuota { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaVencimiento { get; set; }
        public decimal MontoPrincipal { get; set; }
        public decimal MontoInteres { get; set; }
        public decimal MontoTotal { get; set; } // Originalmente MontoPrincipal + MontoInteres
        public decimal MontoMoraAcumulada { get; set; }
        public decimal MontoPagado { get; set; }
        public DateTime? FechaPagoReal { get; set; }
        public bool EstaVencida { get; set; }
        public string TiempoRestanteTexto { get; set; } = string.Empty;
        public bool EsPrimeraPendiente { get; set; }

        /// <summary>
        /// Abono a Capital - Monto adicional para reducir el capital
        /// Por defecto es RD$0.00 para todos los clientes
        /// </summary>
        public decimal AbonoCapital { get; set; } = 0m;

        // ═══════════════════════════════════════════════════════════════
        // INFORMACIÓN DEL TIPO DE PRÉSTAMO Y MORA
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Tipo de pago del préstamo: Diario, Semanal, Quincenal, Mensual
        /// </summary>
        public string TipoPago { get; set; } = string.Empty;

        /// <summary>
        /// Tasa de mora del préstamo (ej: 0.05 para 5%)
        /// </summary>
        public decimal TasaMora { get; set; }

        /// <summary>
        /// Saldo pendiente del préstamo después de esta cuota
        /// </summary>
        public decimal SaldoPendiente { get; set; }

        /// <summary>
        /// Períodos de mora según el tipo de préstamo
        /// </summary>
        public int PeriodosEnMora { get; set; }

        /// <summary>
        /// Tipo de período de mora: días, semanas, quincenas, meses
        /// </summary>
        public string TipoPeriodoMora { get; set; } = string.Empty;

        /// <summary>
        /// Descripción de la mora (ej: "2 días de mora")
        /// </summary>
        public string DescripcionMora { get; set; } = string.Empty;

        // ═══════════════════════════════════════════════════════════════
        // PROPIEDADES FORMATEADAS PARA EL FRONTEND
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Capital formateado como moneda
        /// </summary>
        public string CapitalFormateado => $"RD$ {MontoPrincipal:N2}";

        /// <summary>
        /// Interés formateado como moneda
        /// </summary>
        public string InteresFormateado => $"RD$ {MontoInteres:N2}";

        /// <summary>
        /// Etiqueta de mora según el tipo de préstamo
        /// Ejemplo: "Mora / Recargo 5% Diario:", "Mora / Recargo 5% Semanal:", etc.
        /// </summary>
        public string EtiquetaMora => TipoPago switch
        {
            "Diario" => $"Mora / Recargo {TasaMora * 100:0}% Diario:",
            "Semanal" => $"Mora / Recargo {TasaMora * 100:0}% Semanal:",
            "Quincenal" => $"Mora / Recargo {TasaMora * 100:0}% Quincenal:",
            "Mensual" => $"Mora / Recargo {TasaMora * 100:0}% Mensual:",
            _ => $"Mora / Recargo {TasaMora * 100:0}%:"
        };

        /// <summary>
        /// Mora formateada como moneda
        /// </summary>
        public string MoraFormateada => $"RD$ {MontoMoraAcumulada:N2}";

        /// <summary>
        /// Saldo pendiente formateado como moneda
        /// </summary>
        public string SaldoFormateado => $"RD$ {SaldoPendiente:N2}";

        /// <summary>
        /// Monto total formateado como moneda
        /// </summary>
        public string MontoTotalFormateado => $"RD$ {MontoTotal:N2}";

        /// <summary>
        /// Total a pagar (cuota + mora) formateado
        /// </summary>
        public decimal TotalAPagar => MontoTotal + MontoMoraAcumulada;

        /// <summary>
        /// Total a pagar formateado como moneda
        /// </summary>
        public string TotalAPagarFormateado => $"RD$ {TotalAPagar:N2}";

        /// <summary>
        /// Abono a Capital formateado como moneda
        /// </summary>
        public string AbonoCapitalFormateado => $"RD$ {AbonoCapital:N2}";

        /// <summary>
        /// Fecha de vencimiento formateada
        /// </summary>
        public string FechaVencimientoFormateada => FechaVencimiento.ToString("dd MMM yyyy");

        // ═══════════════════════════════════════════════════════════════
        // DESGLOSE COMPLETO PARA EL FRONTEND
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Objeto de desglose para mostrar en el frontend
        /// </summary>
        public DesgloseCuotaDto Desglose => new DesgloseCuotaDto
        {
            Capital = MontoPrincipal,
            CapitalFormateado = CapitalFormateado,
            Interes = MontoInteres,
            InteresFormateado = InteresFormateado,
            EtiquetaMora = EtiquetaMora,
            Mora = MontoMoraAcumulada,
            MoraFormateada = MoraFormateada,
            Saldo = SaldoPendiente,
            SaldoFormateado = SaldoFormateado,
            TipoPago = TipoPago,
            TasaMora = TasaMora,
            PeriodosEnMora = PeriodosEnMora,
            TipoPeriodoMora = TipoPeriodoMora,
            DescripcionMora = DescripcionMora
        };
    }

    /// <summary>
    /// DTO para el desglose de una cuota (para mostrar en el frontend)
    /// </summary>
    public class DesgloseCuotaDto
    {
        /// <summary>
        /// Monto del capital
        /// </summary>
        public decimal Capital { get; set; }

        /// <summary>
        /// Capital formateado: "RD$ 100.00"
        /// </summary>
        public string CapitalFormateado { get; set; } = string.Empty;

        /// <summary>
        /// Monto del interés
        /// </summary>
        public decimal Interes { get; set; }

        /// <summary>
        /// Interés formateado: "RD$ 10.00"
        /// </summary>
        public string InteresFormateado { get; set; } = string.Empty;

        /// <summary>
        /// Etiqueta de mora según tipo de préstamo
        /// Ejemplo: "Mora / Recargo 5% Diario:", "Mora / Recargo 5% Mensual:"
        /// </summary>
        public string EtiquetaMora { get; set; } = string.Empty;

        /// <summary>
        /// Monto de la mora
        /// </summary>
        public decimal Mora { get; set; }

        /// <summary>
        /// Mora formateada: "RD$ 0.00"
        /// </summary>
        public string MoraFormateada { get; set; } = string.Empty;

        /// <summary>
        /// Saldo pendiente del préstamo
        /// </summary>
        public decimal Saldo { get; set; }

        /// <summary>
        /// Saldo formateado: "RD$ 800.00"
        /// </summary>
        public string SaldoFormateado { get; set; } = string.Empty;

        /// <summary>
        /// Tipo de pago: Diario, Semanal, Quincenal, Mensual
        /// </summary>
        public string TipoPago { get; set; } = string.Empty;

        /// <summary>
        /// Tasa de mora (ej: 0.05 para 5%)
        /// </summary>
        public decimal TasaMora { get; set; }

        /// <summary>
        /// Períodos en mora según el tipo de préstamo
        /// </summary>
        public int PeriodosEnMora { get; set; }

        /// <summary>
        /// Tipo de período: días, semanas, quincenas, meses
        /// </summary>
        public string TipoPeriodoMora { get; set; } = string.Empty;

        /// <summary>
        /// Descripción de la mora: "2 días de mora", "1 semana de mora", etc.
        /// </summary>
        public string DescripcionMora { get; set; } = string.Empty;
    }
}
