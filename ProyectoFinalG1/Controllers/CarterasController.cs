using Application.Services.Interfaces;
using Datos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servicios.Dto;
using System.Security.Claims;

namespace ProyectoFinalG1.Controllers
{
  [Authorize]
    [Route("api/carteras")]
    [ApiController]
    public class CarterasController : ControllerBase
  {
      private readonly ICarteraVirtualService _carteraService;
        private readonly ICuentaBancariaService _cuentaBancariaService;
    private readonly ITransferenciaService _transferenciaService;
        private readonly IPrestamoService _prestamoService;
        private readonly ApplicationDbContext _context;

        public CarterasController(
            ICarteraVirtualService carteraService,
      ICuentaBancariaService cuentaBancariaService,
          ITransferenciaService transferenciaService,
 IPrestamoService prestamoService,
            ApplicationDbContext context)
   {
            _carteraService = carteraService;
     _cuentaBancariaService = cuentaBancariaService;
     _transferenciaService = transferenciaService;
 _prestamoService = prestamoService;
    _context = context;
        }

  private int GetUserIdFromToken() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        // ═══════════════════════════════════════════════════════════════════════
  // CARTERA VIRTUAL
        // ═══════════════════════════════════════════════════════════════════════

      /// <summary>
        /// Crea una cartera virtual para el usuario autenticado
      /// POST /api/carteras/crear
        /// </summary>
        [HttpPost("crear")]
    [Authorize(Roles = "SuperAdmin, Cliente, Analista")]
public async Task<IActionResult> CrearMiCartera()
      {
       var userId = GetUserIdFromToken();
   if (userId == 0)
       return Unauthorized(new { success = false, message = "Usuario no autenticado." });

      var carteraExistente = await _context.CarterasVirtuales
          .FirstOrDefaultAsync(c => c.UsuarioId == userId);

     if (carteraExistente != null)
    return Ok(new { success = true, message = "Ya tienes una cartera virtual.", cartera = MapCartera(carteraExistente) });

            var nuevaCartera = new CarteraVirtual
            {
    UsuarioId = userId,
             NumeroCarteraVirtual = $"CV-{userId:D6}-{DateTime.UtcNow:yyyyMMddHHmm}",
         Saldo = 0m,
        FechaActualizacion = DateTime.UtcNow
            };

    _context.CarterasVirtuales.Add(nuevaCartera);
            await _context.SaveChangesAsync();

  return Ok(new { success = true, message = "Cartera virtual creada exitosamente.", cartera = MapCartera(nuevaCartera) });
  }

   /// <summary>
        /// Obtiene la cartera virtual del usuario autenticado
        /// GET /api/carteras/mi-cartera
        /// </summary>
        [HttpGet("mi-cartera")]
 [Authorize(Roles = "SuperAdmin, Cliente, Analista")]
      public async Task<IActionResult> GetMiCartera()
 {
   var userId = GetUserIdFromToken();
 if (userId == 0)
     return Unauthorized(new { success = false, message = "Usuario no autenticado." });

var cartera = await _context.CarterasVirtuales
       .Include(c => c.Usuario)
  .FirstOrDefaultAsync(c => c.UsuarioId == userId);

            if (cartera == null)
       return NotFound(new { success = false, message = "No tienes una cartera virtual.", tieneCartera = false });

  return Ok(new
            {
        success = true,
   tieneCartera = true,
            cartera = new
      {
      id = cartera.Id,
           numero = cartera.NumeroCarteraVirtual,
                 saldo = cartera.Saldo,
 saldoFormateado = $"RD$ {cartera.Saldo:N2}",
  fechaActualizacion = cartera.FechaActualizacion,
            propietario = cartera.Usuario?.Email
    }
            });
        }

  /// <summary>
    /// Obtiene el balance de la cartera virtual
        /// GET /api/carteras/balance
        /// </summary>
        [HttpGet("balance")]
        [Authorize(Roles = "Cliente, SuperAdmin")]
    public async Task<IActionResult> GetBalance()
        {
        var userId = GetUserIdFromToken();
            if (userId == 0)
  return Unauthorized(new { message = "Usuario no autenticado." });

            var cartera = await _carteraService.GetBalanceByUserIdAsync(userId);
   if (cartera == null)
     return NotFound(new { success = false, message = "Cartera no encontrada.", tieneCartera = false });

     return Ok(new
      {
   success = true,
       id = cartera.Id,
 carteraId = cartera.Id,
                numeroCartera = cartera.NumeroCarteraVirtual,
                saldo = cartera.Saldo,
       saldoFormateado = $"RD$ {cartera.Saldo:N2}",
    tieneCartera = true
            });
        }

/// <summary>
    /// Obtiene el resumen financiero del usuario
        /// GET /api/carteras/resumen
  /// </summary>
        [HttpGet("resumen")]
        [Authorize(Roles = "Cliente, SuperAdmin")]
    public async Task<IActionResult> GetResumenFinanciero()
        {
  var userId = GetUserIdFromToken();
            if (userId == 0)
     return Unauthorized(new { message = "Usuario no autenticado." });

    var cartera = await _carteraService.GetBalanceByUserIdAsync(userId);
            var prestamos = await _prestamoService.GetLoansByUserIdAsync(userId);
            var prestamosActivos = prestamos.Where(p => p.Estado == "Activo").ToList();

 decimal tasaPromedio = prestamosActivos.Any() ? prestamosActivos.Average(p => p.TasaInteresAplicada) : 0;
   var todasCuotas = prestamosActivos.SelectMany(p => p.PlanPagos ?? p.Cuotas ?? []).ToList();
        int cuotasPendientes = todasCuotas.Count(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora");

          var proximaCuota = todasCuotas
       .Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora")
 .OrderBy(c => c.FechaVencimiento)
     .FirstOrDefault();

       decimal totalDeuda = todasCuotas
        .Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora")
        .Sum(c => c.MontoTotal - c.MontoPagado);

decimal totalPagado = todasCuotas.Sum(c => c.MontoPagado);

            return Ok(new
   {
           success = true,
           saldoDisponible = cartera?.Saldo ?? 0,
       saldoDisponibleFormateado = $"RD$ {cartera?.Saldo ?? 0:N2}",
      numeroCartera = cartera?.NumeroCarteraVirtual,
         prestamosActivos = prestamosActivos.Count,
      cuotasPendientes,
        tasaPromedio = Math.Round(tasaPromedio, 2),
      tasaPromedioFormateada = FormatearTasa(tasaPromedio),
              proximoPago = proximaCuota != null ? new
  {
         fecha = proximaCuota.FechaVencimiento,
                    fechaFormateada = proximaCuota.FechaVencimiento.ToString("dd/MM/yyyy"),
               monto = proximaCuota.MontoTotal - proximaCuota.MontoPagado,
              montoFormateado = $"RD$ {proximaCuota.MontoTotal - proximaCuota.MontoPagado:N2}"
        } : null,
          totalDeuda,
           totalDeudaFormateado = $"RD$ {totalDeuda:N2}",
        totalPagado,
  totalPagadoFormateado = $"RD$ {totalPagado:N2}"
         });
   }

 // ═══════════════════════════════════════════════════════════════════════
        // CUENTAS BANCARIAS
        // ═══════════════════════════════════════════════════════════════════════

   [HttpPost("cuentas")]
    [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> AddAccount([FromBody] CreateCuentaBancariaDto model)
        {
       var (success, message, cuenta) = await _cuentaBancariaService.AddAccountAsync(GetUserIdFromToken(), model);
            return success ? Created("", new { success, message, cuenta }) : BadRequest(new { success, message });
        }

     [HttpGet("cuentas")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> GetAccounts()
{
            var accounts = await _cuentaBancariaService.GetAccountsByUserIdAsync(GetUserIdFromToken());
    return Ok(new { success = true, cuentas = accounts });
  }

        [HttpDelete("cuentas/{cuentaId}")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> DeleteAccount(int cuentaId)
        {
            var (success, message) = await _cuentaBancariaService.DeleteAccountAsync(cuentaId);
            return success ? Ok(new { success, message }) : BadRequest(new { success, message });
        }

        [HttpPost("cuentas/auth")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> AuthorizeAccount([FromBody] CuentaAuthDto authModel)
        {
      if (string.IsNullOrEmpty(authModel.NumeroCuenta) || string.IsNullOrEmpty(authModel.Pin))
       return BadRequest(new { success = false, message = "Número de cuenta y PIN son requeridos." });

            var (success, message, cuenta) = await _cuentaBancariaService.AuthorizeAccountByPinAsync(authModel.NumeroCuenta, authModel.Pin);
  return success ? Ok(new { success, message, cuenta }) : Unauthorized(new { success, message });
        }

        [HttpPost("cuentas/{cuentaId}/saldo")]
   [Authorize(Roles = "Cliente")]
     public async Task<IActionResult> UpdateAccountBalance(int cuentaId, [FromBody] UpdateBalanceDto model)
        {
  if (model.Amount == 0)
 return BadRequest(new { success = false, message = "El monto debe ser diferente de cero." });

      var (success, message) = await _cuentaBancariaService.UpdateBalanceAsync(cuentaId, model.Amount, model.TransactionType ?? "Ajuste");
     return success ? Ok(new { success, message }) : BadRequest(new { success, message });
        }

        // ═══════════════════════════════════════════════════════════════════════
        // OPERACIONES FINANCIERAS
   // ═══════════════════════════════════════════════════════════════════════

      [HttpPost("transferir")]
      [Authorize(Roles = "Cliente")]
      public async Task<IActionResult> Transferir([FromBody] CreateTransferenciaDto model)
 {
            if (model.CuentaBancariaOrigenId.HasValue)
          {
                if (string.IsNullOrEmpty(model.PinOrigen))
           return BadRequest(new { success = false, message = "El PIN es obligatorio." });

  if (!await _cuentaBancariaService.VerifyPinAsync(model.CuentaBancariaOrigenId.Value, model.PinOrigen))
            return Unauthorized(new { success = false, message = "PIN incorrecto." });
            }

            var (success, message, transferencia) = await _transferenciaService.ExecuteTransactionAsync(model);
    return success
     ? Ok(new { success, message, transferenciaId = transferencia?.Id, monto = transferencia?.Monto })
      : BadRequest(new { success, message });
  }

        [HttpPost("retirar")]
        [Authorize(Roles = "Cliente")]
   public async Task<IActionResult> Retirar([FromBody] RetiroDto model)
{
         if (model.Monto <= 0)
      return BadRequest(new { success = false, message = "El monto debe ser positivo." });

      var (success, message) = await _carteraService.WithdrawFundsAsync(GetUserIdFromToken(), model);
     return success ? Ok(new { success, message }) : BadRequest(new { success, message });
 }

        /// <summary>
  /// Depósito desde cuenta bancaria a cartera virtual (simulado)
        /// POST /api/carteras/depositar
        /// </summary>
        [HttpPost("depositar")]
        [Authorize(Roles = "Cliente")]
 public async Task<IActionResult> Depositar([FromBody] DepositoDto model)
        {
     if (model.Monto <= 0)
         return BadRequest(new { success = false, message = "El monto debe ser positivo." });

   var (success, message) = await _cuentaBancariaService.DepositToCarteraVirtualAsync(model);
  return success ? Ok(new { success, message }) : BadRequest(new { success, message });
 }

        /// <summary>
        /// Depósito directo a cartera virtual (sin cuenta bancaria)
     /// POST /api/carteras/deposito-directo
  /// </summary>
     [HttpPost("deposito-directo")]
        [Authorize(Roles = "Cliente, SuperAdmin")]
        public async Task<IActionResult> DepositoDirecto([FromBody] DepositoDirectoDto model)
        {
     if (model.Monto <= 0)
 return BadRequest(new { success = false, message = "El monto debe ser mayor a cero." });

            var userId = GetUserIdFromToken();
         var (success, message) = await _cuentaBancariaService.DepositoDirectoAsync(userId, model.Monto, model.Descripcion);

            if (!success)
            return BadRequest(new { success, message });

          var cartera = await _context.CarterasVirtuales.FirstOrDefaultAsync(c => c.UsuarioId == userId);

            return Ok(new
            {
       success,
  message,
    nuevoSaldo = cartera?.Saldo ?? 0,
         nuevoSaldoFormateado = $"RD$ {cartera?.Saldo ?? 0:N2}"
       });
        }

        // ═══════════════════════════════════════════════════════════════════════
        // HELPERS
// ═══════════════════════════════════════════════════════════════════════

        private static object MapCartera(CarteraVirtual c) => new
        {
 id = c.Id,
            numero = c.NumeroCarteraVirtual,
   saldo = c.Saldo,
  saldoFormateado = $"RD$ {c.Saldo:N2}"
        };

        private static string FormatearTasa(decimal tasa)
        {
    if (tasa == Math.Truncate(tasa)) return $"{tasa:N0}%";
            if (tasa * 10 == Math.Truncate(tasa * 10)) return $"{tasa:N1}%";
            return $"{tasa:N2}%";
        }
    }

    /// <summary>
    /// DTO para depósito directo sin cuenta bancaria
    /// </summary>
    public class DepositoDirectoDto
    {
        public decimal Monto { get; set; }
        public string? Descripcion { get; set; }
    }
}
