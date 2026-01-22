using Application.Services.Interfaces;
using Datos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servicios.Dto;
using System.Security.Claims;

[Authorize]
[Route("api/transferencias")]
[ApiController]
public class TransferenciasController : ControllerBase
{
    private readonly ITransferenciaService _transferenciaService;
    private readonly ApplicationDbContext _context;
    private const int FONDO_GLOBAL_ID = 1;

    public TransferenciasController(ITransferenciaService transferenciaService, ApplicationDbContext context)
    {
        _transferenciaService = transferenciaService;
        _context = context;
    }

    private int GetUserIdFromToken()
    {
 var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        return claim != null ? int.Parse(claim.Value) : 0;
    }

    // ═══════════════════════════════════════════════════════════════════════
// 1️⃣ Ejecutar una transferencia (Cliente)
    // ═══════════════════════════════════════════════════════════════════════
    [HttpPost]
    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> ExecuteTransaction([FromBody] CreateTransferenciaDto model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

  var (success, message, transferencia) = await _transferenciaService.ExecuteTransactionAsync(model);

        if (!success)
   return BadRequest(new { success = false, message });

   return Ok(new
        {
            success = true,
 message,
     transferenciaId = transferencia?.Id,
            transferencia?.Monto,
       transferencia?.Fecha
        });
    }

    // ═══════════════════════════════════════════════════════════════════════
    // 2️⃣ Historial de transferencias del usuario autenticado
    // ═══════════════════════════════════════════════════════════════════════
    [HttpGet("historial")]
    [Authorize(Roles = "Cliente, SuperAdmin")]
    public async Task<IActionResult> GetTransferHistory()
    {
        var userId = GetUserIdFromToken();
        if (userId == 0)
        return Unauthorized(new { message = "No se pudo identificar al usuario." });

     var historial = await _transferenciaService.GetTransferHistoryByUserIdAsync(userId);
        return Ok(historial);
    }

    // ═══════════════════════════════════════════════════════════════════════
 // 3️⃣ Estado del Fondo Global (Solo SuperAdmin)
    // ═══════════════════════════════════════════════════════════════════════
    [HttpGet("fondoglobal/status")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> GetFondoGlobalStatus()
    {
        var status = await _transferenciaService.GetFondoGlobalStatusAsync();
        return Ok(status);
    }

    // ═══════════════════════════════════════════════════════════════════════
    // 4️⃣ Filtrar por tipo de operación
    // ═══════════════════════════════════════════════════════════════════════
    [HttpGet("filtrar")]
    [Authorize(Roles = "Cliente, SuperAdmin")]
    public async Task<IActionResult> FilterByType([FromQuery] string tipoOperacion)
    {
  var userId = GetUserIdFromToken();
        if (userId == 0)
      return Unauthorized(new { message = "No se pudo identificar al usuario." });

        var transferencias = await _transferenciaService.FilterByTypeAsync(userId, tipoOperacion);
        return Ok(transferencias);
    }

    // ═══════════════════════════════════════════════════════════════════════
    // 5️⃣ Historial solo de pagos de préstamo
    // ═══════════════════════════════════════════════════════════════════════
    [HttpGet("pagos")]
    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> GetPagosPrestamo()
    {
        var userId = GetUserIdFromToken();
        if (userId == 0)
 return Unauthorized(new { message = "No se pudo identificar al usuario." });

        var transferencias = await _transferenciaService.FilterByTypeAsync(userId, "pago");

        if (!transferencias.Any())
            return Ok(new { message = "No se encontraron pagos aún." });

    return Ok(transferencias);
    }

    // ═══════════════════════════════════════════════════════════════════════
    // 6️⃣ TRANSFERIR DEL FONDO GLOBAL A MI CARTERA (SuperAdmin)
    // POST /api/transferencias/fondo-global/transferir-a-mi-cartera
    // ═══════════════════════════════════════════════════════════════════════
    [HttpPost("fondo-global/transferir-a-mi-cartera")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> TransferirFondoGlobalAMiCartera([FromBody] TransferirFondoGlobalDto model)
    {
   if (!ModelState.IsValid)
  return BadRequest(ModelState);

    var userId = GetUserIdFromToken();

        // Verificar/Crear cartera del SuperAdmin
  var miCartera = await _context.CarterasVirtuales
            .Include(c => c.Usuario)
        .FirstOrDefaultAsync(c => c.UsuarioId == userId);

        if (miCartera == null)
        {
            // Crear cartera automáticamente para el SuperAdmin
        var numeroCartera = $"CV-{userId:D6}-{DateTime.UtcNow:yyyyMMddHHmm}";
       miCartera = new CarteraVirtual
            {
             UsuarioId = userId,
            NumeroCarteraVirtual = numeroCartera,
           Saldo = 0m,
         FechaActualizacion = DateTime.UtcNow
   };
       _context.CarterasVirtuales.Add(miCartera);
          await _context.SaveChangesAsync();
        }

   // Verificar saldo del Fondo Global
  var fondo = await _context.FondoGlobal.FirstOrDefaultAsync();
        if (fondo == null)
     return BadRequest(new { success = false, message = "Fondo Global no inicializado." });

        if (fondo.SaldoActual < model.Monto)
            return BadRequest(new
   {
    success = false,
  message = $"Saldo insuficiente en Fondo Global. Disponible: RD$ {fondo.SaldoActual:N2}"
      });

        // Ejecutar la transferencia
        var transferDto = new CreateTransferenciaDto
        {
            Monto = model.Monto,
    Descripcion = model.Descripcion ?? "Transferencia del Fondo Global a Cartera Administrativa",
            FondoGlobalOrigenId = FONDO_GLOBAL_ID,
      CarteraVirtualDestinoId = miCartera.Id
     };

        var (success, message, transferencia) = await _transferenciaService.ExecuteTransactionAsync(transferDto);

  if (!success)
            return BadRequest(new { success = false, message });

// Obtener saldos actualizados
        await _context.Entry(fondo).ReloadAsync();
        await _context.Entry(miCartera).ReloadAsync();

        return Ok(new
        {
      success = true,
   message = $"Transferencia exitosa. RD$ {model.Monto:N2} transferidos a tu Cartera Activa.",
            transferenciaId = transferencia?.Id,
            monto = model.Monto,
          montoFormateado = $"RD$ {model.Monto:N2}",
            fondoGlobal = new
   {
saldoActual = fondo.SaldoActual,
     saldoFormateado = $"RD$ {fondo.SaldoActual:N2}"
      },
       carteraActiva = new
   {
    id = miCartera.Id,
         numero = miCartera.NumeroCarteraVirtual,
        saldoActual = miCartera.Saldo,
      saldoFormateado = $"RD$ {miCartera.Saldo:N2}"
            },
            fecha = DateTime.UtcNow
        });
 }

    // ═══════════════════════════════════════════════════════════════════════
    // 7️⃣ TRANSFERIR DEL FONDO GLOBAL A CUALQUIER CARTERA (SuperAdmin)
    // POST /api/transferencias/fondo-global/transferir-a-cartera
    // ═══════════════════════════════════════════════════════════════════════
    [HttpPost("fondo-global/transferir-a-cartera")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> TransferirFondoGlobalACartera([FromBody] TransferirFondoGlobalDto model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = GetUserIdFromToken();

        int carteraDestinoId;

        if (model.CarteraVirtualDestinoId.HasValue)
        {
    carteraDestinoId = model.CarteraVirtualDestinoId.Value;
      }
else
      {
   var carteraUsuario = await _context.CarterasVirtuales
      .FirstOrDefaultAsync(c => c.UsuarioId == userId);

    if (carteraUsuario == null)
             return BadRequest(new { success = false, message = "No tienes una cartera virtual." });

    carteraDestinoId = carteraUsuario.Id;
        }

   var carteraDestino = await _context.CarterasVirtuales
    .Include(c => c.Usuario)
            .FirstOrDefaultAsync(c => c.Id == carteraDestinoId);

        if (carteraDestino == null)
   return NotFound(new { success = false, message = "Cartera virtual destino no encontrada." });

        var fondo = await _context.FondoGlobal.FirstOrDefaultAsync();
 if (fondo == null)
         return BadRequest(new { success = false, message = "Fondo Global no inicializado." });

        if (fondo.SaldoActual < model.Monto)
            return BadRequest(new
    {
 success = false,
 message = $"Saldo insuficiente en Fondo Global. Disponible: RD$ {fondo.SaldoActual:N2}"
            });

        var transferDto = new CreateTransferenciaDto
        {
  Monto = model.Monto,
     Descripcion = model.Descripcion ?? $"Transferencia administrativa a {carteraDestino.Usuario?.Email ?? "cartera"}",
   FondoGlobalOrigenId = FONDO_GLOBAL_ID,
   CarteraVirtualDestinoId = carteraDestinoId
  };

        var (success, message, transferencia) = await _transferenciaService.ExecuteTransactionAsync(transferDto);

     if (!success)
            return BadRequest(new { success = false, message });

   await _context.Entry(fondo).ReloadAsync();
        await _context.Entry(carteraDestino).ReloadAsync();

        return Ok(new
        {
   success = true,
     message = $"Transferencia exitosa. RD$ {model.Monto:N2} transferidos.",
  transferenciaId = transferencia?.Id,
            monto = model.Monto,
      montoFormateado = $"RD$ {model.Monto:N2}",
     fondoGlobal = new
            {
          saldoActual = fondo.SaldoActual,
          saldoFormateado = $"RD$ {fondo.SaldoActual:N2}"
     },
     carteraDestino = new
      {
                id = carteraDestino.Id,
         saldoActual = carteraDestino.Saldo,
                saldoFormateado = $"RD$ {carteraDestino.Saldo:N2}",
      propietario = carteraDestino.Usuario?.Email ?? "N/A"
          }
        });
    }

    // ═══════════════════════════════════════════════════════════════════════
    // 8️⃣ INYECTAR CAPITAL AL FONDO GLOBAL (Solo SuperAdmin)
    // POST /api/transferencias/fondo-global/inyectar
    // ═══════════════════════════════════════════════════════════════════════
    [HttpPost("fondo-global/inyectar")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> InyectarCapital([FromBody] InyectarCapitalDto model)
    {
        if (!ModelState.IsValid)
     return BadRequest(ModelState);

        var fondo = await _context.FondoGlobal.FirstOrDefaultAsync();
        if (fondo == null)
        {
     fondo = new FondoGlobal
            {
           SaldoActual = model.Monto,
    FechaUltimaActualizacion = DateTime.UtcNow
            };
   _context.FondoGlobal.Add(fondo);
    }
        else
      {
          fondo.SaldoActual += model.Monto;
fondo.FechaUltimaActualizacion = DateTime.UtcNow;
        }

      await _context.SaveChangesAsync();

        return Ok(new
        {
     success = true,
          message = $"Capital inyectado exitosamente. RD$ {model.Monto:N2} agregados al Fondo Global.",
       montoInyectado = model.Monto,
      montoFormateado = $"RD$ {model.Monto:N2}",
   fondoGlobal = new
            {
  saldoActual = fondo.SaldoActual,
  saldoFormateado = $"RD$ {fondo.SaldoActual:N2}"
},
            fecha = DateTime.UtcNow
        });
    }

    // ═══════════════════════════════════════════════════════════════════════
    // 9️⃣ HISTORIAL DE MOVIMIENTOS DEL FONDO GLOBAL (Solo SuperAdmin)
    // GET /api/transferencias/fondo-global/historial
    // ═══════════════════════════════════════════════════════════════════════
    [HttpGet("fondo-global/historial")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> GetHistorialFondoGlobal()
    {
      var transferencias = await _context.Transferencias
 .AsNoTracking()
            .Where(t => t.FondoGlobalOrigenId != null || t.FondoGlobalDestinoId != null)
    .Include(t => t.CarteraVirtualOrigen).ThenInclude(c => c!.Usuario)
            .Include(t => t.CarteraVirtualDestino).ThenInclude(c => c!.Usuario)
.OrderByDescending(t => t.Fecha)
   .Take(100)
            .Select(t => new
            {
      t.Id,
 t.Monto,
      MontoFormateado = $"RD$ {t.Monto:N2}",
      t.Fecha,
          t.Descripcion,
       Tipo = t.FondoGlobalOrigenId != null ? "Salida" : "Entrada",
        OrigenTipo = t.FondoGlobalOrigenId != null ? "Fondo Global" :
          t.CarteraVirtualOrigenId != null ? "Cartera Virtual" : "Otro",
          OrigenDetalle = t.CarteraVirtualOrigen != null ? t.CarteraVirtualOrigen.Usuario!.Email : "Fondo Global",
                DestinoTipo = t.FondoGlobalDestinoId != null ? "Fondo Global" :
    t.CarteraVirtualDestinoId != null ? "Cartera Virtual" : "Otro",
        DestinoDetalle = t.CarteraVirtualDestino != null ? t.CarteraVirtualDestino.Usuario!.Email : "Fondo Global"
            })
.ToListAsync();

        var resumen = new
   {
            totalEntradas = transferencias.Where(t => t.Tipo == "Entrada").Sum(t => t.Monto),
         totalSalidas = transferencias.Where(t => t.Tipo == "Salida").Sum(t => t.Monto),
      cantidadMovimientos = transferencias.Count
        };

        return Ok(new
        {
    success = true,
    resumen,
transferencias
        });
  }

    // ═══════════════════════════════════════════════════════════════════════
    // 🔟 HISTORIAL DE MI CARTERA ACTIVA (SuperAdmin)
    // GET /api/transferencias/mi-cartera/historial
    // ═══════════════════════════════════════════════════════════════════════
    [HttpGet("mi-cartera/historial")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> GetHistorialMiCartera()
    {
      var userId = GetUserIdFromToken();

        var miCartera = await _context.CarterasVirtuales
       .FirstOrDefaultAsync(c => c.UsuarioId == userId);

        if (miCartera == null)
            return NotFound(new { success = false, message = "No tienes una cartera virtual.", tieneCartera = false });

        var transferencias = await _context.Transferencias
     .AsNoTracking()
            .Where(t => t.CarteraVirtualOrigenId == miCartera.Id || t.CarteraVirtualDestinoId == miCartera.Id)
      .OrderByDescending(t => t.Fecha)
        .Take(50)
         .Select(t => new
    {
              t.Id,
             t.Monto,
       MontoFormateado = $"RD$ {t.Monto:N2}",
      t.Fecha,
    t.Descripcion,
          Tipo = t.CarteraVirtualDestinoId == miCartera.Id ? "Entrada" : "Salida",
        EsEntrada = t.CarteraVirtualDestinoId == miCartera.Id,
            Origen = t.FondoGlobalOrigenId != null ? "Fondo Global" :
          t.CarteraVirtualOrigenId != null ? "Cartera Virtual" :
     t.CuentaBancariaOrigenId != null ? "Cuenta Bancaria" : "Otro",
         Destino = t.FondoGlobalDestinoId != null ? "Fondo Global" :
          t.CarteraVirtualDestinoId != null ? "Cartera Virtual" :
             t.CuentaBancariaDestinoId != null ? "Cuenta Bancaria" : "Otro"
       })
            .ToListAsync();

   var totalEntradas = transferencias.Where(t => t.EsEntrada).Sum(t => t.Monto);
        var totalSalidas = transferencias.Where(t => !t.EsEntrada).Sum(t => t.Monto);

        return Ok(new
        {
    success = true,
            cartera = new
  {
        id = miCartera.Id,
  numero = miCartera.NumeroCarteraVirtual,
         saldoActual = miCartera.Saldo,
    saldoFormateado = $"RD$ {miCartera.Saldo:N2}"
        },
        resumen = new
            {
          totalEntradas,
   totalEntradasFormateado = $"RD$ {totalEntradas:N2}",
         totalSalidas,
        totalSalidasFormateado = $"RD$ {totalSalidas:N2}",
       cantidadMovimientos = transferencias.Count
        },
        transferencias
        });
    }

    // ═══════════════════════════════════════════════════════════════════════
    // 1️⃣1️⃣ OBTENER SALDOS DEL SUPERADMIN (Fondo Global + Mi Cartera)
    // GET /api/transferencias/fondo-global/saldos
    // ═══════════════════════════════════════════════════════════════════════
    [HttpGet("fondo-global/saldos")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> GetSaldosSuperAdmin()
    {
        var userId = GetUserIdFromToken();

        var fondo = await _context.FondoGlobal.FirstOrDefaultAsync();
        var miCartera = await _context.CarterasVirtuales
   .FirstOrDefaultAsync(c => c.UsuarioId == userId);

        var capitalComprometido = await _context.Prestamos
  .Where(p => p.Estado == "Aprobado")
       .SumAsync(p => p.MontoAprobado);

     var capitalEnPrestamos = await _context.Prestamos
 .Where(p => p.Estado == "Activo")
 .SumAsync(p => p.MontoAprobado);

        var totalRecuperado = await _context.Cuotas
            .SumAsync(c => c.MontoPagado);

  var totalDesembolsado = await _context.Prestamos
      .Where(p => p.Estado == "Activo" || p.Estado == "Saldado")
         .SumAsync(p => p.MontoAprobado);

        // Verificar si necesita crear cartera
   bool tieneCartera = miCartera != null;

 return Ok(new
   {
            success = true,
            fondoGlobal = new
       {
       saldoActual = fondo?.SaldoActual ?? 0,
    saldoFormateado = $"RD$ {fondo?.SaldoActual ?? 0:N2}",
        fechaActualizacion = fondo?.FechaUltimaActualizacion
      },
            carteraActiva = new
      {
  tieneCartera,
     id = miCartera?.Id,
      numero = miCartera?.NumeroCarteraVirtual ?? "Sin cartera",
            saldoActual = miCartera?.Saldo ?? 0,
                saldoFormateado = $"RD$ {miCartera?.Saldo ?? 0:N2}"
            },
            metricas = new
          {
  capitalComprometido,
     capitalComprometidoFormateado = $"RD$ {capitalComprometido:N2}",
      capitalEnPrestamos,
                capitalEnPrestamosFormateado = $"RD$ {capitalEnPrestamos:N2}",
       totalRecuperado,
    totalRecuperadoFormateado = $"RD$ {totalRecuperado:N2}",
         totalDesembolsado,
        totalDesembolsadoFormateado = $"RD$ {totalDesembolsado:N2}"
          }
        });
    }

    // ═══════════════════════════════════════════════════════════════════════
    // 1️⃣2️⃣ DASHBOARD COMPLETO FONDO GLOBAL (SuperAdmin)
    // GET /api/transferencias/fondo-global/dashboard
    // ═══════════════════════════════════════════════════════════════════════
    [HttpGet("fondo-global/dashboard")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> GetDashboardFondoGlobal()
    {
        var userId = GetUserIdFromToken();

        // Fondo Global
        var fondo = await _context.FondoGlobal.FirstOrDefaultAsync();

        // Cartera del SuperAdmin
    var miCartera = await _context.CarterasVirtuales
            .FirstOrDefaultAsync(c => c.UsuarioId == userId);

  // Últimas transferencias del fondo global
        var ultimasTransferencias = await _context.Transferencias
   .AsNoTracking()
            .Where(t => t.FondoGlobalOrigenId != null || t.FondoGlobalDestinoId != null)
      .Include(t => t.CarteraVirtualDestino).ThenInclude(c => c!.Usuario)
            .OrderByDescending(t => t.Fecha)
            .Take(10)
     .Select(t => new
        {
                t.Id,
    t.Monto,
                MontoFormateado = $"RD$ {t.Monto:N2}",
     t.Fecha,
                t.Descripcion,
  Tipo = t.FondoGlobalOrigenId != null ? "Salida" : "Entrada",
   Destino = t.CarteraVirtualDestino != null ? t.CarteraVirtualDestino.Usuario!.Email : "Fondo Global"
            })
            .ToListAsync();

        // Métricas
      var totalRecuperado = await _context.Cuotas.SumAsync(c => c.MontoPagado);
var totalDesembolsado = await _context.Prestamos
            .Where(p => p.Estado == "Activo" || p.Estado == "Saldado")
          .SumAsync(p => p.MontoAprobado);

      return Ok(new
    {
success = true,
            fondoGlobal = new
        {
     saldoActual = fondo?.SaldoActual ?? 0,
                saldoFormateado = $"RD$ {fondo?.SaldoActual ?? 0:N2}"
            },
     carteraActiva = new
        {
 tieneCartera = miCartera != null,
       saldoActual = miCartera?.Saldo ?? 0,
             saldoFormateado = $"RD$ {miCartera?.Saldo ?? 0:N2}",
    numero = miCartera?.NumeroCarteraVirtual
            },
            metricas = new
            {
    totalRecuperado,
          totalRecuperadoFormateado = $"RD$ {totalRecuperado:N2}",
      totalDesembolsado,
     totalDesembolsadoFormateado = $"RD$ {totalDesembolsado:N2}"
            },
  ultimasTransferencias,
            cantidadTransferencias = ultimasTransferencias.Count
        });
    }
}


