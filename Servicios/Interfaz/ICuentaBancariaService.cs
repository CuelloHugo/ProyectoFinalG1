// Application/Services/Interfaces/ICuentaBancariaService.cs
using Servicios.Dto;

namespace Application.Services.Interfaces
{
    public interface ICuentaBancariaService
    {
        Task<(bool success, string message, CuentaBancariaDto? cuenta)> AddAccountAsync(int userId, CreateCuentaBancariaDto model);
        Task<IEnumerable<CuentaBancariaDto>> GetAccountsByUserIdAsync(int userId);
        Task<(bool success, string message)> DeleteAccountAsync(int cuentaId);
        Task<bool> VerifyPinAsync(int cuentaId, string pin);
        Task<(bool success, string message, CuentaBancariaDto? cuenta)> AuthorizeAccountByPinAsync(string numeroCuenta, string pin);
        Task<(bool success, string message)> UpdateBalanceAsync(int cuentaId, decimal amount, string transactionType);
        Task<(bool success, string message)> DepositToCarteraVirtualAsync(DepositoDto model);
        Task<(bool success, string message)> DepositoDirectoAsync(int userId, decimal monto, string? descripcion = null);
    }
}
