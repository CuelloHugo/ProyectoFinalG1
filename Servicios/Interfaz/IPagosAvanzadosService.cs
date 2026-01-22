using Servicios.Dto;

namespace Servicios.Interfaz
{
    /// <summary>
 /// Servicio para operaciones avanzadas de pago:
 /// - Abono a capital
    /// - Pago anticipado completo
    /// - Consulta de saldos
    /// </summary>
  public interface IPagosAvanzadosService
{
        // =======================================================================
        // CONSULTAS
        // =======================================================================

    /// <summary>
        /// Obtiene los saldos detallados de un prestamo.
   /// Para visualizacion del analista.
      /// </summary>
        Task<SaldosPrestamoDto?> ObtenerSaldosPrestamoAsync(int prestamoId);

        /// <summary>
        /// Calcula el monto total para un pago anticipado (sin ejecutar).
      /// Incluye capital, intereses, mora y penalidad.
        /// </summary>
        Task<CalculoPagoAnticipadoDto?> CalcularPagoAnticipadoAsync(int prestamoId);

        // =======================================================================
        // OPERACIONES (Solo Analistas)
        // =======================================================================

        /// <summary>
      /// Registra un abono a capital.
        /// Orden de aplicacion: 1) Mora 2) Interes 3) Capital
        /// </summary>
  Task<(bool success, string message, AbonoCapitalResultadoDto? resultado)> 
     RegistrarAbonoCapitalAsync(int analistaId, AbonoCapitalDto dto);

        /// <summary>
        /// Ejecuta un pago anticipado completo.
        /// Marca todas las cuotas como pagadas y el prestamo como cancelado.
        /// </summary>
  Task<(bool success, string message, PagoAnticipadoResultadoDto? resultado)> 
            EjecutarPagoAnticipadoAsync(int analistaId, PagoAnticipadoDto dto);
}
}
