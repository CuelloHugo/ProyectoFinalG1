using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Servicios.Dto;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Datos;
using Microsoft.EntityFrameworkCore;

namespace ProyectoFinalG1.Controllers
{
    [Authorize]
    [Route("api/prestamos")]
    [ApiController]
    public class PrestamosController : ControllerBase
    {
        private readonly IPrestamoService _prestamoService;
        private readonly ICuotaService _cuotaService;
     private readonly ILogger<PrestamosController> _logger;
        private readonly ApplicationDbContext _context;

        public PrestamosController(
    IPrestamoService prestamoService,
     ICuotaService cuotaService,
     ILogger<PrestamosController> logger,
            ApplicationDbContext context)
   {
 _prestamoService = prestamoService;
            _cuotaService = cuotaService;
        _logger = logger;
       _context = context;
   }

        private int GetUserIdFromToken() =>
          int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        // ═══════════════════════════════════════════════════════════════
        // 📄 RECIBOS DE PAGO CON DESGLOSE CORRECTO
      // ═══════════════════════════════════════════════════════════════

        [HttpGet("cuotas/{cuotaId}/recibo")]
      [Authorize(Roles = "Cliente, Analista, SuperAdmin")]
        public async Task<IActionResult> GetReciboPago(int cuotaId)
  {
          var userId = GetUserIdFromToken();
            var role = User.FindFirstValue(ClaimTypes.Role);
  var recibo = await _cuotaService.GenerarReciboAsync(cuotaId);

            if (recibo == null)
     return NotFound(new { success = false, message = "Recibo no encontrado. Asegúrese de que la cuota esté pagada." });

            if (role == "Cliente" && recibo.ClienteId != userId)
                return Unauthorized(new { success = false, message = "No tienes permiso para ver este recibo." });

 if (!recibo.EsConsistente)
 _logger.LogWarning("⚠️ Inconsistencia en recibo {NumeroRecibo}: {Mensaje}", recibo.NumeroRecibo, recibo.MensajeValidacion);

     return Ok(new { 
         success = true, 
     recibo,
                validacion = new {
             esConsistente = recibo.EsConsistente,
             mensaje = recibo.MensajeValidacion,
         totalCalculado = recibo.TotalCalculado,
      totalPagado = recibo.TotalPagado
      }
        });
        }

        [HttpPost("{prestamoId}/pagar-cuota-con-recibo")]
    [Authorize(Roles = "Analista")]
 public async Task<IActionResult> PagarCuotaConRecibo(int prestamoId, [FromBody] PagarCuotaAnalistaDto model)
        {
            try
 {
     var analistaId = GetUserIdFromToken();
    if (analistaId <= 0)
         return Unauthorized(new { success = false, message = "Analista no autenticado." });

       _logger.LogInformation("💰 Analista {AnalistaId} procesando pago con recibo para préstamo {PrestamoId}", analistaId, prestamoId);

                var (success, message, recibo) = await _cuotaService.ProcesarPagoConReciboAsync(analistaId, prestamoId, model);

       if (!success)
                {
 _logger.LogWarning("❌ Pago rechazado: {Message}", message);
        return BadRequest(new { success = false, message });
      }

     if (recibo != null && !recibo.EsConsistente)
          _logger.LogError("⚠️ INCONSISTENCIA en recibo {NumeroRecibo}: Total({Total}) ≠ Desglose({Desglose})", recibo.NumeroRecibo, recibo.TotalPagado, recibo.TotalCalculado);

       _logger.LogInformation("✅ Pago procesado con recibo - Cuota #{NumeroCuota}, Capital: RD$ {Capital}, Interés: RD$ {Interes}, Mora: RD$ {Mora}, Total: RD$ {Total}",
          recibo!.NumeroCuota, recibo.AbonoCapital, recibo.AbonoInteres, recibo.MontoMora, recibo.TotalPagado);

       return Ok(new
  {
          success = true,
   message,
      recibo,
            validacion = new {
    esConsistente = recibo.EsConsistente,
        mensaje = recibo.MensajeValidacion,
           desglose = new {
              capital = recibo.AbonoCapital,
         capitalFormateado = recibo.AbonoCapitalFormateado,
       interes = recibo.AbonoInteres,
          interesFormateado = recibo.AbonoInteresFormateado,
          mora = recibo.MontoMora,
           moraFormateada = recibo.MontoMoraFormateado,
           totalCalculado = recibo.TotalCalculado,
    totalCalculadoFormateado = $"RD$ {recibo.TotalCalculado:N2}",
    totalPagado = recibo.TotalPagado,
         totalPagadoFormateado = recibo.TotalPagadoFormateado
     }
           }
    });
      }
            catch (Exception ex)
            {
   _logger.LogError(ex, "❌ Error al procesar pago con recibo del préstamo {PrestamoId}", prestamoId);
  return StatusCode(500, new { success = false, message = $"Error interno: {ex.Message}" });
   }
        }

        [HttpGet("{prestamoId}/recibos")]
     [Authorize(Roles = "Cliente, Analista, SuperAdmin")]
        public async Task<IActionResult> GetRecibosDelPrestamo(int prestamoId)
        {
            var userId = GetUserIdFromToken();
 var role = User.FindFirstValue(ClaimTypes.Role);

      var prestamo = await _context.Prestamos
     .Include(p => p.Cuotas)
        .Include(p => p.Usuario)
     .FirstOrDefaultAsync(p => p.Id == prestamoId);

      if (prestamo == null)
   return NotFound(new { success = false, message = "Préstamo no encontrado." });

if (role == "Cliente" && prestamo.UsuarioId != userId)
     return Unauthorized(new { success = false, message = "No tienes permiso para ver estos recibos." });

            var cuotasPagadas = prestamo.Cuotas
           .Where(c => c.Estado == "Pagada" || c.Estado == "Pagada con Mora")
     .OrderBy(c => c.NumeroCuota)
       .ToList();

            var recibos = new List<ReciboPagoDto>();
     foreach (var cuota in cuotasPagadas)
      {
    var recibo = await _cuotaService.GenerarReciboAsync(cuota.Id);
    if (recibo != null) recibos.Add(recibo);
            }

 return Ok(new
        {
 success = true,
     prestamoId,
     clienteNombre = $"{prestamo.Usuario?.Nombre} {prestamo.Usuario?.Apellido}".Trim(),
     totalRecibos = recibos.Count,
           recibos = recibos.Select(r => new {
           r.NumeroRecibo, r.FechaPago, r.FechaPagoFormateada, r.NumeroCuota,
      r.AbonoCapital, r.AbonoCapitalFormateado, r.AbonoInteres, r.AbonoInteresFormateado,
         r.MontoMora, r.MontoMoraFormateado, r.TotalPagado, r.TotalPagadoFormateado,
    r.TieneMora, r.DescripcionMora, r.EsConsistente, r.MensajeValidacion
 })
            });
        }

        // ═══════════════════════════════════════════════════════════════
  // 📊 CÁLCULO Y ACTUALIZACIÓN DE MORA POR TIPO DE PRÉSTAMO
        // ═══════════════════════════════════════════════════════════════

      /// <summary>
      /// Obtiene el detalle completo de mora de un préstamo.
      /// Este endpoint devuelve toda la información necesaria para mostrar la mora en el frontend.
     /// REGLA CRÍTICA: El día de vencimiento NO cuenta como mora.
        /// </summary>
        [HttpGet("{prestamoId}/detalle-mora")]
        [Authorize(Roles = "Cliente, Analista, SuperAdmin")]
     public async Task<IActionResult> GetDetalleMora(int prestamoId)
        {
   var userId = GetUserIdFromToken();
            var role = User.FindFirstValue(ClaimTypes.Role);

    // Validar acceso para clientes
            if (role == "Cliente")
         {
        var prestamo = await _context.Prestamos.FirstOrDefaultAsync(p => p.Id == prestamoId && p.UsuarioId == userId);
     if (prestamo == null)
       return NotFound(new { success = false, message = "Préstamo no encontrado o no te pertenece." });
        }

      var detalleMora = await _cuotaService.GetDetalleMoraPrestamoAsync(prestamoId);
            if (detalleMora == null)
     return NotFound(new { success = false, message = "Préstamo no encontrado." });

            return Ok(new
      {
          success = true,
       data = new
    {
              // Información del préstamo
         prestamoId = detalleMora.PrestamoId,
     tipoPrestamo = detalleMora.TipoPrestamo,
          tipoPrestamoDescripcion = detalleMora.TipoPrestamoDescripcion,
      tasaMora = detalleMora.TasaMora,
 tasaMoraPorcentaje = $"{detalleMora.TasaMora * 100}%",
        fechaCalculo = detalleMora.FechaCalculo,
              fechaCalculoFormateada = detalleMora.FechaCalculoFormateada,
      explicacionCalculo = detalleMora.ExplicacionCalculo,

 // Resumen de mora
     resumen = new
      {
             totalCuotasPendientes = detalleMora.TotalCuotasPendientes,
         cuotasEnMora = detalleMora.CuotasEnMora,
     montoCuotasPendientes = detalleMora.MontoCuotasPendientes,
  montoCuotasPendientesFormateado = $"RD$ {detalleMora.MontoCuotasPendientes:N2}",
            totalMoraAcumulada = detalleMora.TotalMoraAcumulada,
              totalMoraFormateada = detalleMora.TotalMoraFormateada,
        totalAdeudado = detalleMora.TotalAdeudado,
            totalAdeudadoFormateado = detalleMora.TotalAdeudadoFormateada
   },

            // Próxima cuota
        proximaCuota = detalleMora.ProximaCuota != null ? new
{
         cuotaId = detalleMora.ProximaCuota.CuotaId,
                     numeroCuota = detalleMora.ProximaCuota.NumeroCuota,
   fechaVencimiento = detalleMora.ProximaCuota.FechaVencimiento,
             fechaVencimientoFormateada = detalleMora.ProximaCuota.FechaVencimientoFormateada,
      fechaActual = detalleMora.ProximaCuota.FechaActual,
       fechaActualFormateada = detalleMora.ProximaCuota.FechaActualFormateada,
        montoCuota = detalleMora.ProximaCuota.MontoCuota,
           montoCuotaFormateado = $"RD$ {detalleMora.ProximaCuota.MontoCuota:N2}",
     estaVencida = detalleMora.ProximaCuota.EstaVencida,
      diasMora = detalleMora.ProximaCuota.DiasMora,
     diasTranscurridos = detalleMora.ProximaCuota.DiasTranscurridos,
      mensajeMora = detalleMora.ProximaCuota.MensajeMora,
   periodosEnMora = detalleMora.ProximaCuota.PeriodosEnMora,
          tipoPeriodoMora = detalleMora.ProximaCuota.TipoPeriodoMora,
   descripcionMora = detalleMora.ProximaCuota.DescripcionMora,
           descripcionDetalladaMora = detalleMora.ProximaCuota.DescripcionDetalladaMora,
   montoMoraTotal = detalleMora.ProximaCuota.MontoMoraTotal,
 montoMoraFormateado = detalleMora.ProximaCuota.MontoMoraFormateado,
       totalAPagar = detalleMora.ProximaCuota.TotalAPagar,
          totalAPagarFormateado = detalleMora.ProximaCuota.TotalAPagarFormateado
         } : null,

      // Detalle de cada cuota
        cuotas = detalleMora.DetallesCuotas.Select(c => new
         {
           cuotaId = c.CuotaId,
             numeroCuota = c.NumeroCuota,
     fechaVencimiento = c.FechaVencimiento,
     fechaVencimientoFormateada = c.FechaVencimientoFormateada,
              fechaActual = c.FechaActual,
        fechaActualFormateada = c.FechaActualFormateada,
      montoCuota = c.MontoCuota,
   montoCuotaFormateado = $"RD$ {c.MontoCuota:N2}",
   estaPagada = c.EstaPagada,
          estaVencida = c.EstaVencida,
         diasMora = c.DiasMora,
     diasTranscurridos = c.DiasTranscurridos,
      diasParaVencer = c.DiasParaVencer,
    mensajeMora = c.MensajeMora,
               periodosEnMora = c.PeriodosEnMora,
     tipoPeriodoMora = c.TipoPeriodoMora,
        descripcionMora = c.DescripcionMora,
  descripcionDetalladaMora = c.DescripcionDetalladaMora,
   montoMoraPorPeriodo = c.MontoMoraPorPeriodo,
      montoMoraPorPeriodoFormateado = $"RD$ {c.MontoMoraPorPeriodo:N2}",
          montoMoraTotal = c.MontoMoraTotal,
              montoMoraFormateado = c.MontoMoraFormateado,
      totalAPagar = c.TotalAPagar,
totalAPagarFormateado = c.TotalAPagarFormateado
      }).ToList()
        }
         });
   }

     [HttpPost("{prestamoId}/cuotas/actualizar-mora")]
        [Authorize(Roles = "Analista, SuperAdmin")]
        public async Task<IActionResult> ActualizarMoraPrestamo(int prestamoId)
        {
  var (cuotasActualizadas, totalMora, message) = await _cuotaService.ActualizarMoraPrestamoAsync(prestamoId);
        return Ok(new { success = true, message, prestamoId, cuotasActualizadas, totalMora, totalMoraFormateado = $"RD$ {totalMora:N2}" });
        }

        [HttpPost("cuotas/actualizar-mora-global")]
  [Authorize(Roles = "SuperAdmin")]
     public async Task<IActionResult> ActualizarMoraGlobal()
  {
         _logger.LogInformation("⚠️ Iniciando actualización global de mora");
        var (updatedCount, message) = await _cuotaService.UpdateMoraStatusAsync();
            return Ok(new { success = true, message, cuotasActualizadas = updatedCount });
     }

        [HttpGet("{prestamoId}/cuotas/resumen-mora")]
 [Authorize(Roles = "Analista, SuperAdmin")]
        public async Task<IActionResult> GetResumenConMora(int prestamoId)
        {
var resumen = await _cuotaService.GetResumenCuotasAsync(prestamoId);
         if (resumen == null)
     return NotFound(new { success = false, message = "Préstamo no encontrado." });

     return Ok(new
     {
       success = true,
            resumen = new
     {
        resumen.PrestamoId, resumen.TotalCuotas, resumen.CuotasPagadas,
  resumen.CuotasPendientes, resumen.CuotasAtrasadas,
    totalCapitalPendiente = resumen.SaldoPendiente - resumen.MoraAcumulada,
          totalCapitalPendienteFormateado = $"RD$ {(resumen.SaldoPendiente - resumen.MoraAcumulada):N2}",
           totalMora = resumen.MoraAcumulada, totalMoraFormateado = resumen.MoraAcumuladaFormateada,
       totalAPagar = resumen.SaldoPendiente, totalAPagarFormateado = resumen.SaldoPendienteFormateado,
      totalPagado = resumen.TotalPagado, totalPagadoFormateado = resumen.TotalPagadoFormateado,
      proximaCuota = resumen.ProximaCuota != null ? new
   {
 resumen.ProximaCuota.CuotaId, resumen.ProximaCuota.NumeroCuota,
            resumen.ProximaCuota.FechaVencimiento, resumen.ProximaCuota.FechaVencimientoFormateada,
           resumen.ProximaCuota.MontoTotal, resumen.ProximaCuota.MontoTotalFormateado,
    resumen.ProximaCuota.MontoMora, resumen.ProximaCuota.MontoMoraFormateado,
  resumen.ProximaCuota.TotalAPagar, resumen.ProximaCuota.TotalAPagarFormateado,
          resumen.ProximaCuota.Estado, resumen.ProximaCuota.EstaVencida,
         resumen.ProximaCuota.PeriodosEnMora, resumen.ProximaCuota.TipoPeriodoMora,
        resumen.ProximaCuota.DescripcionMora
       } : null
        }
          });
      }

        // ═══════════════════════════════════════════════════════════════
        // 💰 PAGO DE CUOTAS - SOLO ANALISTA
        // ═══════════════════════════════════════════════════════════════

        [HttpPost("{prestamoId}/pagar-cuota")]
        [Authorize(Roles = "Analista")]
    public async Task<IActionResult> PagarCuotaPorAnalista(int prestamoId, [FromBody] PagarCuotaAnalistaDto model)
    {
     try
     {
                var analistaId = GetUserIdFromToken();
  if (analistaId <= 0)
      return Unauthorized(new { success = false, message = "Analista no autenticado." });

           _logger.LogInformation("💰 Analista {AnalistaId} procesando pago para préstamo {PrestamoId}", analistaId, prestamoId);

        var (success, message, pago) = await _cuotaService.ProcesarPagoPorAnalistaAsync(analistaId, prestamoId, model);

 if (!success)
       {
            _logger.LogWarning("❌ Pago rechazado: {Message}", message);
                    return BadRequest(new { success = false, message });
                }

     _logger.LogInformation("✅ Pago procesado - Cuota #{NumeroCuota}, Mora: RD$ {Mora}, Tipo: {TipoPrestamo}",
    pago!.NumeroCuota, pago.MontoMora, pago.TipoPrestamo);

     return Ok(new { success = true, message, pago });
         }
            catch (Exception ex)
         {
         _logger.LogError(ex, "❌ Error al procesar pago del préstamo {PrestamoId}", prestamoId);
   return StatusCode(500, new { success = false, message = $"Error interno: {ex.Message}" });
       }
 }

        [HttpGet("{prestamoId}/historial-cuotas")]
   [Authorize(Roles = "Analista, SuperAdmin")]
        public async Task<IActionResult> GetHistorialCuotas(int prestamoId)
   {
        var historial = await _cuotaService.GetHistorialCuotasAsync(prestamoId);
        if (historial == null)
  return NotFound(new { success = false, message = "Préstamo no encontrado." });
   return Ok(new { success = true, historial });
   }

        [HttpGet("{prestamoId}/mis-cuotas")]
    [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> GetMisCuotas(int prestamoId)
        {
      var clienteId = GetUserIdFromToken();
            var resumen = await _cuotaService.GetResumenParaClienteAsync(clienteId, prestamoId);
  if (resumen == null)
           return NotFound(new { success = false, message = "Préstamo no encontrado o no te pertenece." });
            return Ok(new { success = true, resumen });
        }

   [HttpGet("historial-pagos-global")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetHistorialPagosGlobal()
        {
            var historial = await _cuotaService.GetHistorialPagosSuperAdminAsync();
            return Ok(new { success = true, historial });
    }

     // ═══════════════════════════════════════════════════════════════
        // 📦 SELECCIÓN DE PRODUCTO
        // ═══════════════════════════════════════════════════════════════

        [HttpGet("producto/{productoId}/info")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> GetProductoInfo(int productoId)
        {
 var producto = await _context.ProductosPrestamos.Where(p => p.Id == productoId && p.EsActivo == true).FirstOrDefaultAsync();
      if (producto == null)
      return NotFound(new { success = false, message = "Producto no encontrado." });

            var info = new ProductoSeleccionadoDto
            {
         ProductoId = producto.Id, Nombre = producto.Nombre, Descripcion = producto.Descripcion ?? string.Empty,
 EsProductoFijo = producto.EsProductoBase, Monto = producto.Monto, MontoMinimo = producto.MontoMinimo,
        MontoMaximo = producto.MontoMaximo, TasaInteres = producto.TasaInteres, Cuotas = producto.Cuotas,
    TipoPago = producto.TipoPago, PeriodicidadDias = producto.PeriodicidadDias, ValorCuota = producto.ValorCuotaBase,
    GananciaTotal = producto.GananciaTotal, TasaMora = producto.TasaMora,
  CamposRequeridos = producto.EsProductoBase ? new List<string> { "Motivo (opcional)" } : new List<string> { "Monto Solicitado", "Plazo", "Ingreso Mensual" },
         DocumentosRequeridos = new List<string> { "Cédula Frontal", "Cédula Reverso", "Comprobante de Ingresos" }
   };

  string descripcionMora = producto.TipoPago switch
         {
      "Diario" => $"Se aplica mora del {producto.TasaMora * 100}% por cada día de atraso",
     "Semanal" => $"Se aplica mora del {producto.TasaMora * 100}% por cada 7 días de atraso",
                "Quincenal" => $"Se aplica mora del {producto.TasaMora * 100}% por cada 15 días de atraso",
       "Mensual" => $"Se aplica mora del {producto.TasaMora * 100}% por cada 30 días de atraso",
_ => $"Se aplica mora del {producto.TasaMora * 100}% por período vencido"
            };

    return Ok(new
            {
success = true, producto = info,
     informacionMora = new
     {
         tasaMora = $"{producto.TasaMora * 100}%", tipoPago = producto.TipoPago, descripcion = descripcionMora,
          ejemplos = new
    {
          sinMora = $"Cuota de RD$ {producto.ValorCuotaBase:N2} = RD$ {producto.ValorCuotaBase:N2}",
             conMora1Periodo = $"Cuota de RD$ {producto.ValorCuotaBase:N2} + 1 período mora = RD$ {producto.ValorCuotaBase * (1 + producto.TasaMora):N2}",
      conMora2Periodos = $"Cuota de RD$ {producto.ValorCuotaBase:N2} + 2 períodos mora = RD$ {producto.ValorCuotaBase * (1 + producto.TasaMora * 2):N2}"
      }
    }
       });
        }

        // ═══════════════════════════════════════════════════════════════
     // 🚀 SOLICITUD DE PRÉSTAMO
 // ═══════════════════════════════════════════════════════════════

        [HttpPost("solicitar-fijo")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> SolicitarPrestamoFijo()
        {
  try
            {
     var userId = GetUserIdFromToken();
       if (userId <= 0)
           return Unauthorized(new { success = false, message = "Usuario no autenticado." });

  var form = await Request.ReadFormAsync();
    var productoId = int.TryParse(form["productoPrestamoId"].FirstOrDefault(), out var pid) ? pid : 0;
             var producto = await _context.ProductosPrestamos.Where(p => p.Id == productoId && p.EsActivo == true).FirstOrDefaultAsync();

          if (producto == null) return NotFound(new { success = false, message = "Producto no encontrado." });
      if (!producto.EsProductoBase) return BadRequest(new { success = false, message = "Use /api/prestamos/solicitar-personalizado" });

       var solicitud = new SolicitarPrestamoDto
            {
           ProductoPrestamoId = productoId, MontoSolicitado = producto.Monto, PlazoMeses = producto.Cuotas,
          TasaInteres = producto.TasaInteres, IngresoMensual = 0, TieneOtrasDeudas = false,
        TipoVivienda = "No especificado", EsEmprendedor = false,
   Motivo = form["motivo"].FirstOrDefault() ?? "Solicitud de préstamo",
   CedulaFrontal = form.Files.GetFile("cedulaFrontal"),
         CedulaReverso = form.Files.GetFile("cedulaReverso"),
  ComprobanteIngresos = form.Files.GetFile("comprobanteIngresos")
                };

      var (documentosValidos, mensajeDocumentos) = solicitud.ValidarDocumentosObligatorios();
     if (!documentosValidos) return BadRequest(new { success = false, message = mensajeDocumentos });

       var (success, message, prestamo) = await _prestamoService.RequestLoanAsync(userId, solicitud);
    return success ? Ok(new { success = true, message, prestamoId = prestamo!.Id }) : BadRequest(new { success = false, message });
            }
    catch (Exception ex)
         {
      _logger.LogError(ex, "❌ Error al solicitar préstamo fijo");
       return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
  }
      }

        [HttpPost("solicitar-personalizado")]
      [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> SolicitarPrestamoPersonalizado()
      {
try
     {
            var userId = GetUserIdFromToken();
        if (userId <= 0) return Unauthorized(new { success = false, message = "Usuario no autenticado." });

          var form = await Request.ReadFormAsync();
  var productoId = int.TryParse(form["productoPrestamoId"].FirstOrDefault(), out var pid) ? pid : 0;
        var producto = await _context.ProductosPrestamos.Where(p => p.Id == productoId && p.EsActivo == true).FirstOrDefaultAsync();

           if (producto == null) return NotFound(new { success = false, message = "Producto no encontrado." });

       var montoSolicitado = decimal.TryParse(form["montoSolicitado"].FirstOrDefault(), out var monto) ? monto : 0;
        var plazoMeses = int.TryParse(form["plazoMeses"].FirstOrDefault(), out var plazo) ? plazo : 0;
           var ingresoMensual = decimal.TryParse(form["ingresoMensual"].FirstOrDefault(), out var ingreso) ? ingreso : 0;

          if (montoSolicitado <= 0 || plazoMeses <= 0 || ingresoMensual <= 0)
          return BadRequest(new { success = false, message = "Campos requeridos faltantes." });

      var solicitud = new SolicitarPrestamoDto
                {
        ProductoPrestamoId = productoId, MontoSolicitado = montoSolicitado, PlazoMeses = plazoMeses,
    TasaInteres = producto.TasaInteres, IngresoMensual = ingresoMensual,
         TieneOtrasDeudas = bool.TryParse(form["tieneOtrasDeudas"].FirstOrDefault(), out var deudas) && deudas,
  TipoVivienda = form["tipoVivienda"].FirstOrDefault() ?? "No especificado",
        EsEmprendedor = bool.TryParse(form["esEmprendedor"].FirstOrDefault(), out var emp) && emp,
        DescripcionNegocio = form["descripcionNegocio"].FirstOrDefault(),
   Motivo = form["motivo"].FirstOrDefault() ?? "Solicitud de préstamo",
          CedulaFrontal = form.Files.GetFile("cedulaFrontal"),
          CedulaReverso = form.Files.GetFile("cedulaReverso"),
      ComprobanteIngresos = form.Files.GetFile("comprobanteIngresos")
    };

   var (documentosValidos, mensajeDocumentos) = solicitud.ValidarDocumentosObligatorios();
      if (!documentosValidos) return BadRequest(new { success = false, message = mensajeDocumentos });

       var (success, message, prestamo) = await _prestamoService.RequestLoanAsync(userId, solicitud);
return success ? Ok(new { success = true, message, prestamoId = prestamo!.Id }) : BadRequest(new { success = false, message });
   }
        catch (Exception ex)
  {
           _logger.LogError(ex, "❌ Error al solicitar préstamo personalizado");
    return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
     }
 }

        [HttpPost("solicitar")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> RequestLoan()
        {
  try
            {
     var userId = GetUserIdFromToken();
  if (userId <= 0) return Unauthorized(new { success = false, message = "Usuario no autenticado." });

        await ActivarProductosNulosAsync();

                var contentType = Request.ContentType?.ToLower() ?? "";
     if (!contentType.Contains("multipart/form-data"))
      return BadRequest(new { success = false, message = "Use multipart/form-data con documentos." });

         var form = await Request.ReadFormAsync();
          var productoId = int.TryParse(form["productoPrestamoId"].FirstOrDefault(), out var pid) ? pid : 0;
  var producto = await _context.ProductosPrestamos.Where(p => p.Id == productoId && p.EsActivo == true).FirstOrDefaultAsync();

       if (producto == null) return NotFound(new { success = false, message = "Producto no encontrado." });

    SolicitarPrestamoDto solicitud;
  if (producto.EsProductoBase)
        {
        solicitud = new SolicitarPrestamoDto
           {
      ProductoPrestamoId = productoId, MontoSolicitado = producto.Monto, PlazoMeses = producto.Cuotas,
 TasaInteres = producto.TasaInteres, IngresoMensual = 0, TieneOtrasDeudas = false,
     TipoVivienda = "No especificado", Motivo = form["motivo"].FirstOrDefault() ?? "Solicitud de préstamo",
          CedulaFrontal = form.Files.GetFile("cedulaFrontal"),
            CedulaReverso = form.Files.GetFile("cedulaReverso"),
         ComprobanteIngresos = form.Files.GetFile("comprobanteIngresos")
             };
        }
       else
{
     var montoSolicitado = decimal.TryParse(form["montoSolicitado"].FirstOrDefault(), out var monto) ? monto : 0;
      var plazoMeses = int.TryParse(form["plazoMeses"].FirstOrDefault(), out var plazo) ? plazo : 0;
          var ingresoMensual = decimal.TryParse(form["ingresoMensual"].FirstOrDefault(), out var ingreso) ? ingreso : 0;

     if (montoSolicitado <= 0 || plazoMeses <= 0 || ingresoMensual <= 0)
          return BadRequest(new { success = false, message = "Campos requeridos faltantes." });

        solicitud = new SolicitarPrestamoDto
         {
   ProductoPrestamoId = productoId, MontoSolicitado = montoSolicitado, PlazoMeses = plazoMeses,
   TasaInteres = producto.TasaInteres, IngresoMensual = ingresoMensual,
        TieneOtrasDeudas = bool.TryParse(form["tieneOtrasDeudas"].FirstOrDefault(), out var deudas) && deudas,
            TipoVivienda = form["tipoVivienda"].FirstOrDefault() ?? "No especificado",
           EsEmprendedor = bool.TryParse(form["esEmprendedor"].FirstOrDefault(), out var emp) && emp,
     DescripcionNegocio = form["descripcionNegocio"].FirstOrDefault(),
        Motivo = form["motivo"].FirstOrDefault() ?? "Solicitud de préstamo",
           CedulaFrontal = form.Files.GetFile("cedulaFrontal"),
           CedulaReverso = form.Files.GetFile("cedulaReverso"),
       ComprobanteIngresos = form.Files.GetFile("comprobanteIngresos")
    };
   }

          var (docsValidos, mensajeDocs) = solicitud.ValidarDocumentosObligatorios();
       if (!docsValidos) return BadRequest(new { success = false, message = mensajeDocs });

     var (success, message, prestamo) = await _prestamoService.RequestLoanAsync(userId, solicitud);
    return success
             ? Ok(new { success = true, message, prestamoId = prestamo!.Id, tipoProducto = producto.EsProductoBase ? "Fijo" : "Personalizado" })
         : BadRequest(new { success = false, message });
            }
        catch (Exception ex)
       {
 _logger.LogError(ex, "❌ Error al solicitar préstamo");
  return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
  }

        private async Task ActivarProductosNulosAsync()
        {
    var productosNulos = await _context.ProductosPrestamos.Where(p => p.EsActivo == null).ToListAsync();
       if (productosNulos.Any())
            {
          foreach (var p in productosNulos) p.EsActivo = true;
await _context.SaveChangesAsync();
        }
        }

        // ═══════════════════════════════════════════════════════════════
        // OTROS ENDPOINTS
    // ═══════════════════════════════════════════════════════════════

        [HttpPost("solicitar-simple")]
        [Authorize(Roles = "Cliente")]
      public async Task<IActionResult> RequestLoanSimple([FromBody] SolicitarPrestamoSimpleDto model)
    {
     var userId = GetUserIdFromToken();
    if (userId <= 0) return Unauthorized(new { success = false, message = "Usuario no autenticado." });

    await ActivarProductosNulosAsync();

   var solicitud = new SolicitarPrestamoDto
          {
   ProductoPrestamoId = model.ProductoPrestamoId, MontoSolicitado = model.MontoSolicitado,
    PlazoMeses = model.PlazoMeses, TasaInteres = model.TasaInteres, IngresoMensual = model.IngresoMensual,
    TieneOtrasDeudas = model.TieneOtrasDeudas, TipoVivienda = model.TipoVivienda ?? "No especificado",
                EsEmprendedor = model.EsEmprendedor, DescripcionNegocio = model.DescripcionNegocio,
         Motivo = model.Motivo ?? "Solicitud de préstamo"
            };

            var (success, message, prestamo) = await _prestamoService.RequestLoanAsync(userId, solicitud);
            return success ? Ok(new { success = true, message, prestamoId = prestamo!.Id }) : BadRequest(new { success = false, message });
        }

      [HttpPut("analizar")]
        [Authorize(Roles = "Analista, SuperAdmin")]
        public async Task<IActionResult> AnalyzeLoan([FromBody] AprobarPrestamoDto model)
        {
       var analistaId = GetUserIdFromToken();
     var (success, message, prestamo) = await _prestamoService.AnalyzeLoanAsync(analistaId, model);
 return success ? Ok(new { success = true, message, prestamoId = prestamo?.Id, estado = prestamo?.Estado }) : BadRequest(new { success = false, message });
      }

        [HttpPost("{prestamoId}/desembolsar")]
        [Authorize(Roles = "Analista, SuperAdmin")]
        public async Task<IActionResult> DisburseLoan(int prestamoId)
        {
            var (success, message) = await _prestamoService.DisburseLoanAsync(prestamoId);
  return success ? Ok(new { success = true, message }) : BadRequest(new { success = false, message });
        }

      [HttpPost("{prestamoId}/pagar")]
 [Authorize(Roles = "Cliente")]
        public IActionResult PayLoanInstallment(int prestamoId)
        {
            return BadRequest(new
      {
   success = false,
        message = "Los pagos de cuotas solo pueden ser procesados por un Analista.",
       instrucciones = "Diríjase a una sucursal o contacte a un Analista para realizar el pago."
            });
     }

  [HttpGet("mis-prestamos")]
    [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> GetMyLoans()
        {
      var loans = await _prestamoService.GetLoansByUserIdAsync(GetUserIdFromToken());
 return Ok(loans);
        }

        [HttpGet("pendientes")]
     [Authorize(Roles = "Analista, SuperAdmin")]
        public async Task<IActionResult> GetPendingLoans() => Ok(await _prestamoService.GetPendingLoansAsync());

        [HttpGet("solicitados")]
        [Authorize(Roles = "Analista, SuperAdmin")]
      public async Task<IActionResult> GetSolicitados() => Ok(await _prestamoService.GetSolicitadosAsync());

        [HttpGet("aprobados")]
      [Authorize(Roles = "Analista, SuperAdmin")]
        public async Task<IActionResult> GetAprobados() => Ok(await _prestamoService.GetAprobadosAsync());

        [HttpGet("activos/resumen")]
        [Authorize(Roles = "Analista, SuperAdmin")]
 public async Task<IActionResult> GetActiveLoansSummary()
        {
       var result = await _prestamoService.GetLoanProgressAsync();
            return result.Any() ? Ok(result) : NotFound(new { message = "No hay préstamos activos." });
        }

        [HttpGet("activos")]
        [Authorize(Roles = "Cliente, Analista, SuperAdmin")]
        public async Task<IActionResult> GetActivos()
        {
         var userId = GetUserIdFromToken();
 var role = User.FindFirstValue(ClaimTypes.Role);
            var loans = await _prestamoService.GetActivosAsync();
            if (role == "Cliente") loans = loans.Where(l => l.ClienteId == userId);
      return Ok(loans);
 }

  [HttpGet("rechazados")]
        [Authorize(Roles = "Cliente, Analista, SuperAdmin")]
        public async Task<IActionResult> GetRechazados()
        {
    var userId = GetUserIdFromToken();
 var role = User.FindFirstValue(ClaimTypes.Role);
  var loans = await _prestamoService.GetRechazadosAsync();
   if (role == "Cliente") loans = loans.Where(l => l.ClienteId == userId);
            return Ok(loans);
      }

      [HttpGet("saldados")]
        [Authorize(Roles = "Analista, SuperAdmin")]
        public async Task<IActionResult> GetSaldados()
        {
  var loans = await _prestamoService.GetSaldadosAsync();
            return Ok(new { success = true, total = loans.Count(), prestamos = loans });
        }

 [HttpGet("completados")]
      [Authorize(Roles = "Cliente, Analista, SuperAdmin")]
        public async Task<IActionResult> GetCompletados()
        {
          var userId = GetUserIdFromToken();
   var role = User.FindFirstValue(ClaimTypes.Role);
            var loans = await _prestamoService.GetSaldadosAsync();
     if (role == "Cliente") loans = loans.Where(l => l.ClienteId == userId);
    return Ok(new { success = true, total = loans.Count(), prestamos = loans });
        }

    // ═══════════════════════════════════════════════════════════════
        // 💵 ABONO A CAPITAL Y PAGO ANTICIPADO
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
     /// Obtiene el saldo detallado de todas las cuotas de un préstamo.
        /// Incluye saldo de capital, interés y mora por cada cuota.
        /// Permite al analista ver exactamente cuánto debe el cliente.
        /// </summary>
      [HttpGet("{prestamoId}/saldos")]
        [Authorize(Roles = "Analista, SuperAdmin")]
        public async Task<IActionResult> GetSaldosPrestamo(int prestamoId)
        {
          var saldos = await _cuotaService.GetSaldosPrestamoAsync(prestamoId);
    if (saldos == null)
    return NotFound(new { success = false, message = "Préstamo no encontrado." });

   return Ok(new
      {
     success = true,
                data = saldos,
     resumen = new
       {
              prestamoId = saldos.PrestamoId,
        estado = saldos.EstadoPrestamo,
                cliente = saldos.ClienteNombre,
    producto = saldos.ProductoNombre,
         capitalTotal = saldos.CapitalTotalFormateado,
 capitalPendiente = saldos.SaldoCapitalPendienteFormateado,
        interesPendiente = saldos.SaldoInteresPendienteFormateado,
         moraPendiente = saldos.SaldoMoraPendienteFormateado,
        totalPendiente = saldos.SaldoTotalPendienteFormateado,
  totalPagado = saldos.TotalPagadoFormateado,
    progreso = saldos.PorcentajePagadoFormateado,
           cuotasPagadas = saldos.CuotasPagadas,
    cuotasPendientes = saldos.CuotasPendientes,
        cuotasVencidas = saldos.CuotasVencidas
          },
       pagoAnticipado = new
         {
  penalidadPorcentaje = saldos.PorcentajePenalidadFormateado,
      penalidadEstimada = saldos.MontoPenalidadEstimadoFormateado,
     totalPagoAnticipado = saldos.TotalPagoAnticipadoFormateado,
        mensaje = $"Para saldar anticipadamente debe pagar {saldos.TotalPagoAnticipadoFormateado} (incluye penalidad de {saldos.MontoPenalidadEstimadoFormateado})"
            }
            });
        }

  /// <summary>
        /// Procesa un abono a capital.
  /// El abono se aplica en orden: 1. Mora → 2. Interés → 3. Capital
        /// </summary>
        [HttpPost("abono-capital")]
   [Authorize(Roles = "Analista")]
        public async Task<IActionResult> ProcesarAbonoCapital([FromBody] AbonoCapitalDto model)
        {
    try
    {
     var analistaId = GetUserIdFromToken();
            if (analistaId <= 0)
            return Unauthorized(new { success = false, message = "Analista no autenticado." });

         _logger.LogInformation("💰 Analista {AnalistaId} procesando abono a capital para préstamo {PrestamoId}", 
         analistaId, model.PrestamoId);

      var (success, message, resultado) = await _cuotaService.ProcesarAbonoCapitalAsync(analistaId, model);

      if (!success)
   {
       _logger.LogWarning("❌ Abono rechazado: {Message}", message);
        return BadRequest(new { success = false, message });
  }

    _logger.LogInformation("✅ Abono procesado - Préstamo #{PrestamoId}, Monto: RD$ {Monto}, Capital reducido: RD$ {Capital}",
          model.PrestamoId, model.MontoAbono, resultado!.AbonoACapital);

         return Ok(new
    {
 success = true,
         message,
             resultado = new
    {
              resultado.PrestamoId,
      resultado.TipoPago,
     montoAbono = resultado.MontoAbonoFormateado,
     distribucion = new
    {
     mora = resultado.AbonoAMoraFormateado,
          interes = resultado.AbonoAInteresFormateado,
  capital = resultado.AbonoACapitalFormateado
        },
      saldos = new
              {
             capitalAnterior = resultado.SaldoCapitalAnteriorFormateado,
           capitalActual = resultado.SaldoCapitalActualFormateado,
   capitalReducido = resultado.CapitalReducidoFormateado,
  totalPendiente = resultado.SaldoTotalPendienteFormateado
},
       cuotas = new
          {
            afectadas = resultado.CuotasAfectadas,
        pendientes = resultado.CuotasPendientes
            },
      analista = new
    {
           id = resultado.AnalistaId,
         nombre = resultado.AnalistaNombre
           },
     fecha = resultado.FechaPagoFormateada
          }
             });
            }
 catch (Exception ex)
          {
    _logger.LogError(ex, "❌ Error al procesar abono a capital");
        return StatusCode(500, new { success = false, message = $"Error interno: {ex.Message}" });
        }
        }

        /// <summary>
        /// Calcula el monto total para pago anticipado (sin ejecutar).
        /// Incluye: Capital + Interés + Mora + Penalidad
  /// </summary>
        [HttpGet("{prestamoId}/calcular-pago-anticipado")]
        [Authorize(Roles = "Analista, SuperAdmin")]
 public async Task<IActionResult> CalcularPagoAnticipado(int prestamoId)
        {
   var (success, message, calculo) = await _cuotaService.CalcularPagoAnticipadoAsync(prestamoId);

    if (!success)
             return BadRequest(new { success = false, message });

       return Ok(new
            {
   success = true,
  message,
     calculo = new
    {
   calculo!.PrestamoId,
  calculo.EstadoPrestamo,
        calculo.ProductoNombre,
         calculo.ClienteNombre,
        saldos = new
           {
       capital = calculo.CapitalPendienteFormateado,
             interes = calculo.InteresPendienteFormateado,
            mora = calculo.MoraPendienteFormateado,
            subtotal = calculo.SubtotalFormateado
  },
            penalidad = new
          {
 porcentaje = calculo.PorcentajePenalidadFormateado,
             monto = calculo.MontoPenalidadFormateado
      },
  totalAPagar = calculo.TotalAPagarFormateado,
      cuotas = new
       {
           pagadas = calculo.CuotasPagadas,
   pendientes = calculo.CuotasPendientes,
total = calculo.TotalCuotas
  },
       ahorro = calculo.AhorroInteresesFormateado,
  fechaCalculo = calculo.FechaCalculoFormateada,
 puedeRealizarPago = calculo.PuedeRealizarPago,
         instrucciones = "Para confirmar el pago, use POST /api/prestamos/pago-anticipado con confirmarPago: true"
        }
   });
        }

        /// <summary>
        /// Ejecuta el pago anticipado completo del préstamo.
   /// Aplica penalidad y cierra todas las cuotas pendientes.
        /// </summary>
        [HttpPost("pago-anticipado")]
    [Authorize(Roles = "Analista")]
        public async Task<IActionResult> ProcesarPagoAnticipado([FromBody] PagoAnticipadoDto model)
        {
 try
       {
              var analistaId = GetUserIdFromToken();
                if (analistaId <= 0)
      return Unauthorized(new { success = false, message = "Analista no autenticado." });

    // Si no está confirmando, primero mostrar el cálculo
       if (!model.ConfirmarPago)
        {
     var (calcSuccess, calcMessage, calculo) = await _cuotaService.CalcularPagoAnticipadoAsync(model.PrestamoId);
      if (!calcSuccess)
           return BadRequest(new { success = false, message = calcMessage });

       return Ok(new
 {
              success = true,
requiereConfirmacion = true,
         message = $"Para confirmar el pago anticipado de {calculo!.TotalAPagarFormateado}, envíe la solicitud con confirmarPago: true",
  calculo = new
             {
        calculo.PrestamoId,
         capitalPendiente = calculo.CapitalPendienteFormateado,
            interesPendiente = calculo.InteresPendienteFormateado,
     moraPendiente = calculo.MoraPendienteFormateado,
    penalidad = calculo.MontoPenalidadFormateado,
        penalidadPorcentaje = calculo.PorcentajePenalidadFormateado,
           totalAPagar = calculo.TotalAPagarFormateado,
            cuotasPendientes = calculo.CuotasPendientes
             }
    });
       }

       _logger.LogInformation("💰 Analista {AnalistaId} procesando pago anticipado para préstamo {PrestamoId}", 
     analistaId, model.PrestamoId);

     var (success, message, resultado) = await _cuotaService.ProcesarPagoAnticipadoAsync(analistaId, model);

    if (!success)
      {
        _logger.LogWarning("❌ Pago anticipado rechazado: {Message}", message);
 return BadRequest(new { success = false, message });
        }

        _logger.LogInformation("✅ Pago anticipado procesado - Préstamo #{PrestamoId}, Total: RD$ {Total}",
         model.PrestamoId, resultado!.TotalPagado);

  return Ok(new
         {
        success = true,
  message,
     resultado = new
           {
       resultado.PrestamoId,
       resultado.TipoPago,
       desglose = new
          {
     capital = resultado.CapitalPagadoFormateado,
        interes = resultado.InteresPagadoFormateado,
   mora = resultado.MoraPagadaFormateado,
   penalidad = resultado.PenalidadPagadaFormateado,
        total = resultado.TotalPagadoFormateado
   },
              estadoPrestamo = new
          {
    anterior = resultado.EstadoPrestamoAnterior,
   nuevo = resultado.EstadoPrestamoNuevo
     },
      cuotasCanceladas = resultado.CuotasCanceladas,
            analista = new
       {
         id = resultado.AnalistaId,
              nombre = resultado.AnalistaNombre
      },
fecha = resultado.FechaPagoFormateada
   }
     });
        }
     catch (Exception ex)
      {
   _logger.LogError(ex, "❌ Error al procesar pago anticipado");
                return StatusCode(500, new { success = false, message = $"Error interno: {ex.Message}" });
        }
    }

        // ═══════════════════════════════════════════════════════════════
        // CONSULTAS DE CUOTAS
        // ═══════════════════════════════════════════════════════════════

        [HttpGet("{prestamoId}/cuotas")]
        [Authorize(Roles = "Cliente, Analista, SuperAdmin")]
     public async Task<IActionResult> GetLoanCuotas(int prestamoId)
  {
            var detalles = await _prestamoService.GetLoanDetailsAsync(prestamoId);
   return detalles == null ? NotFound(new { message = "Préstamo no encontrado" }) : Ok(detalles.PlanPagos);
}

        [HttpGet("{prestamoId}/cuotas/resumen")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> GetCuotasResumen(int prestamoId)
 {
            var resumen = await _prestamoService.GetPagosResumenAsync(GetUserIdFromToken(), prestamoId);
            return resumen == null ? NotFound(new { message = "Préstamo no encontrado" }) : Ok(resumen);
    }

        [HttpGet("{prestamoId}/documentos")]
        [Authorize(Roles = "Analista, SuperAdmin")]
 public async Task<IActionResult> GetPrestamoDocumentos(int prestamoId)
        {
       var detalles = await _prestamoService.GetLoanDetailsAsync(prestamoId);
   if (detalles == null) return NotFound(new { success = false, message = "Préstamo no encontrado" });
       return Ok(new { success = true, prestamoId, documentos = detalles.Documentos ?? new List<DocumentoDto>() });
  }

        [HttpPost("{prestamoId}/documentos")]
    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> SubirDocumentos(int prestamoId, [FromForm] SubirDocumentosDto model)
        {
            var userId = GetUserIdFromToken();
  var prestamo = await _prestamoService.GetLoanDetailsAsync(prestamoId);

    if (prestamo == null) return NotFound(new { success = false, message = "Préstamo no encontrado" });
     if (prestamo.ClienteId != userId) return Unauthorized(new { success = false, message = "No tienes permiso" });
            if (prestamo.Estado != "Solicitado") return BadRequest(new { success = false, message = "Solo préstamos en estado 'Solicitado'" });

      var archivos = new List<(string tipo, IFormFile archivo)>();
        if (model.CedulaFrontal != null) archivos.Add(("CedulaFrontal", model.CedulaFrontal));
            if (model.CedulaReverso != null) archivos.Add(("CedulaReverso", model.CedulaReverso));
            if (model.ComprobanteIngresos != null) archivos.Add(("ComprobanteIngresos", model.ComprobanteIngresos));

  return Ok(new { success = true, message = $"Se procesaron {archivos.Count} documentos" });
        }

        [HttpGet("{prestamoId}/detalle")]
        [Authorize(Roles = "Analista, SuperAdmin, Cliente")]
        public async Task<IActionResult> GetPrestamoDetalle(int prestamoId)
      {
            var userId = GetUserIdFromToken();
          var role = User.FindFirstValue(ClaimTypes.Role);
            var detalles = await _prestamoService.GetLoanDetailsAsync(prestamoId);

  if (detalles == null) return NotFound(new { success = false, message = "Préstamo no encontrado" });
            if (role == "Cliente" && detalles.ClienteId != userId) return Unauthorized(new { success = false, message = "No tienes permiso" });

    return Ok(new { success = true, prestamo = detalles });
        }
    }

    public class SubirDocumentosDto
    {
        public IFormFile? CedulaFrontal { get; set; }
     public IFormFile? CedulaReverso { get; set; }
        public IFormFile? ComprobanteIngresos { get; set; }
    }
}

