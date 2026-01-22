using Application.Services.Interfaces;
using Datos;
using Microsoft.EntityFrameworkCore;
using Servicios.Dto;

namespace Servicios.Implementacion
{
    public class CuotaService : ICuotaService
    {
        private readonly ApplicationDbContext _context;
        private readonly ITransferenciaService _transferenciaService;
        private const int FONDO_GLOBAL_ID = 1;
        private const decimal TASA_MORA_DEFAULT = 0.05m; // 5%

        public CuotaService(ApplicationDbContext context, ITransferenciaService transferenciaService)
      {
            _context = context;
    _transferenciaService = transferenciaService;
      }

        // ???????????????????????????????????????????????????????????????????????????
        // CÁLCULO DE MORA - USANDO EL NUEVO SERVICIO ESPECIALIZADO
        // ???????????????????????????????????????????????????????????????????????????

        private MoraCalculoResultado CalcularMoraConTipo(Cuota cuota, string tipoPago, decimal tasaMoraPorcentaje)
        {
      return MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMoraPorcentaje);
        }

        private (int diasMora, decimal montoMora, int periodosEnMora, string tipoPeriodo) CalcularMora(
          Cuota cuota, decimal tasaMoraPorcentaje, string tipoPago = "Mensual")
    {
  var resultado = MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMoraPorcentaje);
      return (resultado.DiasMoraEquivalente, resultado.MontoMoraTotal, resultado.PeriodosEnMora, resultado.TipoPeriodoMora);
        }

        // ???????????????????????????????????????????????????????????????????????????
  // ACTUALIZACIÓN DE MORA POR PRÉSTAMO
        // ???????????????????????????????????????????????????????????????????????????

        public async Task<(int cuotasActualizadas, decimal totalMora, string message)> ActualizarMoraPrestamoAsync(int prestamoId)
     {
      var prestamo = await _context.Prestamos
          .Include(p => p.ProductoPrestamo)
          .Include(p => p.Cuotas)
                .FirstOrDefaultAsync(p => p.Id == prestamoId);

 if (prestamo == null)
         return (0, 0, "Préstamo no encontrado.");

     string tipoPago = prestamo.ProductoPrestamo?.TipoPago ?? "Mensual";
    decimal tasaMora = (prestamo.ProductoPrestamo?.TasaMora ?? TASA_MORA_DEFAULT) * 100;
    int cuotasActualizadas = 0;
            decimal totalMora = 0;

   foreach (var cuota in prestamo.Cuotas.Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora"))
          {
           var resultado = MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMora);
    if (resultado.EstaVencida && resultado.PeriodosEnMora > 0)
     {
    cuota.DiasMora = resultado.DiasMoraEquivalente;
             cuota.MontoMora = resultado.MontoMoraTotal;
             cuota.MontoMoraAcumulada = resultado.MontoMoraTotal;
   cuota.MoraAcumulada = resultado.MontoMoraTotal;
  cuota.EstaVencida = true;
    cuota.FechaUltimoCalculoMora = DateTime.UtcNow;
        if (cuota.Estado == "Pendiente") cuota.Estado = "Atrasada";
         cuotasActualizadas++;
        totalMora += resultado.MontoMoraTotal;
   }
            }

await _context.SaveChangesAsync();
         return (cuotasActualizadas, totalMora, 
             $"Se actualizaron {cuotasActualizadas} cuotas con mora. Total mora: RD$ {totalMora:N2}");
        }

     public async Task<(int updatedCount, string message)> UpdateMoraStatusAsync()
        {
      var prestamosActivos = await _context.Prestamos
     .Include(p => p.ProductoPrestamo)
    .Include(p => p.Cuotas)
   .Where(p => p.Estado == "Activo")
      .ToListAsync();

   int totalActualizadas = 0;
    decimal totalMora = 0;

  foreach (var prestamo in prestamosActivos)
       {
  string tipoPago = prestamo.ProductoPrestamo?.TipoPago ?? "Mensual";
       decimal tasaMora = (prestamo.ProductoPrestamo?.TasaMora ?? TASA_MORA_DEFAULT) * 100;

    foreach (var cuota in prestamo.Cuotas.Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora"))
           {
       var resultado = MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMora);
         if (resultado.EstaVencida && resultado.PeriodosEnMora > 0)
    {
      cuota.DiasMora = resultado.DiasMoraEquivalente;
         cuota.MontoMora = resultado.MontoMoraTotal;
    cuota.MontoMoraAcumulada = resultado.MontoMoraTotal;
            cuota.MoraAcumulada = resultado.MontoMoraTotal;
   cuota.EstaVencida = true;
            cuota.MoraAplicada = true;
       cuota.FechaUltimoCalculoMora = DateTime.UtcNow;
    if (cuota.Estado == "Pendiente") cuota.Estado = "Atrasada";
        totalActualizadas++;
         totalMora += resultado.MontoMoraTotal;
    }
          }
    }

   await _context.SaveChangesAsync();
       return (totalActualizadas, $"Se actualizaron {totalActualizadas} cuotas con mora total de RD$ {totalMora:N2}");
        }

  // ???????????????????????????????????????????????????????????????????????????
        // GENERACIÓN DE PLAN DE PAGOS
        // ???????????????????????????????????????????????????????????????????????????

    public async Task<(bool success, string message)> GeneratePaymentPlanAsync(Prestamo prestamo)
    {
          if (prestamo.ProductoPrestamo == null)
                return (false, "El producto del préstamo no está cargado.");
            if (prestamo.FechaDesembolso == null)
                return (false, "La fecha de desembolso no está establecida.");

        decimal montoAprobado = prestamo.MontoAprobado;
 int numCuotas = prestamo.ProductoPrestamo.Cuotas;
     int periodicidadDias = prestamo.ProductoPrestamo.PeriodicidadDias;
          decimal tasaInteres = prestamo.TasaInteresAplicada > 0 
   ? prestamo.TasaInteresAplicada 
    : prestamo.ProductoPrestamo.TasaInteres;
       string tipoPago = prestamo.ProductoPrestamo.TipoPago ?? "Mensual";

  decimal gananciaTotal = montoAprobado * (tasaInteres / 100);
  decimal totalAPagar = montoAprobado + gananciaTotal;
decimal cuotaFija = Math.Round(totalAPagar / numCuotas, 2);
       decimal interesPorCuota = Math.Round(gananciaTotal / numCuotas, 2);
    decimal capitalPorCuota = Math.Round(montoAprobado / numCuotas, 2);
            DateTime fechaInicio = prestamo.FechaDesembolso.Value;
      decimal sumaTotal = 0;

   for (int i = 1; i <= numCuotas; i++)
   {
       DateTime fechaVencimiento = tipoPago.ToLower() switch
                {
   "diario" => fechaInicio.AddDays(i),
         "semanal" => fechaInicio.AddDays(i * 7),
         "quincenal" => fechaInicio.AddDays(i * 15),
  "mensual" => fechaInicio.AddDays(i * 30),
         _ => fechaInicio.AddDays(i * periodicidadDias)
      };

    decimal montoCuota = cuotaFija;
         decimal capitalCuota = capitalPorCuota;
           decimal interesCuota = interesPorCuota;

  if (i == numCuotas)
   {
          montoCuota = totalAPagar - sumaTotal;
      capitalCuota = montoAprobado - (capitalPorCuota * (numCuotas - 1));
    interesCuota = gananciaTotal - (interesPorCuota * (numCuotas - 1));
                }

             var cuota = new Cuota
        {
  PrestamoId = prestamo.Id,
    NumeroCuota = i,
    Estado = "Pendiente",
      MontoTotal = Math.Round(montoCuota, 2),
      MontoPrincipal = Math.Round(capitalCuota, 2),
       MontoInteres = Math.Round(interesCuota, 2),
            MontoPagado = 0,
       MontoMora = 0,
       MontoMoraAcumulada = 0,
       DiasMora = 0,
 MoraAplicada = false,
           EstaVencida = false,
    FechaVencimiento = fechaVencimiento
    };

      _context.Cuotas.Add(cuota);
      sumaTotal += montoCuota;
 }

    await _context.SaveChangesAsync();
            return (true, $"Plan de pagos generado: {numCuotas} cuotas de RD$ {cuotaFija:N2} ({tipoPago})");
        }

        // ???????????????????????????????????????????????????????????????????????????
    // PROCESAMIENTO DE PAGOS
        // ???????????????????????????????????????????????????????????????????????????

    public async Task<(bool success, string message)> ProcessPaymentAsync(PagarCuotaDto model)
        {
var cuota = await _context.Cuotas
          .Include(c => c.Prestamo)
      .ThenInclude(p => p!.ProductoPrestamo)
      .FirstOrDefaultAsync(c => c.Id == model.CuotaId);

       if (cuota == null) return (false, "Cuota no encontrada.");
 if (cuota.Estado == "Pagada" || cuota.Estado == "Pagada con Mora")
     return (false, "Esta cuota ya fue pagada.");

      string tipoPago = cuota.Prestamo?.ProductoPrestamo?.TipoPago ?? "Mensual";
    decimal tasaMora = (cuota.Prestamo?.ProductoPrestamo?.TasaMora ?? TASA_MORA_DEFAULT) * 100;
  var resultadoMora = MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMora);

   cuota.DiasMora = resultadoMora.DiasMoraEquivalente;
    cuota.MontoMora = resultadoMora.MontoMoraTotal;
  cuota.MontoMoraAcumulada = resultadoMora.MontoMoraTotal;

      decimal totalRequerido = cuota.MontoTotal + cuota.MontoMora - cuota.MontoPagado;
     if (model.MontoAPagar < totalRequerido)
  return (false, $"Monto insuficiente. Se requiere RD$ {totalRequerido:N2}. Mora: {resultadoMora.DescripcionMora}");

      var transferDto = new CreateTransferenciaDto
    {
        Monto = totalRequerido,
    Descripcion = $"Pago Cuota #{cuota.NumeroCuota} - Préstamo #{cuota.PrestamoId}",
      CarteraVirtualOrigenId = model.CarteraVirtualOrigenId,
         FondoGlobalDestinoId = FONDO_GLOBAL_ID
            };

var (tSuccess, tMessage, _) = await _transferenciaService.ExecuteTransactionAsync(transferDto);
      if (!tSuccess) return (false, $"Error en transferencia: {tMessage}");

   cuota.Estado = cuota.MontoMora > 0 ? "Pagada con Mora" : "Pagada";
     cuota.MontoPagado = cuota.MontoTotal + cuota.MontoMora;
          cuota.FechaPagoReal = DateTime.UtcNow;

     var todasPagadas = !await _context.Cuotas
         .Where(c => c.PrestamoId == cuota.PrestamoId && c.Id != cuota.Id)
 .AnyAsync(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora");

string mensajeAdicional = "";
     if (todasPagadas && cuota.Prestamo != null)
     {
 cuota.Prestamo.Estado = "Saldado";
             mensajeAdicional = " ?? ¡Préstamo FINALIZADO!";
        }

     await _context.SaveChangesAsync();
  return (true, $"Cuota #{cuota.NumeroCuota} pagada.{mensajeAdicional}");
      }

  public async Task<(bool success, string message, PagoRegistradoDto? pago)> ProcesarPagoPorAnalistaAsync(
  int analistaId, int prestamoId, PagarCuotaAnalistaDto model)
      {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
   var analista = await _context.Users.FindAsync(analistaId);
                if (analista == null) return (false, "Analista no encontrado.", null);

          var prestamo = await _context.Prestamos
         .Include(p => p.Usuario)
   .Include(p => p.ProductoPrestamo)
    .Include(p => p.Cuotas)
 .FirstOrDefaultAsync(p => p.Id == prestamoId);

     if (prestamo == null) return (false, "Préstamo no encontrado.", null);
        if (prestamo.Estado != "Activo")
return (false, $"El préstamo no está activo. Estado actual: {prestamo.Estado}", null);

  var cuota = prestamo.Cuotas
    .Where(c => c.Estado == "Pendiente" || c.Estado == "Atrasada")
           .OrderBy(c => c.NumeroCuota)
             .FirstOrDefault();

        if (cuota == null) return (false, "No hay cuotas pendientes de pago.", null);

       string tipoPago = prestamo.ProductoPrestamo?.TipoPago ?? "Mensual";
    decimal tasaMora = (prestamo.ProductoPrestamo?.TasaMora ?? TASA_MORA_DEFAULT) * 100;
  var resultadoMora = MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMora);

   cuota.DiasMora = resultadoMora.DiasMoraEquivalente;
    cuota.MontoMora = resultadoMora.MontoMoraTotal;
    cuota.MontoMoraAcumulada = resultadoMora.MontoMoraTotal;

   decimal totalRequerido = cuota.MontoTotal + cuota.MontoMora - cuota.MontoPagado;
   if (model.MontoAPagar < totalRequerido)
       return (false, $"Monto insuficiente. Se requiere RD$ {totalRequerido:N2}. {resultadoMora.DescripcionMora}", null);

           var fondoGlobal = await _context.FondoGlobal.FirstOrDefaultAsync();
        if (fondoGlobal == null)
             {
    fondoGlobal = new FondoGlobal { SaldoActual = 0 };
_context.FondoGlobal.Add(fondoGlobal);
 }
          fondoGlobal.SaldoActual += totalRequerido;
          fondoGlobal.FechaUltimaActualizacion = DateTime.UtcNow;

        var transferencia = new Transferencia
  {
            Monto = totalRequerido,
     Descripcion = $"Pago Cuota #{cuota.NumeroCuota}/{prestamo.Cuotas.Count} - Préstamo #{prestamoId}",
     Fecha = DateTime.UtcNow,
  Estado = "Completada",
              FondoGlobalDestinoId = fondoGlobal.Id
    };
           _context.Transferencias.Add(transferencia);

      cuota.Estado = cuota.MontoMora > 0 ? "Pagada con Mora" : "Pagada";
      cuota.MontoPagado = cuota.MontoTotal + cuota.MontoMora;
          cuota.FechaPagoReal = DateTime.UtcNow;
      cuota.PagadoPorAnalistaId = analistaId;
                cuota.MetodoPago = model.MetodoPago;
       cuota.ReferenciaPago = model.Referencia;
                cuota.ComentariosPago = model.Comentarios;

  var cuotasPendientes = prestamo.Cuotas.Count(c => c.Id != cuota.Id && c.Estado != "Pagada" && c.Estado != "Pagada con Mora");
            bool prestamoFinalizado = cuotasPendientes == 0;
            if (prestamoFinalizado) prestamo.Estado = "Saldado";

              decimal saldoPendiente = prestamo.Cuotas
        .Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora")
                    .Sum(c => c.MontoTotal + c.MontoMora - c.MontoPagado);

    await _context.SaveChangesAsync();
          await transaction.CommitAsync();

    var pagoRegistrado = new PagoRegistradoDto
          {
           PagoId = transferencia.Id,
           PrestamoId = prestamoId,
   CuotaId = cuota.Id,
      NumeroCuota = cuota.NumeroCuota,
    MontoPagado = totalRequerido,
                    MontoCuota = cuota.MontoTotal,
     MontoMora = cuota.MontoMora,
          MontoTotal = totalRequerido,
               FechaPago = DateTime.UtcNow,
        MetodoPago = model.MetodoPago,
         Referencia = model.Referencia,
  AnalistaId = analistaId,
        AnalistaNombre = $"{analista.Nombre} {analista.Apellido}".Trim(),
               ClienteId = prestamo.UsuarioId,
         ClienteNombre = $"{prestamo.Usuario?.Nombre} {prestamo.Usuario?.Apellido}".Trim(),
         EstadoPrestamo = prestamo.Estado,
       CuotasRestantes = cuotasPendientes,
         SaldoPendiente = saldoPendiente,
        PrestamoFinalizado = prestamoFinalizado,
    DescripcionMora = resultadoMora.DescripcionMora,
        TipoPrestamo = tipoPago
    };

       string mensajeFinal = prestamoFinalizado
                  ? $"? Cuota #{cuota.NumeroCuota} pagada. ?? ¡Préstamo FINALIZADO!"
           : $"? Cuota #{cuota.NumeroCuota} pagada. Quedan {cuotasPendientes} cuotas.";

       return (true, mensajeFinal, pagoRegistrado);
 }
        catch (Exception ex)
      {
          await transaction.RollbackAsync();
             return (false, $"Error al procesar el pago: {ex.Message}", null);
    }
}

        // ???????????????????????????????????????????????????????????????????????????
        // RECIBOS DE PAGO CON DESGLOSE CORRECTO
        // ???????????????????????????????????????????????????????????????????????????

        /// <summary>
    /// Genera un recibo de pago con el desglose correcto.
        /// REGLA OBLIGATORIA: totalPagado = abonoCapital + abonoInteres + montoMora
        /// </summary>
   public async Task<ReciboPagoDto?> GenerarReciboAsync(int cuotaId)
        {
            var cuota = await _context.Cuotas
                .Include(c => c.Prestamo).ThenInclude(p => p!.ProductoPrestamo)
      .Include(c => c.Prestamo).ThenInclude(p => p!.Usuario)
  .Include(c => c.PagadoPorAnalista)
           .FirstOrDefaultAsync(c => c.Id == cuotaId);

            if (cuota == null) return null;
            if (cuota.Estado != "Pagada" && cuota.Estado != "Pagada con Mora") return null;

            var prestamo = cuota.Prestamo!;
        var producto = prestamo.ProductoPrestamo!;
      var cliente = prestamo.Usuario!;

      decimal totalPagado = cuota.MontoPagado;
    decimal montoMora = cuota.MontoMora;
  decimal montoInteres = cuota.MontoInteres;
            decimal montoCapital = cuota.MontoPrincipal;

  // Validar consistencia y ajustar si es necesario
          decimal sumaSinAjuste = montoCapital + montoInteres + montoMora;
   if (Math.Abs(totalPagado - sumaSinAjuste) > 0.01m)
   {
         montoCapital = totalPagado - montoInteres - montoMora;
    }

      var cuotasPagadas = await _context.Cuotas
    .Where(c => c.PrestamoId == prestamo.Id && 
    (c.Estado == "Pagada" || c.Estado == "Pagada con Mora"))
           .CountAsync();

            var cuotasRestantes = prestamo.Cuotas?.Count(c => 
      c.Estado != "Pagada" && c.Estado != "Pagada con Mora") ?? 0;

    var saldoPendiente = prestamo.Cuotas?
      .Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora")
     .Sum(c => c.MontoTotal) ?? 0;

            decimal porcentajeAvance = (cuotasPagadas + cuotasRestantes) > 0
    ? Math.Round((cuotasPagadas / (decimal)(cuotasPagadas + cuotasRestantes)) * 100, 2)
         : 0;

return new ReciboPagoDto
  {
                NumeroRecibo = $"REC-{prestamo.Id:D6}-{cuota.NumeroCuota:D3}-{cuota.FechaPagoReal?.ToString("yyyyMMdd") ?? DateTime.UtcNow.ToString("yyyyMMdd")}",
      FechaPago = cuota.FechaPagoReal ?? DateTime.UtcNow,
    EstadoRecibo = "VÁLIDO",
       ClienteId = cliente.Id,
     ClienteNombre = $"{cliente.Nombre} {cliente.Apellido}".Trim(),
   ClienteCedula = cliente.Cedula ?? "N/A",
    PrestamoId = prestamo.Id,
                ProductoNombre = producto.Nombre,
     TipoPago = producto.TipoPago ?? "Mensual",
     MontoOriginalPrestamo = prestamo.MontoAprobado,
                TasaInteres = prestamo.TasaInteresAplicada,
           TotalCuotas = prestamo.Cuotas?.Count ?? 0,
    CuotaId = cuota.Id,
   NumeroCuota = cuota.NumeroCuota,
                FechaVencimiento = cuota.FechaVencimiento,
          MontoCuota = cuota.MontoTotal,
AbonoCapital = montoCapital,
       AbonoInteres = montoInteres,
           MontoMora = montoMora,
     TotalPagado = totalPagado,
                TieneMora = montoMora > 0,
      DiasAtraso = cuota.DiasMora,
                PeriodosEnMora = cuota.DiasMora > 0 ? CalcularPeriodosEnMoraRecibo(cuota.DiasMora, producto.TipoPago ?? "Mensual") : 0,
            TipoPeriodoMora = ObtenerTipoPeriodoMoraRecibo(producto.TipoPago ?? "Mensual"),
   TasaMora = producto.TasaMora,
              DescripcionMora = cuota.DiasMora > 0 
             ? $"{CalcularPeriodosEnMoraRecibo(cuota.DiasMora, producto.TipoPago ?? "Mensual")} {ObtenerTipoPeriodoMoraRecibo(producto.TipoPago ?? "Mensual")} de mora"
          : "Sin mora",
     CuotasPagadas = cuotasPagadas,
     CuotasRestantes = cuotasRestantes,
      SaldoPendiente = saldoPendiente,
            PorcentajeAvance = porcentajeAvance,
     PrestamoFinalizado = cuotasRestantes == 0,
       EstadoPrestamo = prestamo.Estado,
     AnalistaId = cuota.PagadoPorAnalistaId,
  AnalistaNombre = cuota.PagadoPorAnalista != null 
      ? $"{cuota.PagadoPorAnalista.Nombre} {cuota.PagadoPorAnalista.Apellido}".Trim() 
          : "Sistema",
        MetodoPago = cuota.MetodoPago ?? "No especificado",
      ReferenciaPago = cuota.ReferenciaPago,
      Comentarios = cuota.ComentariosPago
            };
        }

        /// <summary>
   /// Procesa un pago y genera el recibo con desglose correcto.
        /// DISTRIBUCIÓN: 1. Mora, 2. Interés, 3. Capital
        /// </summary>
        public async Task<(bool success, string message, ReciboPagoDto? recibo)> ProcesarPagoConReciboAsync(
        int analistaId, int prestamoId, PagarCuotaAnalistaDto model)
        {
   using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
    var analista = await _context.Users.FindAsync(analistaId);
    if (analista == null) return (false, "Analista no encontrado.", null);

        var prestamo = await _context.Prestamos
               .Include(p => p.Usuario)
      .Include(p => p.ProductoPrestamo)
            .Include(p => p.Cuotas)
             .FirstOrDefaultAsync(p => p.Id == prestamoId);

                if (prestamo == null) return (false, "Préstamo no encontrado.", null);
        if (prestamo.Estado != "Activo")
         return (false, $"El préstamo no está activo. Estado actual: {prestamo.Estado}", null);

          var cuota = prestamo.Cuotas
           .Where(c => c.Estado == "Pendiente" || c.Estado == "Atrasada")
              .OrderBy(c => c.NumeroCuota)
      .FirstOrDefault();

         if (cuota == null) return (false, "No hay cuotas pendientes de pago.", null);

   string tipoPago = prestamo.ProductoPrestamo?.TipoPago ?? "Mensual";
                decimal tasaMoraPct = (prestamo.ProductoPrestamo?.TasaMora ?? TASA_MORA_DEFAULT) * 100;
        var resultadoMora = MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMoraPct);

                decimal montoMora = resultadoMora.MontoMoraTotal;
 decimal montoInteres = cuota.MontoInteres;
          decimal montoCapital = cuota.MontoPrincipal;
          decimal totalRequerido = montoCapital + montoInteres + montoMora;

    if (model.MontoAPagar < totalRequerido)
             return (false, $"Monto insuficiente. Se requiere RD$ {totalRequerido:N2} (Capital: {montoCapital:N2} + Interés: {montoInteres:N2} + Mora: {montoMora:N2})", null);

    decimal montoPagado = totalRequerido;
        decimal abonoMora = 0;
      decimal abonoInteres = 0;
              decimal abonoCapital = 0;

                cuota.DiasMora = resultadoMora.DiasMoraEquivalente;
                cuota.MontoMora = abonoMora;
  cuota.MontoMoraAcumulada = abonoMora;
     cuota.Estado = abonoMora > 0 ? "Pagada con Mora" : "Pagada";
      cuota.MontoPagado = montoPagado;
              cuota.FechaPagoReal = DateTime.UtcNow;
        cuota.PagadoPorAnalistaId = analistaId;
   cuota.MetodoPago = model.MetodoPago;
 cuota.ReferenciaPago = model.Referencia;
    cuota.ComentariosPago = model.Comentarios;

     var fondoGlobal = await _context.FondoGlobal.FirstOrDefaultAsync();
    if (fondoGlobal == null)
                {
    fondoGlobal = new FondoGlobal { SaldoActual = 0 };
         _context.FondoGlobal.Add(fondoGlobal);
    }
     fondoGlobal.SaldoActual += montoPagado;
fondoGlobal.FechaUltimaActualizacion = DateTime.UtcNow;

       var transferencia = new Transferencia
    {
             Monto = montoPagado,
     Descripcion = $"Pago Cuota #{cuota.NumeroCuota}/{prestamo.Cuotas.Count} - Préstamo #{prestamoId} (Capital: {abonoCapital:N2} + Interés: {abonoInteres:N2} + Mora: {abonoMora:N2})",
     Fecha = DateTime.UtcNow,
  Estado = "Completada",
              FondoGlobalDestinoId = fondoGlobal.Id
    };
           _context.Transferencias.Add(transferencia);

      var cuotasPendientes = prestamo.Cuotas.Count(c => c.Id != cuota.Id && c.Estado != "Pagada" && c.Estado != "Pagada con Mora");
            bool prestamoFinalizado = cuotasPendientes == 0;
            if (prestamoFinalizado) prestamo.Estado = "Saldado";

              decimal saldoPendiente = prestamo.Cuotas
        .Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora")
                    .Sum(c => c.MontoTotal + c.MontoMora - c.MontoPagado);

    await _context.SaveChangesAsync();
           await transaction.CommitAsync();

     var recibo = new ReciboPagoDto
            {
         NumeroRecibo = $"REC-{prestamo.Id:D6}-{cuota.NumeroCuota:D3}-{DateTime.UtcNow:yyyyMMdd}",
      FechaPago = DateTime.UtcNow,
   EstadoRecibo = "VÁLIDO",
       ClienteId = prestamo.UsuarioId,
        ClienteNombre = $"{prestamo.Usuario?.Nombre} {prestamo.Usuario?.Apellido}".Trim(),
  ClienteCedula = prestamo.Usuario?.Cedula ?? "N/A",
    PrestamoId = prestamo.Id,
        ProductoNombre = prestamo.ProductoPrestamo?.Nombre ?? "N/A",
         TipoPago = tipoPago,
MontoOriginalPrestamo = prestamo.MontoAprobado,
    TasaInteres = prestamo.TasaInteresAplicada,
          TotalCuotas = prestamo.Cuotas.Count,
          CuotaId = cuota.Id,
  NumeroCuota = cuota.NumeroCuota,
              FechaVencimiento = cuota.FechaVencimiento,
        MontoCuota = cuota.MontoTotal,
            AbonoCapital = abonoCapital,
         AbonoInteres = abonoInteres,
         MontoMora = abonoMora,
   TotalPagado = montoPagado,
      TieneMora = abonoMora > 0,
        DiasAtraso = resultadoMora.DiasTranscurridos,
  PeriodosEnMora = resultadoMora.PeriodosEnMora,
            TipoPeriodoMora = resultadoMora.TipoPeriodoMora,
                TasaMora = prestamo.ProductoPrestamo?.TasaMora ?? TASA_MORA_DEFAULT,
            DescripcionMora = resultadoMora.DescripcionMora,
       CuotasPagadas = prestamo.Cuotas.Count - cuotasPendientes,
                 CuotasRestantes = cuotasPendientes,
    SaldoPendiente = prestamo.Cuotas
             .Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora")
          .Sum(c => c.MontoTotal),
 PorcentajeAvance = Math.Round(((prestamo.Cuotas.Count - cuotasPendientes) / (decimal)prestamo.Cuotas.Count) * 100, 2),
           PrestamoFinalizado = cuotasPendientes == 0,
           EstadoPrestamo = prestamo.Estado,
       AnalistaId = analistaId,
   AnalistaNombre = $"{analista.Nombre} {analista.Apellido}".Trim(),
MetodoPago = model.MetodoPago,
        ReferenciaPago = model.Referencia,
      Comentarios = model.Comentarios
  };

string mensajeFinal = cuotasPendientes == 0
       ? $"? Cuota #{cuota.NumeroCuota} pagada. ?? ¡Préstamo FINALIZADO!"
  : $"? Cuota #{cuota.NumeroCuota} pagada. Quedan {cuotasPendientes} cuotas.";

       return (true, mensajeFinal, recibo);
        }
         catch (Exception ex)
         {
        await transaction.RollbackAsync();
           return (false, $"Error al procesar el pago: {ex.Message}", null);
      }
 }

        private static int CalcularPeriodosEnMoraRecibo(int diasAtraso, string tipoPago)
        {
            return tipoPago.ToLower() switch
            {
     "diario" => diasAtraso,
       "semanal" => diasAtraso / 7,
      "quincenal" => diasAtraso / 15,
                "mensual" => diasAtraso / 30,
     _ => diasAtraso / 30
            };
        }

        private static string ObtenerTipoPeriodoMoraRecibo(string tipoPago)
     {
            return tipoPago.ToLower() switch
            {
  "diario" => "días",
           "semanal" => "semanas",
                "quincenal" => "quincenas",
     "mensual" => "meses",
     _ => "períodos"
    };
    }

        // ???????????????????????????????????????????????????????????????????????????
    // CONSULTAS DE HISTORIAL Y RESUMEN
        // ???????????????????????????????????????????????????????????????????????????

        public async Task<HistorialCuotasDto?> GetHistorialCuotasAsync(int prestamoId)
        {
  var prestamo = await _context.Prestamos
    .Include(p => p.Usuario)
         .Include(p => p.ProductoPrestamo)
         .Include(p => p.Cuotas).ThenInclude(c => c.PagadoPorAnalista)
            .FirstOrDefaultAsync(p => p.Id == prestamoId);

         if (prestamo == null) return null;

            string tipoPago = prestamo.ProductoPrestamo?.TipoPago ?? "Mensual";
       decimal tasaMora = (prestamo.ProductoPrestamo?.TasaMora ?? TASA_MORA_DEFAULT) * 100;
          var cuotas = prestamo.Cuotas.OrderBy(c => c.NumeroCuota).ToList();
        var ahora = DateTime.UtcNow;

     foreach (var cuota in cuotas.Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora"))
    {
     var resultado = MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMora);
            cuota.DiasMora = resultado.DiasMoraEquivalente;
         cuota.MontoMora = resultado.MontoMoraTotal;
        }

      return new HistorialCuotasDto
       {
                PrestamoId = prestamoId,
     ClienteNombre = $"{prestamo.Usuario?.Nombre} {prestamo.Usuario?.Apellido}".Trim(),
         ProductoNombre = prestamo.ProductoPrestamo?.Nombre ?? "N/A",
       TipoPago = tipoPago,
          EstadoPrestamo = prestamo.Estado,
            TotalCuotas = cuotas.Count,
         CuotasPagadas = cuotas.Count(c => c.Estado == "Pagada" || c.Estado == "Pagada con Mora"),
         CuotasPendientes = cuotas.Count(c => c.Estado == "Pendiente"),
    CuotasEnMora = cuotas.Count(c => c.DiasMora > 0 && c.Estado != "Pagada" && c.Estado != "Pagada con Mora"),
  MontoTotal = cuotas.Sum(c => c.MontoTotal),
         TotalPagado = cuotas.Sum(c => c.MontoPagado),
        TotalMora = cuotas.Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora").Sum(c => c.MontoMora),
  SaldoPendiente = cuotas.Sum(c => c.MontoTotal + c.MontoMora - c.MontoPagado),
            PorcentajeAvance = cuotas.Sum(c => c.MontoTotal) > 0
? Math.Round((cuotas.Sum(c => c.MontoPagado) / cuotas.Sum(c => c.MontoTotal)) * 100, 2)
: 0,
  Cuotas = cuotas.Select(c =>
      {
var resultadoMora = c.Estado != "Pagada" && c.Estado != "Pagada con Mora"
  ? MoraCalculatorService.CalcularMora(c, tipoPago, tasaMora)
        : null;

  return new CuotaDetalleDto
        {
      Id = c.Id,
              NumeroCuota = c.NumeroCuota,
    Estado = c.Estado,
 FechaVencimiento = c.FechaVencimiento,
    FechaPago = c.FechaPagoReal,
             MontoPrincipal = c.MontoPrincipal,
           MontoInteres = c.MontoInteres,
     MontoTotal = c.MontoTotal,
         MontoMora = c.MontoMora,
  MontoPagado = c.MontoPagado,
     SaldoPendiente = c.MontoTotal + c.MontoMora - c.MontoPagado,
  EstaVencida = c.FechaVencimiento < ahora && c.Estado != "Pagada" && c.Estado != "Pagada con Mora",
             DiasVencida = c.DiasMora,
       PuedeSerPagada = c.Estado == "Pendiente" || c.Estado == "Atrasada",
       AnalistaQuePago = c.PagadoPorAnalista != null 
        ? $"{c.PagadoPorAnalista.Nombre} {c.PagadoPorAnalista.Apellido}".Trim() 
     : null,
 MetodoPago = c.MetodoPago,
        Referencia = c.ReferenciaPago,
       PeriodosEnMora = resultadoMora?.PeriodosEnMora ?? 0,
             TipoPeriodoMora = resultadoMora?.TipoPeriodoMora ?? "ninguno",
        DescripcionMora = resultadoMora?.DescripcionMora ?? "Sin mora"
         };
      }).ToList()
       };
     }

 public async Task<ResumenCuotasClienteDto?> GetResumenParaClienteAsync(int clienteId, int prestamoId)
        {
            var prestamo = await _context.Prestamos
 .Include(p => p.ProductoPrestamo)
       .Include(p => p.Cuotas)
   .FirstOrDefaultAsync(p => p.Id == prestamoId && p.UsuarioId == clienteId);

    if (prestamo == null) return null;

            string tipoPago = prestamo.ProductoPrestamo?.TipoPago ?? "Mensual";
 decimal tasaMora = (prestamo.ProductoPrestamo?.TasaMora ?? TASA_MORA_DEFAULT) * 100;
  var cuotas = prestamo.Cuotas.OrderBy(c => c.NumeroCuota).ToList();
      var ahora = DateTime.UtcNow;

       foreach (var cuota in cuotas.Where(c => c.Estado != "Pagada" && c.Estado != "Pagada with Mora"))
            {
                var resultado = MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMora);
         cuota.DiasMora = resultado.DiasMoraEquivalente;
   cuota.MontoMora = resultado.MontoMoraTotal;
            }

            var proximaCuota = cuotas
            .Where(c => c.Estado == "Pendiente" || c.Estado == "Atrasada")
           .OrderBy(c => c.NumeroCuota)
       .FirstOrDefault();

            decimal totalMoraPendiente = cuotas
   .Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora")
       .Sum(c => c.MontoMora);

       MoraCalculoResultado? resultadoProxima = null;
  if (proximaCuota != null)
         {
              resultadoProxima = MoraCalculatorService.CalcularMora(proximaCuota, tipoPago, tasaMora);
  }

          return new ResumenCuotasClienteDto
         {
     PrestamoId = prestamoId,
     ProductoNombre = prestamo.ProductoPrestamo?.Nombre ?? "N/A",
           TipoPago = tipoPago,
  EstadoPrestamo = prestamo.Estado,
       TotalCuotas = cuotas.Count,
        CuotasPagadas = cuotas.Count(c => c.Estado == "Pagada" || c.Estado == "Pagada con Mora"),
         CuotasPendientes = cuotas.Count(c => c.Estado == "Pendiente" || c.Estado == "Atrasada"),
           TotalAPagar = cuotas.Sum(c => c.MontoTotal) + totalMoraPendiente,
       TotalPagado = cuotas.Sum(c => c.MontoPagado),
    TotalRestante = cuotas.Sum(c => c.MontoTotal + c.MontoMora - c.MontoPagado),
  PorcentajeAvance = cuotas.Sum(c => c.MontoTotal) > 0
            ? Math.Round((cuotas.Sum(c => c.MontoPagado) / cuotas.Sum(c => c.MontoTotal)) * 100, 2)
          : 0,
        ProximaCuota = proximaCuota != null ? new ProximaCuotaDto
        {
          CuotaId = proximaCuota.Id,
               NumeroCuota = proximaCuota.NumeroCuota,
               FechaVencimiento = proximaCuota.FechaVencimiento,
  MontoTotal = proximaCuota.MontoTotal,
         MontoMora = proximaCuota.MontoMora,
        TotalAPagar = proximaCuota.MontoTotal + proximaCuota.MontoMora - proximaCuota.MontoPagado,
       EstaVencida = proximaCuota.FechaVencimiento < ahora,
                    DiasParaVencer = (int)(proximaCuota.FechaVencimiento - ahora).TotalDays,
      PeriodosEnMora = resultadoProxima?.PeriodosEnMora ?? 0,
            TipoPeriodoMora = resultadoProxima?.TipoPeriodoMora ?? "ninguno",
        DescripcionMora = resultadoProxima?.DescripcionMora ?? "Sin mora"
       } : null,
              Cuotas = cuotas.Select(c => new CuotaClienteDto
         {
                 NumeroCuota = c.NumeroCuota,
   Estado = c.Estado,
                 FechaVencimiento = c.FechaVencimiento,
      MontoTotal = c.MontoTotal,
        MontoMora = c.MontoMora,
       EstaPagada = c.Estado == "Pagada" || c.Estado == "Pagada con Mora",
        FechaPago = c.FechaPagoReal
         }).ToList()
            };
        }

        public async Task<HistorialPagosSuperAdminDto> GetHistorialPagosSuperAdminAsync()
     {
            var ahora = DateTime.UtcNow;
      var inicioSemana = ahora.AddDays(-(int)ahora.DayOfWeek);
            var inicioMes = new DateTime(ahora.Year, ahora.Month, 1);

            var cuotasPagadas = await _context.Cuotas
     .Include(c => c.Prestamo).ThenInclude(p => p!.Usuario)
                .Include(c => c.Prestamo).ThenInclude(p => p!.ProductoPrestamo)
         .Include(c => c.PagadoPorAnalista)
         .Where(c => c.Estado == "Pagada" || c.Estado == "Pagada con Mora")
             .Where(c => c.FechaPagoReal != null)
         .OrderByDescending(c => c.FechaPagoReal)
          .ToListAsync();

   return new HistorialPagosSuperAdminDto
  {
          TotalRecibido = cuotasPagadas.Sum(c => c.MontoPagado),
 TotalMoraRecibida = cuotasPagadas.Sum(c => c.MontoMora),
     TotalPagos = cuotasPagadas.Count,
         PagosHoy = cuotasPagadas.Count(c => c.FechaPagoReal?.Date == ahora.Date),
        PagosEstaSemana = cuotasPagadas.Count(c => c.FechaPagoReal >= inicioSemana),
      PagosEsteMes = cuotasPagadas.Count(c => c.FechaPagoReal >= inicioMes),
      Pagos = cuotasPagadas.Take(100).Select(c => new PagoRecibidoDto
         {
      PagoId = c.Id,
       FechaPago = c.FechaPagoReal ?? DateTime.MinValue,
  ClienteId = c.Prestamo?.UsuarioId ?? 0,
          ClienteNombre = c.Prestamo?.Usuario != null 
         ? $"{c.Prestamo.Usuario.Nombre} {c.Prestamo.Usuario.Apellido}".Trim() 
           : "N/A",
                PrestamoId = c.PrestamoId,
           ProductoNombre = c.Prestamo?.ProductoPrestamo?.Nombre ?? "N/A",
        TipoPago = c.Prestamo?.ProductoPrestamo?.TipoPago ?? "N/A",
   NumeroCuota = c.NumeroCuota,
      TotalCuotas = c.Prestamo?.Cuotas.Count ?? 0,
      MontoCuota = c.MontoTotal,
        MontoMora = c.MontoMora,
            MontoTotal = c.MontoPagado,
   AnalistaId = c.PagadoPorAnalistaId ?? 0,
              AnalistaNombre = c.PagadoPorAnalista != null 
 ? $"{c.PagadoPorAnalista.Nombre} {c.PagadoPorAnalista.Apellido}".Trim() 
  : "Sistema",
         MetodoPago = c.MetodoPago ?? "N/A",
         Referencia = c.ReferenciaPago
     }).ToList()
            };
        }

        public async Task<CuotasResumenDto?> GetResumenCuotasAsync(int prestamoId)
        {
var prestamo = await _context.Prestamos
    .Include(p => p.ProductoPrestamo)
      .Include(p => p.Cuotas)
   .FirstOrDefaultAsync(p => p.Id == prestamoId);

          if (prestamo == null) return null;

       string tipoPago = prestamo.ProductoPrestamo?.TipoPago ?? "Mensual";
 decimal tasaMora = (prestamo.ProductoPrestamo?.TasaMora ?? TASA_MORA_DEFAULT) * 100;
    var cuotas = prestamo.Cuotas.OrderBy(c => c.NumeroCuota).ToList();

            foreach (var cuota in cuotas.Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora"))
 {
                var resultado = MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMora);
      cuota.DiasMora = resultado.DiasMoraEquivalente;
        cuota.MontoMora = resultado.MontoMoraTotal;
            }

        var proximaCuota = cuotas.FirstOrDefault(c => c.Estado == "Pendiente" || c.Estado == "Atrasada");
          MoraCalculoResultado? resultadoProxima = null;
            if (proximaCuota != null)
   {
                resultadoProxima = MoraCalculatorService.CalcularMora(proximaCuota, tipoPago, tasaMora);
          }

         return new CuotasResumenDto
 {
      PrestamoId = prestamoId,
          TotalCuotas = cuotas.Count,
       CuotasPagadas = cuotas.Count(c => c.Estado == "Pagada" || c.Estado == "Pagada con Mora"),
                CuotasPendientes = cuotas.Count(c => c.Estado == "Pendiente"),
          CuotasAtrasadas = cuotas.Count(c => c.Estado == "Atrasada" || c.DiasMora > 0),
                TotalAPagar = cuotas.Sum(c => c.MontoTotal),
       TotalPagado = cuotas.Sum(c => c.MontoPagado),
   MoraAcumulada = cuotas.Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora").Sum(c => c.MontoMora),
        SaldoPendiente = cuotas.Sum(c => c.MontoTotal + c.MontoMora - c.MontoPagado),
     ProximaCuota = proximaCuota != null ? new ProximaCuotaResumenDto
  {
  CuotaId = proximaCuota.Id,
       NumeroCuota = proximaCuota.NumeroCuota,
          FechaVencimiento = proximaCuota.FechaVencimiento,
             MontoTotal = proximaCuota.MontoTotal,
          MontoMora = proximaCuota.MontoMora,
       TotalAPagar = proximaCuota.MontoTotal + proximaCuota.MontoMora - proximaCuota.MontoPagado,
     Estado = proximaCuota.Estado,
  DiasMora = proximaCuota.DiasMora,
  EstaVencida = proximaCuota.EstaVencida,
      PeriodosEnMora = resultadoProxima?.PeriodosEnMora ?? 0,
             TipoPeriodoMora = resultadoProxima?.TipoPeriodoMora ?? "ninguno",
   DescripcionMora = resultadoProxima?.DescripcionMora ?? "Sin mora"
      } : null
        };
        }

  public async Task<MoraPrestamoResultado?> GetDetalleMoraPrestamoAsync(int prestamoId)
      {
 var prestamo = await _context.Prestamos
    .Include(p => p.ProductoPrestamo)
     .Include(p => p.Cuotas)
      .FirstOrDefaultAsync(p => p.Id == prestamoId);

            if (prestamo == null) return null;

            return MoraCalculatorService.CalcularMoraPrestamo(prestamo);
 }

        // ???????????????????????????????????????????????????????????????
        // ABONO A CAPITAL Y PAGO ANTICIPADO
        // ???????????????????????????????????????????????????????????????

        /// <summary>
        /// Procesa un abono a capital.
   /// ORDEN DE APLICACIÓN: 1. Mora ? 2. Interés ? 3. Capital
    /// </summary>
        public async Task<(bool success, string message, AbonoCapitalResultadoDto? resultado)> ProcesarAbonoCapitalAsync(
       int analistaId, AbonoCapitalDto model)
        {
using var transaction = await _context.Database.BeginTransactionAsync();
            try
         {
                // Validar analista
     var analista = await _context.Users.FindAsync(analistaId);
            if (analista == null)
     return (false, "Analista no encontrado.", null);

   // Obtener préstamo con todas sus relaciones
     var prestamo = await _context.Prestamos
      .Include(p => p.Usuario)
             .Include(p => p.ProductoPrestamo)
    .Include(p => p.Cuotas)
         .FirstOrDefaultAsync(p => p.Id == model.PrestamoId);

                if (prestamo == null)
        return (false, "Préstamo no encontrado.", null);

      if (prestamo.Estado != "Activo")
        return (false, $"El préstamo no está activo. Estado actual: {prestamo.Estado}", null);

             if (model.MontoAbono <= 0)
         return (false, "El monto del abono debe ser mayor a 0.", null);

       // Calcular mora de todas las cuotas pendientes
    string tipoPago = prestamo.ProductoPrestamo?.TipoPago ?? "Mensual";
        decimal tasaMora = (prestamo.ProductoPrestamo?.TasaMora ?? TASA_MORA_DEFAULT) * 100;

          var cuotasPendientes = prestamo.Cuotas
    .Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora")
   .OrderBy(c => c.NumeroCuota)
        .ToList();

       if (!cuotasPendientes.Any())
         return (false, "No hay cuotas pendientes en este préstamo.", null);

        // Actualizar mora de cuotas pendientes
         foreach (var cuota in cuotasPendientes)
       {
       var moraResultado = MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMora);
    cuota.DiasMora = moraResultado.DiasMoraEquivalente;
   cuota.MontoMora = moraResultado.MontoMoraTotal;
  cuota.MontoMoraAcumulada = moraResultado.MontoMoraTotal;
 }

// Calcular saldos totales pendientes
            decimal saldoCapitalAnterior = cuotasPendientes.Sum(c => c.MontoPrincipal - (c.MontoPagado > c.MontoInteres + c.MontoMora ? c.MontoPagado - c.MontoInteres - c.MontoMora : 0));
              decimal saldoMoraTotal = cuotasPendientes.Sum(c => c.MontoMora);
         decimal saldoInteresTotal = cuotasPendientes.Sum(c => c.MontoInteres);
     decimal saldoTotalPendiente = saldoCapitalAnterior + saldoMoraTotal + saldoInteresTotal;

     if (model.MontoAbono > saldoTotalPendiente)
     return (false, $"El monto del abono (RD$ {model.MontoAbono:N2}) excede el saldo total pendiente (RD$ {saldoTotalPendiente:N2}).", null);

  // Aplicar el abono en orden: Mora ? Interés ? Capital
   decimal montoRestante = model.MontoAbono;
     decimal abonoAMora = 0;
     decimal abonoAInteres = 0;
      decimal abonoACapital = 0;
    int cuotasAfectadas = 0;

                foreach (var cuota in cuotasPendientes)
                {
           if (montoRestante <= 0) break;

  decimal moraPendienteCuota = cuota.MontoMora;
   decimal interesPendienteCuota = cuota.MontoInteres;
       decimal capitalPendienteCuota = cuota.MontoPrincipal;
 decimal totalPendienteCuota = moraPendienteCuota + interesPendienteCuota + capitalPendienteCuota - cuota.MontoPagado;

    if (totalPendienteCuota <= 0) continue;

    // 1. Aplicar a Mora
 if (montoRestante > 0 && moraPendienteCuota > 0)
 {
            decimal pagoMora = Math.Min(montoRestante, moraPendienteCuota);
     abonoAMora += pagoMora;
  montoRestante -= pagoMora;
 }

        // 2. Aplicar a Interés
  if (montoRestante > 0 && interesPendienteCuota > 0)
   {
            decimal pagoInteres = Math.Min(montoRestante, interesPendienteCuota);
      abonoAInteres += pagoInteres;
 montoRestante -= pagoInteres;
        }

          // 3. Aplicar a Capital
        if (montoRestante > 0 && capitalPendienteCuota > 0)
     {
     decimal pagoCapital = Math.Min(montoRestante, capitalPendienteCuota);
            abonoACapital += pagoCapital;
       montoRestante -= pagoCapital;
              }

           // Actualizar la cuota
       decimal totalAbonadoACuota = (abonoAMora + abonoAInteres + abonoACapital) - cuota.MontoPagado;
             if (totalAbonadoACuota > 0)
        {
       cuota.MontoPagado += totalAbonadoACuota;
            cuota.AbonoCapital += abonoACapital;

            // Verificar si la cuota quedó completamente pagada
         if (cuota.MontoPagado >= cuota.MontoTotal + cuota.MontoMora)
 {
            cuota.Estado = cuota.MontoMora > 0 ? "Pagada con Mora" : "Pagada";
 cuota.FechaPagoReal = DateTime.UtcNow;
       cuota.PagadoPorAnalistaId = analistaId;
      cuota.MetodoPago = model.MetodoPago;
       cuota.ReferenciaPago = model.Referencia;
         cuota.ComentariosPago = model.Comentarios;
          }
        else
        {
          cuota.Estado = "Parcial";
     }

cuotasAfectadas++;
       }
         }

                // Actualizar saldo del préstamo
       decimal saldoCapitalActual = cuotasPendientes.Sum(c => 
 c.MontoPrincipal - (c.Estado == "Pagada" || c.Estado == "Pagada con Mora" ? c.MontoPrincipal : 
   c.Estado == "Parcial" ? Math.Max(0, c.MontoPagado - c.MontoInteres - c.MontoMora) : 0));

        prestamo.SaldoPendiente = saldoCapitalActual;

       // Registrar en fondo global
  var fondoGlobal = await _context.FondoGlobal.FirstOrDefaultAsync();
       if (fondoGlobal == null)
     {
          fondoGlobal = new FondoGlobal { SaldoActual = 0 };
 _context.FondoGlobal.Add(fondoGlobal);
       }
         fondoGlobal.SaldoActual += model.MontoAbono;
       fondoGlobal.FechaUltimaActualizacion = DateTime.UtcNow;

        // Registrar transferencia
  var transferencia = new Transferencia
  {
         Monto = model.MontoAbono,
        Descripcion = $"Abono a Capital - Préstamo #{model.PrestamoId} (Mora: {abonoAMora:N2} + Interés: {abonoAInteres:N2} + Capital: {abonoACapital:N2})",
         Fecha = DateTime.UtcNow,
        Estado = "Completada",
   FondoGlobalDestinoId = fondoGlobal.Id
     };
      _context.Transferencias.Add(transferencia);

   // Verificar si el préstamo quedó saldado
                var cuotasPendientesRestantes = prestamo.Cuotas.Count(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora");
     if (cuotasPendientesRestantes == 0)
     {
       prestamo.Estado = "Saldado";
      }

      await _context.SaveChangesAsync();
      await transaction.CommitAsync();

          var resultado = new AbonoCapitalResultadoDto
   {
           PrestamoId = model.PrestamoId,
           MontoAbono = model.MontoAbono,
   AbonoAMora = abonoAMora,
   AbonoAInteres = abonoAInteres,
        AbonoACapital = abonoACapital,
 SaldoCapitalAnterior = saldoCapitalAnterior,
           SaldoCapitalActual = saldoCapitalActual,
      SaldoTotalPendiente = saldoTotalPendiente - model.MontoAbono,
    CuotasAfectadas = cuotasAfectadas,
 CuotasPendientes = cuotasPendientesRestantes,
        AnalistaId = analistaId,
    AnalistaNombre = $"{analista.Nombre} {analista.Apellido}".Trim(),
    Mensaje = cuotasPendientesRestantes == 0 
    ? "? Abono aplicado. ¡Préstamo FINALIZADO!"
      : $"? Abono de RD$ {model.MontoAbono:N2} aplicado correctamente. Quedan {cuotasPendientesRestantes} cuotas."
     };

           return (true, resultado.Mensaje, resultado);
            }
          catch (Exception ex)
            {
    await transaction.RollbackAsync();
  return (false, $"Error al procesar el abono: {ex.Message}", null);
     }
}

        /// <summary>
    /// Calcula el monto total para pago anticipado (sin ejecutar).
        /// </summary>
 public async Task<(bool success, string message, CalculoPagoAnticipadoDto? calculo)> CalcularPagoAnticipadoAsync(int prestamoId)
 {
            var prestamo = await _context.Prestamos
         .Include(p => p.Usuario)
    .Include(p => p.ProductoPrestamo)
                .Include(p => p.Cuotas)
        .FirstOrDefaultAsync(p => p.Id == prestamoId);

   if (prestamo == null)
      return (false, "Préstamo no encontrado.", null);

            if (prestamo.Estado != "Activo")
  return (false, $"El préstamo no está activo. Estado actual: {prestamo.Estado}", null);

     // Calcular mora de cuotas pendientes
          string tipoPago = prestamo.ProductoPrestamo?.TipoPago ?? "Mensual";
       decimal tasaMora = (prestamo.ProductoPrestamo?.TasaMora ?? TASA_MORA_DEFAULT) * 100;

var cuotasPendientes = prestamo.Cuotas
        .Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora")
    .ToList();

         foreach (var cuota in cuotasPendientes)
            {
        var resultado = MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMora);
   cuota.MontoMora = resultado.MontoMoraTotal;
     }

            var cuotasPagadas = prestamo.Cuotas.Count(c => c.Estado == "Pagada" || c.Estado == "Pagada con Mora");

   // Calcular saldos pendientes
          decimal capitalPendiente = cuotasPendientes.Sum(c => c.MontoPrincipal);
              decimal interesPendiente = cuotasPendientes.Sum(c => c.MontoInteres);
       decimal moraPendiente = cuotasPendientes.Sum(c => c.MontoMora);

        // Calcular penalidad
    decimal porcentajePenalidad = prestamo.ProductoPrestamo?.PenalidadPagoAnticipado ?? 0.05m;
            decimal montoPenalidad = capitalPendiente * porcentajePenalidad;

        // Calcular ahorro (intereses que no se pagarían si pagara normal)
      // En pago anticipado se paga todo el interés pendiente, pero se ahorra el interés de cuotas futuras no generadas
       decimal ahorroIntereses = 0; // En este modelo el interés ya está calculado

       var calculo = new CalculoPagoAnticipadoDto
        {
        PrestamoId = prestamoId,
                EstadoPrestamo = prestamo.Estado,
    ProductoNombre = prestamo.ProductoPrestamo?.Nombre ?? "N/A",
  ClienteNombre = $"{prestamo.Usuario?.Nombre} {prestamo.Usuario?.Apellido}".Trim(),
         CapitalPendiente = capitalPendiente,
    InteresPendiente = interesPendiente,
  MoraPendiente = moraPendiente,
         PorcentajePenalidad = prestamo.ProductoPrestamo?.PenalidadPagoAnticipadoEntero ?? 5,
         MontoPenalidad = montoPenalidad,
     CuotasPagadas = cuotasPagadas,
  CuotasPendientes = cuotasPendientes.Count,
    TotalCuotas = prestamo.Cuotas.Count,
  AhorroIntereses = ahorroIntereses,
        Mensaje = $"Para saldar el préstamo anticipadamente debe pagar RD$ {(capitalPendiente + interesPendiente + moraPendiente + montoPenalidad):N2}"
      };

   return (true, "Cálculo realizado correctamente.", calculo);
        }

        /// <summary>
        /// Ejecuta el pago anticipado completo del préstamo.
        /// </summary>
        public async Task<(bool success, string message, PagoAnticipadoResultadoDto? resultado)> ProcesarPagoAnticipadoAsync(
  int analistaId, PagoAnticipadoDto model)
     {
            using var transaction = await _context.Database.BeginTransactionAsync();
      try
        {
           var analista = await _context.Users.FindAsync(analistaId);
          if (analista == null)
        return (false, "Analista no encontrado.", null);

       var prestamo = await _context.Prestamos
      .Include(p => p.Usuario)
         .Include(p => p.ProductoPrestamo)
           .Include(p => p.Cuotas)
     .FirstOrDefaultAsync(p => p.Id == model.PrestamoId);

    if (prestamo == null)
       return (false, "Préstamo no encontrado.", null);

    if (prestamo.Estado != "Activo")
       return (false, $"El préstamo no está activo. Estado actual: {prestamo.Estado}", null);

                // Calcular mora de cuotas pendientes
     string tipoPago = prestamo.ProductoPrestamo?.TipoPago ?? "Mensual";
          decimal tasaMora = (prestamo.ProductoPrestamo?.TasaMora ?? TASA_MORA_DEFAULT) * 100;

          var cuotasPendientes = prestamo.Cuotas
            .Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora")
    .ToList();

     if (!cuotasPendientes.Any())
          return (false, "No hay cuotas pendientes en este préstamo.", null);

         foreach (var cuota in cuotasPendientes)
       {
  var resultado = MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMora);
      cuota.MontoMora = resultado.MontoMoraTotal;
  cuota.MontoMoraAcumulada = resultado.MontoMoraTotal;
                }

         // Calcular montos
      decimal capitalPendiente = cuotasPendientes.Sum(c => c.MontoPrincipal);
              decimal interesPendiente = cuotasPendientes.Sum(c => c.MontoInteres);
       decimal moraPendiente = cuotasPendientes.Sum(c => c.MontoMora);
      decimal porcentajePenalidad = prestamo.ProductoPrestamo?.PenalidadPagoAnticipado ?? 0.05m;
     decimal montoPenalidad = capitalPendiente * porcentajePenalidad;
   decimal totalAPagar = capitalPendiente + interesPendiente + moraPendiente + montoPenalidad;

  // Si no está confirmando, solo retornar el cálculo
          if (!model.ConfirmarPago)
          {
      return (false, $"Confirme el pago de RD$ {totalAPagar:N2} para proceder.", null);
       }

     // Procesar todas las cuotas
       string estadoAnterior = prestamo.Estado;
         int cuotasCanceladas = 0;

        foreach (var cuota in cuotasPendientes)
       {
       cuota.Estado = cuota.MontoMora > 0 ? "Pagada con Mora" : "Pagada";
           cuota.MontoPagado = cuota.MontoTotal + cuota.MontoMora;
             cuota.FechaPagoReal = DateTime.UtcNow;
           cuota.PagadoPorAnalistaId = analistaId;
          cuota.MetodoPago = model.MetodoPago;
    cuota.ReferenciaPago = model.Referencia;
            cuota.ComentariosPago = $"Pago anticipado. Penalidad: RD$ {montoPenalidad:N2}. {model.Comentarios}";
   cuotasCanceladas++;
     }

  // Actualizar préstamo
     prestamo.Estado = "Pagado Anticipado";
        prestamo.SaldoPendiente = 0;
       prestamo.GananciaPendiente = 0;

 // Registrar en fondo global
      var fondoGlobal = await _context.FondoGlobal.FirstOrDefaultAsync();
              if (fondoGlobal == null)
     {
           fondoGlobal = new FondoGlobal { SaldoActual = 0 };
     _context.FondoGlobal.Add(fondoGlobal);
                }
    fondoGlobal.SaldoActual += totalAPagar;
    fondoGlobal.FechaUltimaActualizacion = DateTime.UtcNow;

      // Registrar transferencia
  var transferencia = new Transferencia
     {
        Monto = totalAPagar,
        Descripcion = $"Pago Anticipado Completo - Préstamo #{model.PrestamoId} (Capital: {capitalPendiente:N2} + Interés: {interesPendiente:N2} + Mora: {moraPendiente:N2} + Penalidad: {montoPenalidad:N2})",
                Fecha = DateTime.UtcNow,
   Estado = "Completada",
        FondoGlobalDestinoId = fondoGlobal.Id
       };
    _context.Transferencias.Add(transferencia);

      await _context.SaveChangesAsync();
      await transaction.CommitAsync();

    var resultadoDto = new PagoAnticipadoResultadoDto
      {
         PrestamoId = model.PrestamoId,
     CapitalPagado = capitalPendiente,
 InteresPagado = interesPendiente,
 MoraPagada = moraPendiente,
 PenalidadPagada = montoPenalidad,
         TotalPagado = totalAPagar,
      EstadoPrestamoAnterior = estadoAnterior,
          EstadoPrestamoNuevo = "Pagado Anticipado",
            CuotasCanceladas = cuotasCanceladas,
        AnalistaId = analistaId,
             AnalistaNombre = $"{analista.Nombre} {analista.Apellido}".Trim(),
  Mensaje = $"? Préstamo #{model.PrestamoId} pagado anticipadamente. Total: RD$ {totalAPagar:N2}"
   };

          return (true, resultadoDto.Mensaje, resultadoDto);
            }
    catch (Exception ex)
            {
      await transaction.RollbackAsync();
            return (false, $"Error al procesar el pago anticipado: {ex.Message}", null);
            }
        }

        /// <summary>
 /// Obtiene el saldo detallado de todas las cuotas de un préstamo.
        /// </summary>
        public async Task<SaldosPrestamoDto?> GetSaldosPrestamoAsync(int prestamoId)
        {
 var prestamo = await _context.Prestamos
      .Include(p => p.Usuario)
              .Include(p => p.ProductoPrestamo)
      .Include(p => p.Cuotas)
      .FirstOrDefaultAsync(p => p.Id == prestamoId);

    if (prestamo == null) return null;

            string tipoPago = prestamo.ProductoPrestamo?.TipoPago ?? "Mensual";
         decimal tasaMora = (prestamo.ProductoPrestamo?.TasaMora ?? TASA_MORA_DEFAULT) * 100;

          var cuotas = prestamo.Cuotas.OrderBy(c => c.NumeroCuota).ToList();

  // Actualizar mora de cuotas pendientes
     foreach (var cuota in cuotas.Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora"))
            {
                var resultado = MoraCalculatorService.CalcularMora(cuota, tipoPago, tasaMora);
  cuota.DiasMora = resultado.DiasMoraEquivalente;
        cuota.MontoMora = resultado.MontoMoraTotal;
            }

  var cuotasPendientes = cuotas.Where(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora").ToList();
 var cuotasPagadas = cuotas.Where(c => c.Estado == "Pagada" || c.Estado == "Pagada con Mora").ToList();

       return new SaldosPrestamoDto
            {
                PrestamoId = prestamoId,
       EstadoPrestamo = prestamo.Estado,
  ProductoNombre = prestamo.ProductoPrestamo?.Nombre ?? "N/A",
     TipoPago = tipoPago,
        MontoAprobado = prestamo.MontoAprobado,
   TasaInteres = prestamo.TasaInteresAplicada,
  ClienteId = prestamo.UsuarioId,
          ClienteNombre = $"{prestamo.Usuario?.Nombre} {prestamo.Usuario?.Apellido}".Trim(),
 ClienteEmail = prestamo.Usuario?.Email ?? "N/A",
                CapitalTotal = prestamo.MontoAprobado,
        InteresTotal = prestamo.GananciaTotalFija,
       SaldoCapitalPendiente = cuotasPendientes.Sum(c => c.MontoPrincipal),
  SaldoInteresPendiente = cuotasPendientes.Sum(c => c.MontoInteres),
      SaldoMoraPendiente = cuotasPendientes.Sum(c => c.MontoMora),
         TotalPagado = cuotasPagadas.Sum(c => c.MontoPagado),
  TotalCuotas = cuotas.Count,
                CuotasPagadas = cuotasPagadas.Count,
          CuotasPendientes = cuotasPendientes.Count,
         CuotasVencidas = cuotasPendientes.Count(c => c.DiasMora > 0),
            PorcentajePenalidad = prestamo.ProductoPrestamo?.PenalidadPagoAnticipadoEntero ?? 5,
    Cuotas = cuotas.Select(c => new SaldoCuotaDto
         {
       CuotaId = c.Id,
   NumeroCuota = c.NumeroCuota,
     MontoCapitalOriginal = c.MontoPrincipal,
                    MontoInteresOriginal = c.MontoInteres,
     MontoTotalOriginal = c.MontoTotal,
             SaldoCapital = c.Estado == "Pagada" || c.Estado == "Pagada con Mora" ? 0 : c.MontoPrincipal,
    SaldoInteres = c.Estado == "Pagada" || c.Estado == "Pagada con Mora" ? 0 : c.MontoInteres,
            SaldoMora = c.Estado == "Pagada" || c.Estado == "Pagada con Mora" ? 0 : c.MontoMora,
             MontoPagado = c.MontoPagado,
            Estado = c.Estado,
       EstaVencida = c.DiasMora > 0 && c.Estado != "Pagada" && c.Estado != "Pagada con Mora",
      DiasMora = c.DiasMora,
                FechaVencimiento = c.FechaVencimiento,
  FechaPago = c.FechaPagoReal
 }).ToList()
     };
        }
    }
}
