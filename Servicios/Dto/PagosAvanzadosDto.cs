using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Servicios.Dto
{
    // DTO para registrar un abono a capital.
    public class AbonoCapitalDto
    {
        [Required(ErrorMessage = "El ID del prestamo es requerido")]
        public int PrestamoId { get; set; }

        [Required(ErrorMessage = "El monto del abono es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a0")]
        public decimal MontoAbono { get; set; }

        [MaxLength(50)]
        public string MetodoPago { get; set; } = "Efectivo";

        [MaxLength(100)]
        public string? Referencia { get; set; }

        [MaxLength(500)]
        public string? Comentarios { get; set; }
    }

    // DTO para solicitar un pago completo anticipado.
    public class PagoAnticipadoDto
    {
        [Required(ErrorMessage = "El ID del prestamo es requerido")]
        public int PrestamoId { get; set; }

        [Required(ErrorMessage = "pagoProvisionalId es requerido. Primero ejecuta GET /calculo-anticipado")]
        public int? PagoProvisionalId { get; set; }

        [Required(ErrorMessage = "montoPagado es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
        public decimal? MontoPagado { get; set; }

        [Required(ErrorMessage = "El método de pago es requerido")]
        [MaxLength(50)]
        public string MetodoPago { get; set; } = "Efectivo";

        [MaxLength(100)]
        public string? Referencia { get; set; }

        [MaxLength(500)]
        public string? Comentarios { get; set; }

        /// <summary>
        /// Si es true, confirma el pago. Si es false, solo calcula el monto.
        /// </summary>
        public bool ConfirmarPago { get; set; } = false;
    }

    // Respuesta despues de aplicar un abono a capital.
    public class AbonoCapitalResultadoDto
    {
        public int PrestamoId { get; set; }
        public string TipoPago { get; set; } = "ABONO_CAPITAL";

        public decimal MontoAbono { get; set; }
        public decimal AbonoAMora { get; set; }
        public decimal AbonoAInteres { get; set; }
        public decimal AbonoACapital { get; set; }
        public decimal Penalidad { get; set; }

        public decimal SaldoCapitalAnterior { get; set; }
        public decimal SaldoCapitalActual { get; set; }
        public decimal SaldoTotalPendiente { get; set; }

        public int CuotasAfectadas { get; set; }
        public int CuotasPendientes { get; set; }

        public string Mensaje { get; set; } = string.Empty;
        public DateTime FechaPago { get; set; } = DateTime.UtcNow;

        public int AnalistaId { get; set; }
        public string AnalistaNombre { get; set; } = string.Empty;

        // Formatted helpers for controllers/frontend
        public string MontoAbonoFormateado => $"RD$ {MontoAbono:N2}";
        public string AbonoAMoraFormateado => $"RD$ {AbonoAMora:N2}";
        public string AbonoAInteresFormateado => $"RD$ {AbonoAInteres:N2}";
        public string AbonoACapitalFormateado => $"RD$ {AbonoACapital:N2}";
        public string SaldoCapitalAnteriorFormateado => $"RD$ {SaldoCapitalAnterior:N2}";
        public string SaldoCapitalActualFormateado => $"RD$ {SaldoCapitalActual:N2}";
        public string SaldoTotalPendienteFormateado => $"RD$ {SaldoTotalPendiente:N2}";
        public string FechaPagoFormateada => FechaPago.ToString("dd/MM/yyyy HH:mm");

        // Add computed capital reduced and formatted helper
        public decimal CapitalReducido => SaldoCapitalAnterior - SaldoCapitalActual;
        public string CapitalReducidoFormateado => $"RD$ {CapitalReducido:N2}";
    }

    public class CalculoPagoAnticipadoDto
    {
        public int PrestamoId { get; set; }
        public string EstadoPrestamo { get; set; } = string.Empty;

        public string ProductoNombre { get; set; } = string.Empty;
        public string ClienteNombre { get; set; } = string.Empty;

        public decimal CapitalPendiente { get; set; }
        public decimal InteresPendiente { get; set; }
        public decimal MoraPendiente { get; set; }

        public int PorcentajePenalidad { get; set; }
        public decimal MontoPenalidad { get; set; }

        public int CuotasPagadas { get; set; }
        public int CuotasPendientes { get; set; }
        public int TotalCuotas { get; set; }

        // Estimación de ahorro en intereses
        public decimal AhorroIntereses { get; set; }

        public bool PuedeRealizarPago { get; set; } = true;
        public string Mensaje { get; set; } = string.Empty;
        public DateTime FechaCalculo { get; set; } = DateTime.UtcNow;

        // Pago provisional persistido en DB (si existe)
        public int? PagoProvisionalId { get; set; }
        public decimal? PagoProvisionalMonto { get; set; }

        // Computed/Formatted properties used by controllers
        public decimal Subtotal => CapitalPendiente + InteresPendiente + MoraPendiente;
        public decimal TotalAPagar => Subtotal + MontoPenalidad;

        public string CapitalPendienteFormateado => $"RD$ {CapitalPendiente:N2}";
        public string InteresPendienteFormateado => $"RD$ {InteresPendiente:N2}";
        public string MoraPendienteFormateado => $"RD$ {MoraPendiente:N2}";
        public string SubtotalFormateado => $"RD$ {Subtotal:N2}";
        public string PorcentajePenalidadFormateado => $"{PorcentajePenalidad}%";
        public string MontoPenalidadFormateado => $"RD$ {MontoPenalidad:N2}";
        public string TotalAPagarFormateado => $"RD$ {TotalAPagar:N2}";
        public string AhorroInteresesFormateado => $"RD$ {AhorroIntereses:N2}";
        public string FechaCalculoFormateada => FechaCalculo.ToString("dd/MM/yyyy HH:mm");
    }

    public class PagoAnticipadoResultadoDto
    {
        public int PrestamoId { get; set; }
        public string TipoPago { get; set; } = "PAGO_ANTICIPADO";

        public decimal CapitalPagado { get; set; }
        public decimal InteresPagado { get; set; }
        public decimal MoraPagada { get; set; }
        public decimal PenalidadPagada { get; set; }

        public string EstadoPrestamoAnterior { get; set; } = string.Empty;
        public string EstadoPrestamoNuevo { get; set; } = "COMPLETADO";

        public int CuotasCanceladas { get; set; }
        public DateTime? FechaCierre { get; set; }
        public decimal MontoPagado { get; set; }

        // Total pagado (incluye penalidad)
        public decimal TotalPagado { get; set; }

        public int AnalistaId { get; set; }
        public string AnalistaNombre { get; set; } = string.Empty;

        public string Mensaje { get; set; } = string.Empty;

        // Formatted helpers
        public string CapitalPagadoFormateado => $"RD$ {CapitalPagado:N2}";
        public string InteresPagadoFormateado => $"RD$ {InteresPagado:N2}";
        public string MoraPagadaFormateado => $"RD$ {MoraPagada:N2}";
        public string PenalidadPagadaFormateado => $"RD$ {PenalidadPagada:N2}";
        public string TotalPagadoFormateado => $"RD$ {TotalPagado:N2}";
        public string FechaPagoFormateada => FechaCierre?.ToString("dd/MM/yyyy HH:mm") ?? string.Empty;

        // Add nested DTO for updated loan state
        public class PrestamoEstadoDto
        {
            public int PrestamoId { get; set; }
            public string Estado { get; set; } = string.Empty;
            public DateTime? FechaCierre { get; set; }
            public decimal SaldoPendiente { get; set; }
            public int CuotasPendientes { get; set; }
            public int TotalCuotas { get; set; }
        }

        public PrestamoEstadoDto? PrestamoActualizado { get; set; }
    }

    public class SaldoCuotaDto
    {
        public int CuotaId { get; set; }
        public int NumeroCuota { get; set; }

        public decimal MontoCapitalOriginal { get; set; }
        public decimal MontoInteresOriginal { get; set; }
        public decimal MontoTotalOriginal { get; set; }

        public decimal SaldoCapital { get; set; }
        public decimal SaldoInteres { get; set; }
        public decimal SaldoMora { get; set; }

        public decimal MontoPagado { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public bool EstaVencida { get; set; }
        public int DiasMora { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public DateTime? FechaPago { get; set; }

        // Computed total remaining for this cuota
        public decimal SaldoTotal => SaldoCapital + SaldoInteres + SaldoMora;
        public string SaldoTotalFormateado => $"RD$ {SaldoTotal:N2}";
    }

    public class SaldosPrestamoDto
    {
        public int PrestamoId { get; set; }
        public string EstadoPrestamo { get; set; } = string.Empty;

        public string ProductoNombre { get; set; } = string.Empty;
        public string TipoPago { get; set; } = string.Empty;
        public decimal MontoAprobado { get; set; }
        public decimal TasaInteres { get; set; }

        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public string ClienteEmail { get; set; } = string.Empty;

        public decimal CapitalTotal { get; set; }
        public decimal InteresTotal { get; set; }

        public decimal SaldoCapitalPendiente { get; set; }
        public decimal SaldoInteresPendiente { get; set; }
        public decimal SaldoMoraPendiente { get; set; }

        public decimal TotalPagado { get; set; }
        public int TotalCuotas { get; set; }
        public int CuotasPagadas { get; set; }
        public int CuotasPendientes { get; set; }
        public int CuotasVencidas { get; set; }

        public int PorcentajePenalidad { get; set; }
        public List<SaldoCuotaDto> Cuotas { get; set; } = new();
        public DateTime FechaConsulta { get; set; } = DateTime.UtcNow;

        // Computed and formatted helpers
        public decimal SaldoTotalPendiente => SaldoCapitalPendiente + SaldoInteresPendiente + SaldoMoraPendiente;
        public string CapitalTotalFormateado => $"RD$ {CapitalTotal:N2}";
        public string SaldoCapitalPendienteFormateado => $"RD$ {SaldoCapitalPendiente:N2}";
        public string SaldoInteresPendienteFormateado => $"RD$ {SaldoInteresPendiente:N2}";
        public string SaldoMoraPendienteFormateado => $"RD$ {SaldoMoraPendiente:N2}";
        public string SaldoTotalPendienteFormateado => $"RD$ {SaldoTotalPendiente:N2}";
        public string TotalPagadoFormateado => $"RD$ {TotalPagado:N2}";
        public string PorcentajePagadoFormateado => TotalCuotas >0 ? $"{Math.Round((CuotasPagadas / (decimal)TotalCuotas) *100,2)}%" : "0%";
        public string PorcentajePenalidadFormateado => $"{PorcentajePenalidad}%";
        public string MontoPenalidadEstimadoFormateado => $"RD$ {Math.Round(SaldoTotalPendiente * (PorcentajePenalidad /100m),2):N2}";
        public string TotalPagoAnticipadoFormateado => $"RD$ {Math.Round(SaldoTotalPendiente + (SaldoTotalPendiente * (PorcentajePenalidad /100m)),2):N2}";
    }

    public static class TiposPago
    {
        public const string CUOTA = "CUOTA";
        public const string ABONO_CAPITAL = "ABONO_CAPITAL";
        public const string PAGO_ANTICIPADO = "PAGO_ANTICIPADO";
    }

    public class RegistroPagoDto
    {
        public int Id { get; set; }
        public int PrestamoId { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public int? AnalistaId { get; set; }
        public string? AnalistaNombre { get; set; }

        public string TipoPago { get; set; } = TiposPago.CUOTA;

        public decimal MontoRecibido { get; set; }
        public decimal MoraAplicada { get; set; }
        public decimal InteresAplicado { get; set; }
        public decimal CapitalAplicado { get; set; }
        public decimal PenalidadAplicada { get; set; }

        public string EstadoPrestamoAnterior { get; set; } = string.Empty;
        public string EstadoPrestamoNuevo { get; set; } = string.Empty;

        public DateTime FechaPago { get; set; }

        public string MetodoPago { get; set; } = "Efectivo";
        public string? Referencia { get; set; }
        public string? Comentarios { get; set; }
    }
}
