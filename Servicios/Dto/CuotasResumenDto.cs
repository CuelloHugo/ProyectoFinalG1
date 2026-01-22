namespace Servicios.Dto
{
    /// <summary>
    /// DTO para resumen de cuotas de un préstamo
    /// </summary>
    public class CuotasResumenDto
    {
        public int PrestamoId { get; set; }
        public int TotalCuotas { get; set; }
        public int CuotasPagadas { get; set; }
        public int CuotasPendientes { get; set; }
        public int CuotasAtrasadas { get; set; }
        public decimal TotalAPagar { get; set; }
        public string TotalAPagarFormateado => $"RD$ {TotalAPagar:N2}";
        public decimal TotalPagado { get; set; }
        public string TotalPagadoFormateado => $"RD$ {TotalPagado:N2}";
        public decimal MoraAcumulada { get; set; }
        public string MoraAcumuladaFormateada => $"RD$ {MoraAcumulada:N2}";

        /// <summary>
        /// Total de Abono a Capital - Por defecto RD$0.00 para todos los clientes
        /// </summary>
        public decimal TotalAbonoCapital { get; set; } = 0m;
        public string TotalAbonoCapitalFormateado => $"RD$ {TotalAbonoCapital:N2}";

        public decimal SaldoPendiente { get; set; }
        public string SaldoPendienteFormateado => $"RD$ {SaldoPendiente:N2}";

        /// <summary>
        /// Información de la próxima cuota pendiente
        /// </summary>
        public ProximaCuotaResumenDto? ProximaCuota { get; set; }
    }

    /// <summary>
    /// DTO para la próxima cuota en el resumen
    /// </summary>
    public class ProximaCuotaResumenDto
    {
        public int CuotaId { get; set; }
        public int NumeroCuota { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string FechaVencimientoFormateada => FechaVencimiento.ToString("dd/MM/yyyy");
        public decimal MontoTotal { get; set; }
        public string MontoTotalFormateado => $"RD$ {MontoTotal:N2}";
        public decimal MontoMora { get; set; }
        public string MontoMoraFormateado => $"RD$ {MontoMora:N2}";

        /// <summary>
        /// Abono a Capital - Por defecto RD$0.00
        /// </summary>
        public decimal AbonoCapital { get; set; } = 0m;
        public string AbonoCapitalFormateado => $"RD$ {AbonoCapital:N2}";

        public decimal TotalAPagar { get; set; }
        public string TotalAPagarFormateado => $"RD$ {TotalAPagar:N2}";
        public string Estado { get; set; } = string.Empty;
        public int DiasMora { get; set; }
        public bool EstaVencida { get; set; }

        // ???????????????????????????????????????????????????????????????
        // NUEVOS CAMPOS PARA MORA POR TIPO DE PRÉSTAMO
        // ???????????????????????????????????????????????????????????????

        /// <summary>
        /// Cantidad de períodos en mora según el tipo de préstamo
        /// - Diario: días de mora
        /// - Semanal/Quincenal: semanas de mora
        /// - Mensual: meses de mora
        /// </summary>
        public int PeriodosEnMora { get; set; }

        /// <summary>
        /// Tipo de período de mora: días, semanas, meses
        /// </summary>
        public string TipoPeriodoMora { get; set; } = "ninguno";

        /// <summary>
        /// Descripción legible de la mora: "2 semanas de mora", "1 mes de mora", etc.
        /// </summary>
        public string DescripcionMora { get; set; } = "Sin mora";
    }
}
