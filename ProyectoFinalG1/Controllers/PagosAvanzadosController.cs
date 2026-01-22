using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Servicios.Dto;
using Servicios.Interfaz;
using System.Security.Claims;

namespace ProyectoFinalG1.Controllers
{
 /// <summary>
    /// Controlador para operaciones avanzadas de pago.
    /// Maneja abonos a capital y pagos anticipados.
    /// =======================================================================
    /// 
    /// FLUJO:
    /// 1. Cliente solicita pago (sin calculos)
    /// 2. Analista consulta saldos y ejecuta operacion
    /// 3. Backend calcula mora, intereses, capital y penalidad
    /// 4. Se notifica al cliente
    /// 
 /// ORDEN DE APLICACION:
    /// 1. Mora acumulada
    /// 2. Intereses vencidos
  /// 3. Capital vencido
    /// 4. Abono adicional a capital
    /// 
    /// =======================================================================
    /// </summary>
    [ApiController]
 [Route("api/pagos")]
    public class PagosAvanzadosController : ControllerBase
    {
    private readonly IPagosAvanzadosService _pagosService;
        private readonly ILogger<PagosAvanzadosController> _logger;

        public PagosAvanzadosController(
       IPagosAvanzadosService pagosService,
       ILogger<PagosAvanzadosController> logger)
{
     _pagosService = pagosService;
          _logger = logger;
        }

        private int GetUserIdFromToken() =>
  int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        // =======================================================================
    // CONSULTAS (Analista/SuperAdmin/Cliente)
        // =======================================================================

        /// <summary>
   /// Obtiene los saldos detallados de un prestamo.
/// Incluye capital, intereses, mora y penalidad estimada.
        /// </summary>
   /// <param name="prestamoId">ID del prestamo</param>
     [HttpGet("{prestamoId:int}/saldos")]
  [Authorize(Roles = "Analista,SuperAdmin,Administrador,Cliente")]
        public async Task<IActionResult> ObtenerSaldos(int prestamoId)
        {
  try
      {
     var saldos = await _pagosService.ObtenerSaldosPrestamoAsync(prestamoId);
   
      if (saldos == null)
  return NotFound(new { success = false, message = "Prestamo no encontrado." });

 // If caller is a Cliente, ensure they own the loan
 var role = User.FindFirstValue(ClaimTypes.Role);
 if (role == "Cliente")
 {
 var userId = GetUserIdFromToken();
 if (saldos.ClienteId != userId)
 return Forbid();
 }

 return Ok(new
         {
     success = true,
  saldos
  });
      }
        catch (Exception ex)
     {
      _logger.LogError(ex, "Error obteniendo saldos del prestamo {PrestamoId}", prestamoId);
    return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
    }
 }

        /// <summary>
     /// Calcula el monto total para un pago anticipado.
        /// No ejecuta el pago, solo muestra el calculo.
        /// </summary>
        /// <param name="prestamoId">ID del prestamo</param>
 [HttpGet("{prestamoId:int}/calculo-anticipado")]
        [Authorize(Roles = "Analista,SuperAdmin,Administrador,Cliente")]
        public async Task<IActionResult> CalcularPagoAnticipado(int prestamoId)
        {
          try
    {
 // If caller is Cliente, verify ownership
 var role = User.FindFirstValue(ClaimTypes.Role);
 if (role == "Cliente")
 {
 var userId = GetUserIdFromToken();
 var saldos = await _pagosService.ObtenerSaldosPrestamoAsync(prestamoId);
 if (saldos == null) return NotFound(new { success = false, message = "Prestamo no encontrado." });
 if (saldos.ClienteId != userId) return Forbid();
 }

    var calculo = await _pagosService.CalcularPagoAnticipadoAsync(prestamoId);
        
         if (calculo == null)
       return NotFound(new { success = false, message = "Prestamo no encontrado." });

  return Ok(new
        {
           success = true,
    puedeRealizarPago = calculo.PuedeRealizarPago,
   calculo
     });
   }
       catch (Exception ex)
       {
         _logger.LogError(ex, "Error calculando pago anticipado del prestamo {PrestamoId}", prestamoId);
       return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
        }

      // =======================================================================
        // OPERACIONES (Solo Analistas)
        // =======================================================================

  /// <summary>
 /// Registra un abono a capital.
        /// El abono se aplica en orden: 1) Mora 2) Intereses 3) Capital
      /// </summary>
        /// <remarks>
        /// Ejemplo de solicitud:
        /// ```json
        /// {
 ///   "prestamoId": 1,
    ///   "montoAbono": 5000,
 ///   "metodoPago": "Efectivo",
   ///   "referencia": "REC-001",
  ///   "comentarios": "Abono parcial del cliente"
        /// }
     /// ```
     /// </remarks>
        [HttpPost("abono-capital")]
   [Authorize(Roles = "Analista,SuperAdmin,Administrador")]
      public async Task<IActionResult> RegistrarAbonoCapital([FromBody] AbonoCapitalDto dto)
        {
            try
     {
       var analistaId = GetUserIdFromToken();

      if (analistaId <= 0)
 return Unauthorized(new { success = false, message = "Usuario no autenticado." });

       _logger.LogInformation("Registrando abono a capital - Prestamo: {PrestamoId}, Monto: {Monto}, Analista: {AnalistaId}",
      dto.PrestamoId, dto.MontoAbono, analistaId);

      var (success, message, resultado) = await _pagosService.RegistrarAbonoCapitalAsync(analistaId, dto);

      if (!success)
          return BadRequest(new { success = false, message });

                _logger.LogInformation("Abono registrado exitosamente - Prestamo: {PrestamoId}, Capital reducido: {Capital}",
     dto.PrestamoId, resultado?.AbonoACapital);

              return Ok(new
    {
     success = true,
    message,
 resultado
       });
            }
     catch (Exception ex)
     {
           _logger.LogError(ex, "Error registrando abono a capital - Prestamo: {PrestamoId}", dto.PrestamoId);
  return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
   }
      }

        /// <summary>
   /// Ejecuta un pago anticipado completo.
        /// Cancela todas las cuotas pendientes y aplica la penalidad.
        /// </summary>
        /// <remarks>
        /// IMPORTANTE: Primero llamar a GET /calculo-anticipado para obtener pagoProvisionalId
     /// 
        /// Flujo correcto:
 /// 1. GET /calculo-anticipado ? Obtiene pagoProvisionalId + desglose
      /// 2. Cliente confirma en modal
        /// 3. POST /pago-anticipado ? Envía pagoProvisionalId + montoPagado
    /// 
        /// Ejemplo de solicitud:
        /// ```json
        /// {
        ///   "prestamoId": 1,
   ///   "pagoProvisionalId": 42,
 ///   "montoPagado": 12800.00,
     ///   "metodoPago": "Transferencia",
        ///   "referencia": "TRF-12345",
  ///   "comentarios": "Pago anticipado del cliente"
        /// }
  /// ```
        /// </remarks>
    [HttpPost("pago-anticipado")]
  [Authorize(Roles = "Analista,SuperAdmin,Administrador")]
     public async Task<IActionResult> EjecutarPagoAnticipado([FromBody] PagoAnticipadoDto dto)
        {
    try
   {
           var analistaId = GetUserIdFromToken();

         if (analistaId <= 0)
      return Unauthorized(new { success = false, message = "Usuario no autenticado." });

     // Validaciones requeridas
             if (!dto.PagoProvisionalId.HasValue || dto.PagoProvisionalId.Value <= 0)
  return BadRequest(new { success = false, message = "pagoProvisionalId es requerido. Primero ejecuta GET /calculo-anticipado" });

   if (!dto.MontoPagado.HasValue || dto.MontoPagado.Value <= 0)
        return BadRequest(new { success = false, message = "montoPagado es requerido y debe ser mayor a 0" });

                _logger.LogInformation("Ejecutando pago anticipado - Prestamo: {PrestamoId}, PagoProvisionalId: {PagoProvisionalId}, Monto: {Monto}, Analista: {AnalistaId}",
    dto.PrestamoId, dto.PagoProvisionalId, dto.MontoPagado, analistaId);

             var (success, message, resultado) = await _pagosService.EjecutarPagoAnticipadoAsync(analistaId, dto);

                if (!success)
                {
         _logger.LogWarning("Pago anticipado rechazado - Prestamo: {PrestamoId}, Razón: {Razón}",
         dto.PrestamoId, message);
     return BadRequest(new { success = false, message });
        }

     _logger.LogInformation("Pago anticipado ejecutado exitosamente - Prestamo: {PrestamoId}, Total: {Total}, Estado: {Estado}",
      dto.PrestamoId, resultado?.TotalPagado, resultado?.EstadoPrestamoNuevo);

           return Ok(new
         {
       success = true,
              message,
   resultado
      });
       }
     catch (Exception ex)
        {
    _logger.LogError(ex, "Error ejecutando pago anticipado - Prestamo: {PrestamoId}", dto.PrestamoId);
         return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
  }
        }

 // =======================================================================
        // ENDPOINTS AUXILIARES
  // =======================================================================

   /// <summary>
        /// Obtiene el resumen de opciones de pago disponibles para un prestamo.
        /// </summary>
   [HttpGet("{prestamoId:int}/opciones")]
        [Authorize(Roles = "Analista,SuperAdmin,Administrador,Cliente")]
        public async Task<IActionResult> ObtenerOpcionesPago(int prestamoId)
        {
            try
  {
   var saldos = await _pagosService.ObtenerSaldosPrestamoAsync(prestamoId);
  
   if (saldos == null)
        return NotFound(new { success = false, message = "Prestamo no encontrado." });

  var calculo = await _pagosService.CalcularPagoAnticipadoAsync(prestamoId);

     return Ok(new
    {
  success = true,
           prestamoId,
     estadoPrestamo = saldos.EstadoPrestamo,
        opciones = new
       {
      // Opcion 1: Pago de cuota normal
      pagoCuota = new
    {
   disponible = saldos.CuotasPendientes > 0 && saldos.EstadoPrestamo == "Activo",
   descripcion = "Pago de cuota regular",
    proximaCuota = saldos.Cuotas.FirstOrDefault(c => c.Estado == "Pendiente" || c.Estado == "Parcial"),
     montoSugerido = saldos.Cuotas.FirstOrDefault(c => c.Estado == "Pendiente" || c.Estado == "Parcial")?.SaldoTotal ?? 0
 },
      // Opcion 2: Abono a capital
       abonoCapital = new
  {
          disponible = saldos.CuotasPendientes > 0 && saldos.EstadoPrestamo == "Activo",
     descripcion = "Abono adicional al capital pendiente",
       saldoCapitalPendiente = saldos.SaldoCapitalPendiente,
     nota = "El abono se aplica primero a mora, luego a intereses, y finalmente a capital"
                 },
        // Opcion 3: Pago anticipado
       pagoAnticipado = new
    {
             disponible = calculo?.PuedeRealizarPago ?? false,
     descripcion = "Cancelacion total del prestamo con penalidad",
     capitalPendiente = calculo?.CapitalPendiente ?? 0,
   interesPendiente = calculo?.InteresPendiente ?? 0,
  moraPendiente = calculo?.MoraPendiente ?? 0,
   penalidad = calculo?.MontoPenalidad ?? 0,
            porcentajePenalidad = calculo?.PorcentajePenalidadFormateado ?? "0%",
      totalAPagar = calculo?.TotalAPagar ?? 0,
               totalAPagarFormateado = calculo?.TotalAPagarFormateado ?? "RD$ 0.00"
     }
  }
  });
            }
      catch (Exception ex)
        {
 _logger.LogError(ex, "Error obteniendo opciones de pago - Prestamo: {PrestamoId}", prestamoId);
       return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
    }
        }
    }
}
