// Application/Services/Implementations/CuentaBancariaService.cs
using Application.Services.Interfaces;
using Datos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Servicios.Dto;

namespace Servicios.Implementacion
{
    public class CuentaBancariaService(ApplicationDbContext context, IPasswordHasher<CuentaBancaria> passwordHasher) : ICuentaBancariaService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IPasswordHasher<CuentaBancaria> _passwordHasher = passwordHasher;

     public async Task<(bool success, string message, CuentaBancariaDto? cuenta)> AddAccountAsync(int userId, CreateCuentaBancariaDto model)
        {
   var passwordHash = _passwordHasher.HashPassword(new CuentaBancaria(), model.ClaveSimulada);

            var newCuenta = new CuentaBancaria
            {
                UsuarioId = userId,
      NumeroCuenta = model.NumeroCuenta,
      NombreBanco = model.NombreBanco,
           PasswordHash = passwordHash,
       Saldo = 10000.00m // Saldo inicial simulado
            };

     _context.CuentasBancarias.Add(newCuenta);
       await _context.SaveChangesAsync();

            return (true, "Cuenta registrada.", new CuentaBancariaDto
  {
 Id = newCuenta.Id,
         NumeroCuenta = newCuenta.NumeroCuenta,
            NombreBanco = newCuenta.NombreBanco,
Saldo = newCuenta.Saldo,
     UsuarioId = newCuenta.UsuarioId
     });
     }

        public async Task<IEnumerable<CuentaBancariaDto>> GetAccountsByUserIdAsync(int userId)
 {
      return await _context.CuentasBancarias
     .Where(c => c.UsuarioId == userId)
                .AsNoTracking()
          .Select(c => new CuentaBancariaDto
                {
           Id = c.Id,
NumeroCuenta = c.NumeroCuenta,
  NombreBanco = c.NombreBanco,
              Saldo = c.Saldo,
       UsuarioId = c.UsuarioId
          })
             .ToListAsync();
        }

        public async Task<(bool success, string message)> DeleteAccountAsync(int cuentaId)
    {
          var cuenta = await _context.CuentasBancarias.FindAsync(cuentaId);
      if (cuenta == null) return (false, "Cuenta no encontrada.");

            if (cuenta.Saldo != 0m) return (false, "No se puede eliminar, el saldo debe ser cero.");

        _context.CuentasBancarias.Remove(cuenta);
  await _context.SaveChangesAsync();
 return (true, "Cuenta eliminada.");
  }

        public async Task<bool> VerifyPinAsync(int cuentaId, string pin)
        {
    var cuenta = await _context.CuentasBancarias.FindAsync(cuentaId);
    if (cuenta == null) return false;

            var result = _passwordHasher.VerifyHashedPassword(cuenta, cuenta.PasswordHash, pin);
        return result == PasswordVerificationResult.Success;
     }

 public async Task<(bool success, string message, CuentaBancariaDto? cuenta)> AuthorizeAccountByPinAsync(string numeroCuenta, string pin)
        {
       var cuenta = await _context.CuentasBancarias
        .FirstOrDefaultAsync(c => c.NumeroCuenta == numeroCuenta);

      if (cuenta == null)
    return (false, "Número de cuenta o PIN/Clave inválido.", null);

   var result = _passwordHasher.VerifyHashedPassword(cuenta, cuenta.PasswordHash, pin);

    if (result == PasswordVerificationResult.Success)
            {
              return (true, "Autorización exitosa.", new CuentaBancariaDto
       {
     Id = cuenta.Id,
      NumeroCuenta = cuenta.NumeroCuenta,
  NombreBanco = cuenta.NombreBanco,
    Saldo = cuenta.Saldo,
      UsuarioId = cuenta.UsuarioId
         });
         }

    return (false, "Número de cuenta o PIN/Clave inválido.", null);
        }

        public async Task<(bool success, string message)> UpdateBalanceAsync(int cuentaId, decimal amount, string transactionType)
      {
          var cuenta = await _context.CuentasBancarias.FindAsync(cuentaId);
        if (cuenta == null) return (false, "Cuenta no encontrada.");

  if (amount < 0 && cuenta.Saldo + amount < 0)
              return (false, $"Saldo insuficiente para {transactionType.ToLower()}. Saldo actual: {cuenta.Saldo:C}.");

  try
         {
        cuenta.Saldo += amount;
       _context.CuentasBancarias.Update(cuenta);
       await _context.SaveChangesAsync();
    return (true, $"Saldo actualizado. Nuevo saldo: {cuenta.Saldo:C}.");
            }
            catch (Exception ex)
      {
     return (false, $"Error al actualizar saldo: {ex.Message}");
     }
        }

        /// <summary>
        /// Depósito desde cuenta bancaria a cartera virtual
        /// MODO: Simulado - No valida saldo de cuenta bancaria real
      /// </summary>
      public async Task<(bool success, string message)> DepositToCarteraVirtualAsync(DepositoDto model)
        {
            if (model.Monto <= 0)
       return (false, "El monto del depósito debe ser positivo.");

       // Buscar cuenta bancaria origen (solo para verificar PIN)
    var cuentaOrigen = await _context.CuentasBancarias
                .FirstOrDefaultAsync(c => c.NumeroCuenta == model.NumeroCuentaOrigen);

         if (cuentaOrigen == null)
             return (false, "La cuenta bancaria de origen no existe.");

     // Verificar PIN
  var pinResult = _passwordHasher.VerifyHashedPassword(cuentaOrigen, cuentaOrigen.PasswordHash, model.Pin);
    if (pinResult != PasswordVerificationResult.Success)
     return (false, "PIN o clave de la cuenta bancaria incorrecto.");

            // Buscar cartera destino
            var carteraDestino = await _context.CarterasVirtuales
   .FirstOrDefaultAsync(c => c.NumeroCarteraVirtual == model.NumeroCarteraDestino);

            if (carteraDestino == null)
           return (false, "No se encontró la cartera virtual de destino.");

            // ═══════════════════════════════════════════════════════════════════════
    // DEPÓSITO SIMULADO: Acredita fondos a la cartera virtual
 // SIN descontar de la cuenta bancaria (es un depósito simulado/demo)
          // ═══════════════════════════════════════════════════════════════════════
   carteraDestino.Saldo += model.Monto;
    carteraDestino.FechaActualizacion = DateTime.UtcNow;

  // Registrar la transferencia
            var transferencia = new Transferencia
      {
  Monto = model.Monto,
          Descripcion = model.Descripcion ?? $"Depósito simulado a cartera {carteraDestino.NumeroCarteraVirtual}",
                Fecha = DateTime.UtcNow,
                CuentaBancariaOrigenId = cuentaOrigen.Id,
                CarteraVirtualDestinoId = carteraDestino.Id
        };

            _context.Transferencias.Add(transferencia);
    await _context.SaveChangesAsync();

      return (true, $"Depósito exitoso: RD$ {model.Monto:N2} acreditados a tu cartera virtual.");
  }

/// <summary>
  /// Depósito directo a la cartera virtual SIN cuenta bancaria
      /// MODO: Completamente simulado para desarrollo/demo
        /// </summary>
        public async Task<(bool success, string message)> DepositoDirectoAsync(int userId, decimal monto, string? descripcion = null)
        {
       if (monto <= 0)
    return (false, "El monto debe ser mayor a cero.");

            var cartera = await _context.CarterasVirtuales
             .FirstOrDefaultAsync(c => c.UsuarioId == userId);

            if (cartera == null)
 return (false, "No tienes una cartera virtual. Primero debes crearla.");

   // Acreditar fondos directamente
            cartera.Saldo += monto;
         cartera.FechaActualizacion = DateTime.UtcNow;

            // Registrar la transferencia como depósito externo
            var transferencia = new Transferencia
            {
 Monto = monto,
       Descripcion = descripcion ?? $"Depósito directo a cartera",
        Fecha = DateTime.UtcNow,
      CarteraVirtualDestinoId = cartera.Id
         // Sin origen - es un depósito externo/simulado
      };

_context.Transferencias.Add(transferencia);
   await _context.SaveChangesAsync();

     return (true, $"Depósito exitoso: RD$ {monto:N2} acreditados. Nuevo saldo: RD$ {cartera.Saldo:N2}");
        }
    }
}
