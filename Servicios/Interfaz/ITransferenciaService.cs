// Application/Services/Interfaces/ITransferenciaService.cs
using Datos;
using Servicios.Dto;

namespace Application.Services.Interfaces
{
    public interface ITransferenciaService
    {
        Task<(bool success, string message, Transferencia? transferencia)> ExecuteTransactionAsync(CreateTransferenciaDto model);
        Task<IEnumerable<TransferenciaDto>> GetTransferHistoryByUserIdAsync(int userId);
        Task<FondoGlobalDto> GetFondoGlobalStatusAsync();
        Task<IEnumerable<TransferenciaDto>> FilterByTypeAsync(int userId, string tipoOperacion);
    }
}
