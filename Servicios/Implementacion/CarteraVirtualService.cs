// Application/Services/Implementations/CarteraVirtualService.cs
using Application.Services.Interfaces;
using Datos;
using Microsoft.EntityFrameworkCore;
using Servicios.Dto;

namespace Servicios.Implementacion
{
    public class CarteraVirtualService(
        ApplicationDbContext context,
        ITransferenciaService transferenciaService,
     ICuentaBancariaService cuentaBancariaService) : ICarteraVirtualService
    {
        private readonly ApplicationDbContext _context = context;
   private readonly ITransferenciaService _transferenciaService = transferenciaService;
        private readonly ICuentaBancariaService _cuentaBancariaService = cuentaBancariaService;

        public async Task<(bool success, string message, CarteraVirtual? cartera)> CreateCarteraForUserAsync(int userId)
        {
            if (await _context.CarterasVirtuales.AnyAsync(c => c.UsuarioId == userId))
                return (false, "El usuario ya tiene una cartera virtual.", null);

            var nuevaCartera = new CarteraVirtual
            {
                UsuarioId = userId,
                NumeroCarteraVirtual = $"CV-{DateTime.UtcNow.Year}-{userId:D5}",
                Saldo = 0.00m,
                FechaActualizacion = DateTime.UtcNow
            };

            _context.CarterasVirtuales.Add(nuevaCartera);
   await _context.SaveChangesAsync();

            return (true, "Cartera creada.", nuevaCartera);
        }

   public async Task<CarteraVirtualDto?> GetBalanceByUserIdAsync(int userId)
  {
            var cartera = await _context.CarterasVirtuales
       .AsNoTracking()
      .FirstOrDefaultAsync(c => c.UsuarioId == userId);

      if (cartera == null) return null;

        return new CarteraVirtualDto
      {
      Id = cartera.Id,
                Saldo = cartera.Saldo,
      NumeroCarteraVirtual = cartera.NumeroCarteraVirtual,
  };
        }

   public async Task<(bool success, string message)> UpdateBalanceAsync(int carteraId, decimal amount, bool isDeposit)
        {
      var cartera = await _context.CarterasVirtuales.FindAsync(carteraId);

         if (cartera == null) return (false, $"Cartera Virtual ID {carteraId} no encontrada.");

 if (!isDeposit && cartera.Saldo + (isDeposit ? amount : -amount) < 0)
    return (false, "Saldo insuficiente en la Cartera Virtual.");

    cartera.Saldo += isDeposit ? amount : -amount;
    cartera.FechaActualizacion = DateTime.UtcNow;

            _context.Entry(cartera).State = EntityState.Modified;

            return (true, "Balance actualizado en memoria.");
    }

        public async Task<(bool success, string message)> WithdrawFundsAsync(int userId, RetiroDto model)
        {
            if (model.Monto <= 0)
       return (false, "El monto de retiro debe ser positivo.");

      var carteraOrigen = await _context.CarterasVirtuales
          .FirstOrDefaultAsync(c => c.UsuarioId == userId);

            if (carteraOrigen == null)
     return (false, "El usuario no tiene una Cartera Virtual.");

            var cuentaDestino = await _context.CuentasBancarias
   .FirstOrDefaultAsync(c => c.NumeroCuenta == model.NumeroCuentaDestino);

          if (cuentaDestino == null)
      return (false, "No se encontró la cuenta bancaria de destino.");

            var transferenciaModel = new CreateTransferenciaDto
 {
        Monto = model.Monto,
   Descripcion = model.Descripcion ?? $"Retiro a cuenta {cuentaDestino.NumeroCuenta}",
CarteraVirtualOrigenId = carteraOrigen.Id,
      CuentaBancariaDestinoId = cuentaDestino.Id
    };

            var (success, message, _) = await _transferenciaService.ExecuteTransactionAsync(transferenciaModel);

    return (success, message);
        }
    }
}
