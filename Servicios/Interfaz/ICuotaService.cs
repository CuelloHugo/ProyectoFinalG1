using Datos;
using Servicios.Dto;
using Servicios.Implementacion;

namespace Application.Services.Interfaces
{
    public interface ICuotaService
    {
        Task<(bool success, string message)> GeneratePaymentPlanAsync(Prestamo prestamo);
        Task<(bool success, string message)> ProcessPaymentAsync(PagarCuotaDto model);
        Task<(int updatedCount, string message)> UpdateMoraStatusAsync();

        // ═══════════════════════════════════════════════════════════════
        // CÁLCULO DE MORA POR TIPO DE PRÉSTAMO
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Actualiza la mora de todas las cuotas de un préstamo.
        /// El cálculo varía según el tipo de préstamo:
        /// - DIARIO: Mora por cada día de atraso (5% × días)
        /// - SEMANAL: Mora por cada 7 días de atraso (5% × semanas)
        /// - QUINCENAL: Mora por cada 15 días de atraso (5% × quincenas)
        /// - MENSUAL: Mora por cada 30 días de atraso (5% × meses)
        /// </summary>
        Task<(int cuotasActualizadas, decimal totalMora, string message)> ActualizarMoraPrestamoAsync(int prestamoId);

        /// <summary>
        /// Obtiene el detalle completo de mora del préstamo con cálculos por tipo.
        /// Retorna información detallada de períodos en mora según el tipo de préstamo.
        /// </summary>
        Task<MoraPrestamoResultado?> GetDetalleMoraPrestamoAsync(int prestamoId);

        // ═══════════════════════════════════════════════════════════════
        // FLUJO DE PAGO POR ANALISTA
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Procesa pago de cuota ejecutado por un Analista.
        /// El dinero va directamente al SuperAdmin.
        /// </summary>
        Task<(bool success, string message, PagoRegistradoDto? pago)> ProcesarPagoPorAnalistaAsync(
            int analistaId,
            int prestamoId,
            PagarCuotaAnalistaDto model);

        /// <summary>
        /// Genera un recibo de pago con el desglose correcto.
        /// 
        /// REGLA OBLIGATORIA:
        /// totalPagado = abonoCapital + abonoInteres + montoMora
        /// 
        /// DISTRIBUCIÓN DEL PAGO (en orden):
        /// 1. Mora (si aplica)
        /// 2. Interés
        /// 3. Capital
        /// </summary>
        Task<ReciboPagoDto?> GenerarReciboAsync(int cuotaId);

        /// <summary>
        /// Procesa un pago y genera el recibo con desglose correcto.
        /// El total pagado siempre = suma exacta de los conceptos.
        /// </summary>
        Task<(bool success, string message, ReciboPagoDto? recibo)> ProcesarPagoConReciboAsync(
            int analistaId, int prestamoId, PagarCuotaAnalistaDto model);

        // ═══════════════════════════════════════════════════════════════
        // ABONO A CAPITAL Y PAGO ANTICIPADO
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Procesa un abono a capital.
        /// El abono se aplica en orden: Mora → Interés → Capital
        /// Reduce el saldo pendiente del préstamo.
        /// </summary>
        Task<(bool success, string message, AbonoCapitalResultadoDto? resultado)> ProcesarAbonoCapitalAsync(
            int analistaId, AbonoCapitalDto model);

        /// <summary>
        /// Calcula el monto total para pago anticipado (sin ejecutar).
        /// Incluye: Capital + Interés + Mora + Penalidad
        /// </summary>
        Task<(bool success, string message, CalculoPagoAnticipadoDto? calculo)> CalcularPagoAnticipadoAsync(int prestamoId);

        /// <summary>
        /// Ejecuta el pago anticipado completo del préstamo.
        /// Aplica la penalidad y cierra todas las cuotas pendientes.
        /// </summary>
        Task<(bool success, string message, PagoAnticipadoResultadoDto? resultado)> ProcesarPagoAnticipadoAsync(
            int analistaId, PagoAnticipadoDto model);

        /// <summary>
        /// Obtiene el saldo detallado de todas las cuotas de un préstamo.
        /// Incluye saldo de capital, interés y mora por cada cuota.
        /// </summary>
        Task<SaldosPrestamoDto?> GetSaldosPrestamoAsync(int prestamoId);

        // ═══════════════════════════════════════════════════════════════
        // CONSULTAS DE HISTORIAL Y RESUMEN
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Obtiene historial completo de cuotas de un préstamo con mora calculada
        /// </summary>
        Task<HistorialCuotasDto?> GetHistorialCuotasAsync(int prestamoId);

        /// <summary>
        /// Obtiene resumen de cuotas para el cliente (solo visualización)
        /// </summary>
        Task<ResumenCuotasClienteDto?> GetResumenParaClienteAsync(int clienteId, int prestamoId);

        /// <summary>
        /// Obtiene historial global de pagos recibidos (SuperAdmin)
        /// </summary>
        Task<HistorialPagosSuperAdminDto> GetHistorialPagosSuperAdminAsync();

        /// <summary>
        /// Obtiene el resumen de cuotas de un préstamo con mora actualizada
        /// </summary>
        Task<CuotasResumenDto?> GetResumenCuotasAsync(int prestamoId);
    }
}
