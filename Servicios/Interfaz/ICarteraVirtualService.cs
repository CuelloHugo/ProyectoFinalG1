// Application/Services/Interfaces/ICarteraVirtualService.cs
using Datos;
using Servicios.Dto;

namespace Application.Services.Interfaces
{
  public interface ICarteraVirtualService
    {
      Task<(bool success, string message, CarteraVirtual? cartera)> CreateCarteraForUserAsync(int userId);
        Task<CarteraVirtualDto?> GetBalanceByUserIdAsync(int userId);
   Task<(bool success, string message)> WithdrawFundsAsync(int userId, RetiroDto retiroModel);
        Task<(bool success, string message)> UpdateBalanceAsync(int carteraId, decimal amount, bool isDeposit);
    }
}
