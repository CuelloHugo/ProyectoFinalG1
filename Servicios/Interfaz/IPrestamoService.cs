// Application/Services/Interfaces/IPrestamoService.cs
using Datos;
using Servicios.Dto;

namespace Application.Services.Interfaces
{
    public interface IPrestamoService
    {
        Task<(bool success, string message, Prestamo? prestamo)> RequestLoanAsync(int userId, SolicitarPrestamoDto model);
        Task<(bool success, string message, Prestamo? prestamo)> AnalyzeLoanAsync(int analistaId, AprobarPrestamoDto model);
        Task<(bool success, string message)> DisburseLoanAsync(int prestamoId);
        Task<PrestamoDetalleDto?> GetLoanDetailsAsync(int prestamoId);
        Task<(bool success, string message)> PayLoanInstallmentAsync(int userId, int prestamoId, decimal amount);
        Task<IEnumerable<PrestamoDetalleDto>> GetLoansByUserIdAsync(int userId);
        Task<IEnumerable<PrestamoDetalleDto>> GetPendingLoansAsync();
        Task<IEnumerable<PrestamoResumenDto>> GetLoanProgressAsync();
        Task<HistorialPagosCuotasDto?> GetPagosResumenAsync(int userId, int prestamoId);
        Task<IEnumerable<PrestamoDetalleDto>> GetSolicitadosAsync();
        Task<IEnumerable<PrestamoDetalleDto>> GetAprobadosAsync();
        Task<IEnumerable<PrestamoDetalleDto>> GetActivosAsync();
        Task<IEnumerable<PrestamoDetalleDto>> GetRechazadosAsync();
        Task<IEnumerable<PrestamoDetalleDto>> GetSaldadosAsync();
    }
}