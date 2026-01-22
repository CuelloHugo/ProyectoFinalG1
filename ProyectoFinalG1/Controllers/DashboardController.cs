using Datos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servicios.Dto;
using System.Security.Claims;

namespace ProyectoFinalG1.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
private readonly ILogger<DashboardController> _logger;

  public DashboardController(ApplicationDbContext context, ILogger<DashboardController> logger)
        {
      _context = context;
            _logger = logger;
     }

        private int GetUserIdFromToken() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        // ???????????????????????????????????????????????????????????????????????
        // RESUMEN PRINCIPAL DEL DASHBOARD
      // GET /api/dashboard/resumen
        // ???????????????????????????????????????????????????????????????????????
[HttpGet("resumen")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetResumen()
     {
          try
  {
       var userId = GetUserIdFromToken();
    var hoy = DateTime.UtcNow.Date;

      // Métricas Financieras
     var carteraActiva = await _context.Prestamos
  .Where(p => p.Estado == "Activo")
             .SumAsync(p => p.MontoAprobado);

         var fondoGlobal = await _context.FondoGlobal
     .Select(f => f.SaldoActual)
         .FirstOrDefaultAsync();

       var miCartera = await _context.CarterasVirtuales
    .Where(c => c.UsuarioId == userId)
       .Select(c => c.Saldo)
        .FirstOrDefaultAsync();

    // ???????????????????????????????????????????????????????????????
          // DESGLOSE DE INGRESOS RECUPERADOS
   // ???????????????????????????????????????????????????????????????
    
       // Capital recuperado (suma de MontoPrincipal de cuotas pagadas)
    var capitalRecuperado = await _context.Cuotas
                    .Where(c => c.Estado == "Pagada" || c.Estado == "Pagada con Mora")
   .SumAsync(c => c.MontoPrincipal);
     
        // Intereses cobrados (suma de MontoInteres de cuotas pagadas)
     var interesesCobrados = await _context.Cuotas
             .Where(c => c.Estado == "Pagada" || c.Estado == "Pagada con Mora")
     .SumAsync(c => c.MontoInteres);
   
           // Mora cobrada
          var moraCobrada = await _context.Cuotas
       .Where(c => c.Estado == "Pagada con Mora")
         .SumAsync(c => c.MontoMoraAcumulada);

                // Total recaudado (suma de todos los pagos)
    var totalRecaudado = await _context.Cuotas.SumAsync(c => c.MontoPagado);
                
     var gananciasTotales = await _context.Prestamos
      .Where(p => p.Estado == "Activo" || p.Estado == "Saldado")
   .SumAsync(p => p.GananciaTotalFija);
  
var moraTotal = await _context.Cuotas.SumAsync(c => c.MontoMoraAcumulada);

        // Total desembolsado
      var totalDesembolsado = await _context.Prestamos
        .Where(p => p.FechaDesembolso != null)
    .SumAsync(p => p.MontoAprobado);

  // ???????????????????????????????????????????????????????????????
                // MÉTRICAS DEL DÍA
        // ???????????????????????????????????????????????????????????????
       
        var pagosHoy = await _context.Cuotas
 .Where(c => c.FechaPagoReal != null && c.FechaPagoReal.Value.Date == hoy)
            .SumAsync(c => c.MontoPagado);
       
           var desembolsosHoy = await _context.Prestamos
   .Where(p => p.FechaDesembolso != null && p.FechaDesembolso.Value.Date == hoy)
          .SumAsync(p => p.MontoAprobado);
             
       var cuotasPagadasHoy = await _context.Cuotas
        .CountAsync(c => c.FechaPagoReal != null && c.FechaPagoReal.Value.Date == hoy);

    // Contadores
       var prestamosActivos = await _context.Prestamos.CountAsync(p => p.Estado == "Activo");
        var prestamosCompletados = await _context.Prestamos.CountAsync(p => p.Estado == "Saldado");
    var pendientesDesembolso = await _context.Prestamos.CountAsync(p => p.Estado == "Aprobado");
       var solicitudesPendientes = await _context.Prestamos.CountAsync(p => p.Estado == "Solicitado");
  var prestamosRechazados = await _context.Prestamos.CountAsync(p => p.Estado == "Rechazado");

  var totalUsuarios = await _context.Users.CountAsync();
   var totalClientes = await _context.UserRoles
       .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, r.Name })
    .CountAsync(x => x.Name == "Cliente");
      var totalAnalistas = await _context.UserRoles
       .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, r.Name })
   .CountAsync(x => x.Name == "Analista");

         var ticketsAbiertos = await _context.TicketsSoporte
   .CountAsync(t => t.Estado == "Abierto" || t.Estado == "EnProceso");
        var productosActivos = await _context.ProductosPrestamos
             .CountAsync(p => p.EsActivo == true || p.EsActivo == null);

      // Cuotas
       var cuotasPagadas = await _context.Cuotas
        .CountAsync(c => c.Estado == "Pagada" || c.Estado == "Pagada con Mora");
    var cuotasPendientes = await _context.Cuotas
          .CountAsync(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora");
        var cuotasVencidas = await _context.Cuotas
     .CountAsync(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora" && c.FechaVencimiento < DateTime.UtcNow);

    // ???????????????????????????????????????????????????????????????
     // TASAS Y PROMEDIOS - Mejorado para incluir todos los préstamos
        // ???????????????????????????????????????????????????????????????

        // Préstamos con desembolso (activos + saldados) para calcular tasa promedio real
        var prestamosConDesembolso = await _context.Prestamos
            .Where(p => p.Estado == "Activo" || p.Estado == "Saldado")
            .Select(p => new { p.TasaInteresAplicada, p.MontoAprobado })
   .ToListAsync();

      // Tasa promedio simple (todos los préstamos activos + saldados)
      var tasaPromedio = prestamosConDesembolso.Count > 0
     ? prestamosConDesembolso.Average(p => p.TasaInteresAplicada)
          : 0;

  // Tasa ponderada por monto (más precisa)
        var totalMontoDesembolsado = prestamosConDesembolso.Sum(p => p.MontoAprobado);
        var tasaPonderada = totalMontoDesembolsado > 0
            ? prestamosConDesembolso.Sum(p => p.TasaInteresAplicada * p.MontoAprobado) / totalMontoDesembolsado
  : 0;

        // Tasa mínima y máxima
      var tasaMinima = prestamosConDesembolso.Count > 0 ? prestamosConDesembolso.Min(p => p.TasaInteresAplicada) : 0;
        var tasaMaxima = prestamosConDesembolso.Count > 0 ? prestamosConDesembolso.Max(p => p.TasaInteresAplicada) : 0;

      // Monto promedio de préstamos
      var montoPromedio = prestamosConDesembolso.Count > 0
 ? prestamosConDesembolso.Average(p => p.MontoAprobado)
            : 0;

      var resumen = new DashboardResumenDto
      {
     // Métricas financieras principales
      CarteraActiva = carteraActiva,
         FondoGlobal = fondoGlobal,
        MiCarteraPersonal = miCartera,
  TotalRecaudado = totalRecaudado,
             GananciasTotales = gananciasTotales,
   MoraTotal = moraTotal,
    TotalDesembolsado = totalDesembolsado,
      
   // Desglose de ingresos recuperados
 CapitalRecuperado = capitalRecuperado,
        InteresesCobrados = interesesCobrados,
    MoraCobrada = moraCobrada,
   
      // Métricas del día
        PagosHoy = pagosHoy,
   DesembolsosHoy = desembolsosHoy,
     CuotasPagadasHoy = cuotasPagadasHoy,
 
   // Contadores de préstamos
        PrestamosActivos = prestamosActivos,
       PrestamosCompletados = prestamosCompletados,
       PendientesDesembolso = pendientesDesembolso,
    SolicitudesPendientes = solicitudesPendientes,
   PrestamosRechazados = prestamosRechazados,
  
         // Contadores de usuarios
         UsuariosRegistrados = totalUsuarios,
 TotalClientes = totalClientes,
         TotalAnalistas = totalAnalistas,
     TicketsAbiertos = ticketsAbiertos,
  ProductosActivos = productosActivos,
     
  // Cuotas
  CuotasPagadas = cuotasPagadas,
    CuotasPendientes = cuotasPendientes,
          CuotasVencidas = cuotasVencidas,
        
      // Tasas y promedios - Mejorado
      TasaPromedio = Math.Round(tasaPromedio, 2),
      TasaPonderada = Math.Round(tasaPonderada, 2),
  TasaMinima = Math.Round(tasaMinima, 2),
  TasaMaxima = Math.Round(tasaMaxima, 2),
    MontoPromedio = Math.Round(montoPromedio, 2)
     };

         return Ok(new { success = true, data = resumen });
   }
            catch (Exception ex)
  {
    _logger.LogError(ex, "Error obteniendo resumen del dashboard");
    return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
}
      }

        // ???????????????????????????????????????????????????????????????????????
        // PRÉSTAMOS COMPLETADOS (SALDADOS)
        // GET /api/dashboard/prestamos-completados
        // ???????????????????????????????????????????????????????????????????????
     [HttpGet("prestamos-completados")]
     [Authorize(Roles = "SuperAdmin, Analista")]
  public async Task<IActionResult> GetPrestamosCompletados()
   {
            var prestamos = await _context.Prestamos
 .AsNoTracking()
                .Where(p => p.Estado == "Saldado")
         .Include(p => p.Usuario)
       .Include(p => p.ProductoPrestamo)
     .Include(p => p.Cuotas)
.OrderByDescending(p => p.FechaDesembolso)
     .Select(p => new
{
          p.Id,
  Cliente = new
    {
        Id = p.Usuario!.Id,
             Nombre = $"{p.Usuario.Nombre} {p.Usuario.Apellido}".Trim(),
      Email = p.Usuario.Email
     },
       Producto = p.ProductoPrestamo!.Nombre,
          p.MontoAprobado,
   MontoAprobadoFormateado = $"RD$ {p.MontoAprobado:N2}",
    p.TasaInteresAplicada,
     TasaFormateada = $"{p.TasaInteresAplicada}%",

        // CAMBIO: Usar el plazo en meses de la entidad Prestamo
        // Plazo en meses
        PlazoMeses = p.PlazoMeses,

        // CAMBIO: Usar la fecha de solicitud en vez de aprobación
        // Fecha de solicitud
        FechaSolicitud = p.FechaSolicitud,

        // CAMBIO: Nueva propiedad para la fecha de inicio del préstamo
        // Fecha de inicio
        FechaInicio = p.FechaDesembolso,

              p.FechaDesembolso,
          TotalPagado = p.Cuotas.Sum(c => c.MontoPagado),
          TotalPagadoFormateado = $"RD$ {p.Cuotas.Sum(c => c.MontoPagado):N2}",
       MoraTotal = p.Cuotas.Sum(c => c.MontoMoraAcumulada),
     MoraTotalFormateado = $"RD$ {p.Cuotas.Sum(c => c.MontoMoraAcumulada):N2}",
         GananciaObtenida = p.GananciaTotalFija,
            GananciaFormateada = $"RD$ {p.GananciaTotalFija:N2}",
         CuotasTotales = p.Cuotas.Count
       })
           .ToListAsync();

          var resumen = new
            {
  totalPrestamos = prestamos.Count,
        totalDesembolsado = prestamos.Sum(p => p.MontoAprobado),
  totalDesembolsadoFormateado = $"RD$ {prestamos.Sum(p => p.MontoAprobado):N2}",
 totalRecuperado = prestamos.Sum(p => p.TotalPagado),
  totalRecuperadoFormateado = $"RD$ {prestamos.Sum(p => p.TotalPagado):N2}",
   gananciaTotal = prestamos.Sum(p => p.GananciaObtenida),
    gananciaTotalFormateada = $"RD$ {prestamos.Sum(p => p.GananciaObtenida):N2}",
 moraRecaudada = prestamos.Sum(p => p.MoraTotal),
   moraRecaudadaFormateada = $"RD$ {prestamos.Sum(p => p.MoraTotal):N2}"
            };

       return Ok(new { success = true, resumen, prestamos });
  }

        // ???????????????????????????????????????????????????????????????????????
 // REPORTES Y ANÁLISIS FINANCIERO
    // GET /api/dashboard/reportes
        // ???????????????????????????????????????????????????????????????????????
        [HttpGet("reportes")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetReportesFinancieros([FromQuery] string periodo = "mes")
        {
     DateTime fechaInicio;
  DateTime fechaFin = DateTime.UtcNow;

            switch (periodo.ToLower())
            {
     case "hoy":
        fechaInicio = DateTime.UtcNow.Date;
 break;
       case "semana":
  fechaInicio = DateTime.UtcNow.AddDays(-7);
          break;
                case "mes":
          fechaInicio = DateTime.UtcNow.AddMonths(-1);
            break;
         case "trimestre":
 fechaInicio = DateTime.UtcNow.AddMonths(-3);
break;
 case "año":
          fechaInicio = DateTime.UtcNow.AddYears(-1);
     break;
       case "todo":
      fechaInicio = DateTime.MinValue;
     break;
      default:
     fechaInicio = DateTime.UtcNow.AddMonths(-1);
         break;
 }

            // INGRESOS: Pagos de cuotas recibidos
            var ingresos = await _context.Cuotas
      .Where(c => c.FechaPagoReal != null && c.FechaPagoReal >= fechaInicio)
             .SumAsync(c => c.MontoPagado);

            var ingresosInteres = await _context.Cuotas
           .Where(c => c.FechaPagoReal != null && c.FechaPagoReal >= fechaInicio)
  .SumAsync(c => c.MontoInteres);

    var ingresosMora = await _context.Cuotas
         .Where(c => c.FechaPagoReal != null && c.FechaPagoReal >= fechaInicio)
        .SumAsync(c => c.MontoMoraAcumulada);

            // EGRESOS: Desembolsos realizados
            var egresos = await _context.Prestamos
       .Where(p => p.FechaDesembolso != null && p.FechaDesembolso >= fechaInicio)
                .SumAsync(p => p.MontoAprobado);

            // Balance
       var balanceNeto = ingresos - egresos;

          // Estadísticas adicionales
            var prestamosDesembolsados = await _context.Prestamos
        .CountAsync(p => p.FechaDesembolso != null && p.FechaDesembolso >= fechaInicio);

            var prestamosCompletados = await _context.Prestamos
   .CountAsync(p => p.Estado == "Saldado" && p.FechaDesembolso != null && p.FechaDesembolso >= fechaInicio);

  var cuotasPagadas = await _context.Cuotas
       .CountAsync(c => c.FechaPagoReal != null && c.FechaPagoReal >= fechaInicio);

          var cuotasVencidas = await _context.Cuotas
      .CountAsync(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora" && c.FechaVencimiento < DateTime.UtcNow);

        return Ok(new
  {
          success = true,
      periodo,
     fechaInicio,
       fechaFin,
        financiero = new
              {
           totalIngresos = ingresos,
         totalIngresosFormateado = $"RD$ {ingresos:N2}",
                ingresosInteres,
          ingresosInteresFormateado = $"RD$ {ingresosInteres:N2}",
  ingresosMora,
             ingresosMoraFormateado = $"RD$ {ingresosMora:N2}",
  totalEgresos = egresos,
 totalEgresosFormateado = $"RD$ {egresos:N2}",
 balanceNeto,
   balanceNetoFormateado = $"RD$ {balanceNeto:N2}",
           esPositivo = balanceNeto >= 0
    },
  estadisticas = new
                {
       prestamosDesembolsados,
  prestamosCompletados,
        cuotasPagadas,
       cuotasVencidas
                }
            });
  }

     // ???????????????????????????????????????????????????????????????????????
        // MI CARTERA PERSONAL (SuperAdmin)
   // GET /api/dashboard/mi-cartera
        // ???????????????????????????????????????????????????????????????????????
    [HttpGet("mi-cartera")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetMiCartera()
        {
          var userId = GetUserIdFromToken();

     var cartera = await _context.CarterasVirtuales
                .Include(c => c.Usuario)
    .FirstOrDefaultAsync(c => c.UsuarioId == userId);

          if (cartera == null)
            {
          return NotFound(new
        {
        success = false,
        tieneCartera = false,
                message = "No tienes cartera virtual. Usa POST /api/carteras/crear"
       });
  }

     // Historial de transferencias de la cartera
            var transferencias = await _context.Transferencias
         .AsNoTracking()
    .Where(t => t.CarteraVirtualOrigenId == cartera.Id || t.CarteraVirtualDestinoId == cartera.Id)
        .OrderByDescending(t => t.Fecha)
        .Take(20)
       .Select(t => new
          {
         t.Id,
      t.Monto,
 MontoFormateado = $"RD$ {t.Monto:N2}",
          t.Fecha,
       t.Descripcion,
         Tipo = t.CarteraVirtualDestinoId == cartera.Id ? "Entrada" : "Salida",
     EsEntrada = t.CarteraVirtualDestinoId == cartera.Id,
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
   tieneCartera = true,
    cartera = new
     {
              id = cartera.Id,
            numero = cartera.NumeroCarteraVirtual,
          saldo = cartera.Saldo,
           saldoFormateado = $"RD$ {cartera.Saldo:N2}",
        propietario = cartera.Usuario?.Email
      },
  resumen = new
      {
   totalEntradas,
          totalEntradasFormateado = $"RD$ {totalEntradas:N2}",
                    totalSalidas,
     totalSalidasFormateado = $"RD$ {totalSalidas:N2}",
    cantidadMovimientos = transferencias.Count
      },
      historial = transferencias
     });
        }

        // ???????????????????????????????????????????????????????????????????????
        // HISTORIAL COMPLETO DE OPERACIONES DEL SISTEMA
  // GET /api/dashboard/historial-operaciones
        // ???????????????????????????????????????????????????????????????????????
        [HttpGet("historial-operaciones")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetHistorialOperaciones([FromQuery] int limite = 50)
        {
         // Desembolsos
            var desembolsos = await _context.Prestamos
            .AsNoTracking()
       .Where(p => p.FechaDesembolso != null)
    .Include(p => p.Usuario)
           .OrderByDescending(p => p.FechaDesembolso)
       .Take(limite)
     .Select(p => new
         {
     Tipo = "Desembolso",
Fecha = p.FechaDesembolso,
  Monto = p.MontoAprobado,
     MontoFormateado = $"RD$ {p.MontoAprobado:N2}",
  Descripcion = $"Desembolso préstamo #{p.Id} a {p.Usuario!.Nombre} {p.Usuario.Apellido}",
           Cliente = p.Usuario.Email,
      EsIngreso = false
              })
                .ToListAsync();

 // Pagos recibidos
  var pagos = await _context.Cuotas
        .AsNoTracking()
       .Where(c => c.FechaPagoReal != null)
             .Include(c => c.Prestamo).ThenInclude(p => p!.Usuario)
         .OrderByDescending(c => c.FechaPagoReal)
        .Take(limite)
           .Select(c => new
       {
          Tipo = "Pago de Cuota",
         Fecha = c.FechaPagoReal,
   Monto = c.MontoPagado,
                MontoFormateado = $"RD$ {c.MontoPagado:N2}",
       Descripcion = $"Pago cuota #{c.NumeroCuota} préstamo #{c.PrestamoId}",
  Cliente = c.Prestamo!.Usuario!.Email,
     EsIngreso = true
         })
      .ToListAsync();

   // Combinar y ordenar
          var operaciones = desembolsos
              .Concat(pagos)
             .OrderByDescending(o => o.Fecha)
                .Take(limite)
           .ToList();

            var resumen = new
            {
           totalDesembolsos = desembolsos.Sum(d => d.Monto),
                totalDesembolsosFormateado = $"RD$ {desembolsos.Sum(d => d.Monto):N2}",
      totalPagos = pagos.Sum(p => p.Monto),
          totalPagosFormateado = $"RD$ {pagos.Sum(p => p.Monto):N2}",
      cantidadOperaciones = operaciones.Count
   };

            return Ok(new { success = true, resumen, operaciones });
        }

     // ???????????????????????????????????????????????????????????????????????
        // MÉTRICAS FINANCIERAS RÁPIDAS
  // GET /api/dashboard/financiero
        // ???????????????????????????????????????????????????????????????????????
        [HttpGet("financiero")]
        [Authorize(Roles = "SuperAdmin, Analista")]
        public async Task<IActionResult> GetMetricasFinancieras()
        {
            var userId = GetUserIdFromToken();

          var carteraActiva = await _context.Prestamos
    .Where(p => p.Estado == "Activo")
 .SumAsync(p => p.MontoAprobado);

    var fondoGlobal = await _context.FondoGlobal
  .Select(f => f.SaldoActual)
                .FirstOrDefaultAsync();

     var miCartera = await _context.CarterasVirtuales
      .Where(c => c.UsuarioId == userId)
     .Select(c => c.Saldo)
 .FirstOrDefaultAsync();

         var totalRecaudado = await _context.Cuotas.SumAsync(c => c.MontoPagado);
    var totalDesembolsado = await _context.Prestamos
                .Where(p => p.Estado == "Activo" || p.Estado == "Saldado")
      .SumAsync(p => p.MontoAprobado);

          return Ok(new
          {
      success = true,
                carteraActiva,
            carteraActivaFormateada = $"RD$ {carteraActiva:N2}",
            fondoGlobal,
        fondoGlobalFormateado = $"RD$ {fondoGlobal:N2}",
             miCarteraPersonal = miCartera,
       miCarteraFormateada = $"RD$ {miCartera:N2}",
   totalRecaudado,
      totalRecaudadoFormateado = $"RD$ {totalRecaudado:N2}",
     totalDesembolsado,
       totalDesembolsadoFormateado = $"RD$ {totalDesembolsado:N2}"
    });
        }

        // ???????????????????????????????????????????????????????????????????????
        // CONTADORES RÁPIDOS
        // GET /api/dashboard/contadores
        // ???????????????????????????????????????????????????????????????????????
        [HttpGet("contadores")]
        [Authorize(Roles = "SuperAdmin, Analista")]
        public async Task<IActionResult> GetContadores()
    {
     return Ok(new
  {
         success = true,
       prestamosActivos = await _context.Prestamos.CountAsync(p => p.Estado == "Activo"),
    prestamosCompletados = await _context.Prestamos.CountAsync(p => p.Estado == "Saldado"),
             solicitudesPendientes = await _context.Prestamos.CountAsync(p => p.Estado == "Solicitado"),
       pendientesDesembolso = await _context.Prestamos.CountAsync(p => p.Estado == "Aprobado"),
      prestamosRechazados = await _context.Prestamos.CountAsync(p => p.Estado == "Rechazado"),
       ticketsAbiertos = await _context.TicketsSoporte.CountAsync(t => t.Estado == "Abierto" || t.Estado == "EnProceso"),
            usuariosRegistrados = await _context.Users.CountAsync(),
                productosActivos = await _context.ProductosPrestamos.CountAsync(p => p.EsActivo == true || p.EsActivo == null)
            });
        }

        // ???????????????????????????????????????????????????????????????????????
        // FONDO GLOBAL
 // GET /api/dashboard/fondo-global
        // ???????????????????????????????????????????????????????????????????????
        [HttpGet("fondo-global")]
        [Authorize(Roles = "SuperAdmin")]
      public async Task<IActionResult> GetFondoGlobal()
        {
  var fondo = await _context.FondoGlobal.FirstOrDefaultAsync();

            if (fondo == null)
 {
        return NotFound(new { success = false, message = "Fondo Global no inicializado." });
        }

            var hoy = DateTime.UtcNow.Date;

        var desembolsosHoy = await _context.Prestamos
  .Where(p => p.FechaDesembolso != null && p.FechaDesembolso.Value.Date == hoy)
     .SumAsync(p => p.MontoAprobado);

            var pagosHoy = await _context.Cuotas
    .Where(c => c.FechaPagoReal != null && c.FechaPagoReal.Value.Date == hoy)
       .SumAsync(c => c.MontoPagado);

            return Ok(new
{
                success = true,
      saldoActual = fondo.SaldoActual,
      saldoFormateado = $"RD$ {fondo.SaldoActual:N2}",
    fechaActualizacion = fondo.FechaUltimaActualizacion,
                movimientosHoy = new
       {
      desembolsos = desembolsosHoy,
         desembolsosFormateado = $"RD$ {desembolsosHoy:N2}",
      pagosRecibidos = pagosHoy,
     pagosFormateado = $"RD$ {pagosHoy:N2}"
          }
            });
  }

// ???????????????????????????????????????????????????????????????
        // ?? CORREGIR ESTADOS DE PRÉSTAMOS
    // GET /api/dashboard/corregir-estados
        // ???????????????????????????????????????????????????????????????
        [HttpGet("corregir-estados")]
   [Authorize(Roles = "SuperAdmin")]
 public async Task<IActionResult> CorregirEstadosPrestamos()
   {
   try
       {
     // Buscar préstamos activos con todas las cuotas pagadas
     var prestamosParaCorregir = await _context.Prestamos
        .Include(p => p.Cuotas)
   .Where(p => p.Estado == "Activo")
      .ToListAsync();

 var corregidos = new List<object>();

   foreach (var prestamo in prestamosParaCorregir)
   {
 if (prestamo.Cuotas.Count > 0)
  {
  var todasPagadas = prestamo.Cuotas.All(c => 
  c.Estado == "Pagada" || c.Estado == "Pagada con Mora");

      if (todasPagadas)
    {
prestamo.Estado = "Saldado";
    corregidos.Add(new
   {
    prestamoId = prestamo.Id,
  estadoAnterior = "Activo",
       estadoNuevo = "Saldado",
        cuotasTotales = prestamo.Cuotas.Count,
cuotasPagadas = prestamo.Cuotas.Count
     });
        }
        }
    }

 if (corregidos.Count > 0)
   {
   await _context.SaveChangesAsync();
     }

    // Obtener resumen actual
   var resumen = new
     {
     solicitados = await _context.Prestamos.CountAsync(p => p.Estado == "Solicitado"),
          aprobados = await _context.Prestamos.CountAsync(p => p.Estado == "Aprobado"),
    activos = await _context.Prestamos.CountAsync(p => p.Estado == "Activo"),
      saldados = await _context.Prestamos.CountAsync(p => p.Estado == "Saldado"),
    rechazados = await _context.Prestamos.CountAsync(p => p.Estado == "Rechazado"),
 total = await _context.Prestamos.CountAsync()
  };

            return Ok(new
  {
      success = true,
      message = corregidos.Count > 0 
     ? $"Se corrigieron {corregidos.Count} préstamos a estado 'Saldado'"
    : "No hay préstamos que corregir",
 prestamosCorregidos = corregidos.Count,
     detalles = corregidos,
           resumenActual = resumen
       });
  }
   catch (Exception ex)
    {
     _logger.LogError(ex, "Error corrigiendo estados de préstamos");
     return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
 }
  }

        // ???????????????????????????????????????????????????????????????
        // ?? HISTORIAL COMPLETO DE PRÉSTAMOS (TODOS LOS ESTADOS)
 // GET /api/dashboard/historial-prestamos
      // ???????????????????????????????????????????????????????????????
        [HttpGet("historial-prestamos")]
     [Authorize(Roles = "SuperAdmin, Analista")]
   public async Task<IActionResult> GetHistorialPrestamos([FromQuery] string? estado = null)
 {
            var query = _context.Prestamos
 .AsNoTracking()
     .Include(p => p.Usuario)
  .Include(p => p.ProductoPrestamo)
   .Include(p => p.Cuotas)
     .AsQueryable();

if (!string.IsNullOrEmpty(estado))
  {
         query = query.Where(p => p.Estado == estado);
    }

   var prestamos = await query
   .OrderByDescending(p => p.FechaSolicitud)
 .Select(p => new
     {
    p.Id,
        p.Estado,
Cliente = new
        {
Id = p.Usuario!.Id,
        Nombre = $"{p.Usuario.Nombre} {p.Usuario.Apellido}".Trim(),
     Email = p.Usuario.Email
      },
        Producto = p.ProductoPrestamo!.Nombre,
  p.MontoSolicitado,
  MontoSolicitadoFormateado = $"RD$ {p.MontoSolicitado:N2}",
  p.MontoAprobado,
     MontoAprobadoFormateado = $"RD$ {p.MontoAprobado:N2}",
 p.TasaInteresAplicada,
           TasaFormateada = $"{p.TasaInteresAplicada}%",
         p.PlazoMeses,
      p.FechaSolicitud,
   p.FechaAprobacion,
 p.FechaDesembolso,
     TotalCuotas = p.Cuotas.Count,
      CuotasPagadas = p.Cuotas.Count(c => c.Estado == "Pagada" || c.Estado == "Pagada con Mora"),
TotalPagado = p.Cuotas.Sum(c => c.MontoPagado),
         TotalPagadoFormateado = $"RD$ {p.Cuotas.Sum(c => c.MontoPagado):N2}",
         MoraTotal = p.Cuotas.Sum(c => c.MontoMoraAcumulada),
    MoraTotalFormateado = $"RD$ {p.Cuotas.Sum(c => c.MontoMoraAcumulada):N2}"
         })
     .ToListAsync();

  var resumen = new
   {
       total = prestamos.Count,
 porEstado = new
       {
   solicitados = prestamos.Count(p => p.Estado == "Solicitado"),
 aprobados = prestamos.Count(p => p.Estado == "Aprobado"),
      activos = prestamos.Count(p => p.Estado == "Activo"),
saldados = prestamos.Count(p => p.Estado == "Saldado"),
        rechazados = prestamos.Count(p => p.Estado == "Rechazado")
           },
         totalDesembolsado = prestamos.Sum(p => p.MontoAprobado),
     totalDesembolsadoFormateado = $"RD$ {prestamos.Sum(p => p.MontoAprobado):N2}",
   totalRecuperado = prestamos.Sum(p => p.TotalPagado),
      totalRecuperadoFormateado = $"RD$ {prestamos.Sum(p => p.TotalPagado):N2}"
  };

 return Ok(new { success = true, resumen, prestamos });
  }

        // ???????????????????????????????????????????????????????????????
        // ?? HISTORIAL DE INGRESOS RECUPERADOS
        // GET /api/dashboard/ingresos
        // ???????????????????????????????????????????????????????????????
   [HttpGet("ingresos")]
   [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> GetIngresosRecuperados([FromQuery] string periodo = "mes", [FromQuery] int limite = 100)
        {
        try
        {
         DateTime fechaInicio;
             DateTime fechaFin = DateTime.UtcNow;

             switch (periodo.ToLower())
           {
        case "hoy":
     fechaInicio = DateTime.UtcNow.Date;
     break;
    case "semana":
     fechaInicio = DateTime.UtcNow.AddDays(-7);
      break;
       case "mes":
       fechaInicio = DateTime.UtcNow.AddMonths(-1);
           break;
        case "trimestre":
     fechaInicio = DateTime.UtcNow.AddMonths(-3);
   break;
          case "año":
     fechaInicio = DateTime.UtcNow.AddYears(-1);
    break;
  case "todo":
             fechaInicio = DateTime.MinValue;
             break;
               default:
           fechaInicio = DateTime.UtcNow.AddMonths(-1);
     break;
  }

     // Pagos recibidos en el período
     var pagos = await _context.Cuotas
              .AsNoTracking()
   .Where(c => c.FechaPagoReal != null && c.FechaPagoReal >= fechaInicio)
           .Include(c => c.Prestamo).ThenInclude(p => p!.Usuario)
        .Include(c => c.Prestamo).ThenInclude(p => p!.ProductoPrestamo)
   .OrderByDescending(c => c.FechaPagoReal)
      .Take(limite)
        .Select(c => new
           {
            PagoId = c.Id,
      CuotaId = c.Id,
      NumeroCuota = c.NumeroCuota,
     PrestamoId = c.PrestamoId,
         FechaPago = c.FechaPagoReal,
    FechaPagoFormateada = c.FechaPagoReal != null
   ? c.FechaPagoReal.Value.ToString("dd/MM/yyyy HH:mm")
         : "",
         AbonoCapital = c.MontoPrincipal,
              AbonoCapitalFormateado = $"RD$ {c.MontoPrincipal:N2}",
AbonoInteres = c.MontoInteres,
              AbonoInteresFormateado = $"RD$ {c.MontoInteres:N2}",
       MontoMora = c.MontoMoraAcumulada,
         MontoMoraFormateado = $"RD$ {c.MontoMoraAcumulada:N2}",
                  TotalPagado = c.MontoPagado,
TotalPagadoFormateado = $"RD$ {c.MontoPagado:N2}",
    ProductoNombre = c.Prestamo!.ProductoPrestamo!.Nombre,
                  TipoPrestamo = c.Prestamo.ProductoPrestamo.TipoPago,
       ClienteId = c.Prestamo.UsuarioId,
  ClienteNombre = $"{c.Prestamo.Usuario!.Nombre} {c.Prestamo.Usuario.Apellido}".Trim(),
      ClienteEmail = c.Prestamo.Usuario.Email,
   Estado = c.Estado,
       TieneMora = c.MontoMoraAcumulada > 0
})
  .ToListAsync();

             var resumen = new
  {
          periodo,
      fechaInicio,
             fechaFin,
      cantidadPagos = pagos.Count,
            totalCapitalRecuperado = pagos.Sum(p => p.AbonoCapital),
            totalCapitalFormateado = $"RD$ {pagos.Sum(p => p.AbonoCapital):N2}",
          totalInteresesCobrados = pagos.Sum(p => p.AbonoInteres),
         totalInteresesFormateado = $"RD$ {pagos.Sum(p => p.AbonoInteres):N2}",
     totalMoraCobrada = pagos.Sum(p => p.MontoMora),
       totalMoraFormateado = $"RD$ {pagos.Sum(p => p.MontoMora):N2}",
      totalIngresosRecuperados = pagos.Sum(p => p.TotalPagado),
     totalIngresosFormateado = $"RD$ {pagos.Sum(p => p.TotalPagado):N2}",
        pagosConMora = pagos.Count(p => p.TieneMora),
      pagosSinMora = pagos.Count(p => !p.TieneMora),
        promedioIngresoPorPago = pagos.Count > 0 ? pagos.Average(p => p.TotalPagado) : 0,
         promedioFormateado = pagos.Count > 0 ? $"RD$ {pagos.Average(p => p.TotalPagado):N2}" : "RD$ 0.00"
  };

       return Ok(new { success = true, resumen, pagos });
   }
    catch (Exception ex)
         {
       _logger.LogError(ex, "Error obteniendo ingresos recuperados");
          return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
    }

    // ???????????????????????????????????????????????????????????????
        // ?? RESUMEN DIARIO DE INGRESOS (ÚLTIMOS 30 DÍAS)
        // GET /api/dashboard/ingresos-diarios
        // ???????????????????????????????????????????????????????????????
      [HttpGet("ingresos-diarios")]
 [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetIngresosDiarios([FromQuery] int dias = 30)
    {
            try
      {
   var fechaInicio = DateTime.UtcNow.Date.AddDays(-dias);

       var pagosAgrupados = await _context.Cuotas
     .AsNoTracking()
  .Where(c => c.FechaPagoReal != null && c.FechaPagoReal >= fechaInicio)
          .GroupBy(c => c.FechaPagoReal!.Value.Date)
              .Select(g => new
      {
           Fecha = g.Key,
            FechaFormateada = g.Key.ToString("dd/MM/yyyy"),
         CantidadPagos = g.Count(),
      Capital = g.Sum(c => c.MontoPrincipal),
            Interes = g.Sum(c => c.MontoInteres),
        Mora = g.Sum(c => c.MontoMoraAcumulada),
              Total = g.Sum(c => c.MontoPagado)
      })
       .OrderByDescending(g => g.Fecha)
           .ToListAsync();

             var resumen = new
       {
     dias,
   fechaInicio,
fechaFin = DateTime.UtcNow.Date,
       totalDiasConPagos = pagosAgrupados.Count,
            totalPagos = pagosAgrupados.Sum(d => d.CantidadPagos),
   totalCapital = pagosAgrupados.Sum(d => d.Capital),
    totalCapitalFormateado = $"RD$ {pagosAgrupados.Sum(d => d.Capital):N2}",
     totalInteres = pagosAgrupados.Sum(d => d.Interes),
    totalInteresFormateado = $"RD$ {pagosAgrupados.Sum(d => d.Interes):N2}",
       totalMora = pagosAgrupados.Sum(d => d.Mora),
       totalMoraFormateado = $"RD$ {pagosAgrupados.Sum(d => d.Mora):N2}",
        totalIngresos = pagosAgrupados.Sum(d => d.Total),
               totalIngresosFormateado = $"RD$ {pagosAgrupados.Sum(d => d.Total):N2}",
    promedioDiario = pagosAgrupados.Count > 0 ? pagosAgrupados.Average(d => d.Total) : 0,
        promedioDiarioFormateado = pagosAgrupados.Count > 0 ? $"RD$ {pagosAgrupados.Average(d => d.Total):N2}" : "RD$ 0.00"
};

      var ingresosDiarios = pagosAgrupados.Select(d => new
          {
         d.Fecha,
    d.FechaFormateada,
             d.CantidadPagos,
     capitalFormateado = $"RD$ {d.Capital:N2}",
      interesFormateado = $"RD$ {d.Interes:N2}",
       moraFormateado = $"RD$ {d.Mora:N2}",
          totalFormateado = $"RD$ {d.Total:N2}",
  capital = d.Capital,
      interes = d.Interes,
               mora = d.Mora,
           total = d.Total
         }).ToList();

     return Ok(new { success = true, resumen, ingresosDiarios });
     }
        catch (Exception ex)
          {
     _logger.LogError(ex, "Error obteniendo ingresos diarios");
    return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
   }
        }
    }
}
