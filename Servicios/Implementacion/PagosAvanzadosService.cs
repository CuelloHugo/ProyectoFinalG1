using Datos;
using Microsoft.EntityFrameworkCore;
using Servicios.Dto;
using Servicios.Interfaz;
using Application.Services.Interfaces;

namespace Servicios.Implementacion
{
 /// <summary>
 /// Implementacion del servicio de pagos avanzados.
 /// Maneja abonos a capital y pagos anticipados.
 /// </summary>
 public class PagosAvanzadosService : IPagosAvanzadosService
 {
 private readonly ApplicationDbContext _context;
 private readonly INotificacionService _notificacionService;
 private readonly IUserService _userService;

 public PagosAvanzadosService(
 ApplicationDbContext context,
 INotificacionService notificacionService,
 IUserService userService)
 {
 _context = context;
 _notificacionService = notificacionService;
 _userService = userService;
 }

 // =======================================================================
 // CONSULTAS
 // =======================================================================

 public async Task<SaldosPrestamoDto?> ObtenerSaldosPrestamoAsync(int prestamoId)
 {
 var prestamo = await _context.Prestamos
 .Include(p => p.Usuario)
 .Include(p => p.ProductoPrestamo)
 .Include(p => p.Cuotas)
 .FirstOrDefaultAsync(p => p.Id == prestamoId);

 if (prestamo == null)
 return null;

 var cuotasOrdenadas = prestamo.Cuotas.OrderBy(c => c.NumeroCuota).ToList();

 // Calcular saldos
 decimal saldoCapital =0;
 decimal saldoInteres =0;
 decimal saldoMora =0;
 int cuotasPagadas =0;
 int cuotasVencidas =0;

 var cuotasDto = new List<SaldoCuotaDto>();

 foreach (var cuota in cuotasOrdenadas)
 {
 bool estaPagada = cuota.Estado == "Pagada" || cuota.Estado == "Pagada con Mora";

 if (estaPagada)
 {
 cuotasPagadas++;
 }
 else
 {
 // Calcular saldo pendiente de esta cuota
 var saldoCuotaCapital = cuota.MontoPrincipal - (cuota.MontoPagado * (cuota.MontoPrincipal / cuota.MontoTotal));
 var saldoCuotaInteres = cuota.MontoInteres - (cuota.MontoPagado * (cuota.MontoInteres / cuota.MontoTotal));
 var saldoCuotaMora = cuota.MontoMoraAcumulada;

 // Si hay monto pagado, ajustar
 if (cuota.MontoPagado >0)
 {
 var restante = cuota.MontoTotal - cuota.MontoPagado;
 saldoCuotaCapital = restante >0 ? cuota.MontoPrincipal * (restante / cuota.MontoTotal) :0;
 saldoCuotaInteres = restante >0 ? cuota.MontoInteres * (restante / cuota.MontoTotal) :0;
 }
 else
 {
 saldoCuotaCapital = cuota.MontoPrincipal;
 saldoCuotaInteres = cuota.MontoInteres;
 }

 saldoCapital += saldoCuotaCapital;
 saldoInteres += saldoCuotaInteres;
 saldoMora += saldoCuotaMora;

 if (DateTime.UtcNow > cuota.FechaVencimiento)
 cuotasVencidas++;
 }

 cuotasDto.Add(new SaldoCuotaDto
 {
 CuotaId = cuota.Id,
 NumeroCuota = cuota.NumeroCuota,
 MontoCapitalOriginal = cuota.MontoPrincipal,
 MontoInteresOriginal = cuota.MontoInteres,
 MontoTotalOriginal = cuota.MontoTotal,
 SaldoCapital = estaPagada ?0 : cuota.MontoPrincipal - (cuota.MontoPagado >0 ? cuota.MontoPrincipal * (cuota.MontoPagado / cuota.MontoTotal) :0),
 SaldoInteres = estaPagada ?0 : cuota.MontoInteres - (cuota.MontoPagado >0 ? cuota.MontoInteres * (cuota.MontoPagado / cuota.MontoTotal) :0),
 SaldoMora = estaPagada ?0 : cuota.MontoMoraAcumulada,
 MontoPagado = cuota.MontoPagado,
 Estado = cuota.Estado,
 EstaVencida = !estaPagada && DateTime.UtcNow > cuota.FechaVencimiento,
 DiasMora = !estaPagada && DateTime.UtcNow > cuota.FechaVencimiento
 ? (int)(DateTime.UtcNow - cuota.FechaVencimiento).TotalDays
 :0,
 FechaVencimiento = cuota.FechaVencimiento,
 FechaPago = cuota.FechaPagoReal
 });
 }

 // Obtener porcentaje de penalidad del producto
 var penalidadPct = prestamo.ProductoPrestamo?.PenalidadPagoAnticipadoEntero ??5;

 return new SaldosPrestamoDto
 {
 PrestamoId = prestamo.Id,
 EstadoPrestamo = prestamo.Estado,
 ProductoNombre = prestamo.ProductoPrestamo?.Nombre ?? "N/A",
 TipoPago = prestamo.ProductoPrestamo?.TipoPago ?? "Mensual",
 MontoAprobado = prestamo.MontoAprobado,
 TasaInteres = prestamo.TasaInteresAplicada,
 ClienteId = prestamo.UsuarioId,
 ClienteNombre = $"{prestamo.Usuario?.Nombre} {prestamo.Usuario?.Apellido}".Trim(),
 ClienteEmail = prestamo.Usuario?.Email ?? "",
 CapitalTotal = prestamo.MontoAprobado,
 InteresTotal = prestamo.GananciaTotalFija,
 SaldoCapitalPendiente = saldoCapital,
 SaldoInteresPendiente = saldoInteres,
 SaldoMoraPendiente = saldoMora,
 TotalPagado = cuotasOrdenadas.Sum(c => c.MontoPagado),
 TotalCuotas = cuotasOrdenadas.Count,
 CuotasPagadas = cuotasPagadas,
 CuotasPendientes = cuotasOrdenadas.Count - cuotasPagadas,
 CuotasVencidas = cuotasVencidas,
 PorcentajePenalidad = penalidadPct,
 Cuotas = cuotasDto
 };
 }

 public async Task<CalculoPagoAnticipadoDto?> CalcularPagoAnticipadoAsync(int prestamoId)
 {
 // Obtener préstamo y datos relevantes
 var prestamo = await _context.Prestamos
 .Include(p => p.ProductoPrestamo)
 .Include(p => p.Cuotas)
 .Include(p => p.Usuario)
 .FirstOrDefaultAsync(p => p.Id == prestamoId);

 if (prestamo == null)
 return null;

 // Recalcular saldos por cuotas (capital, interes, mora)
 var cuotas = prestamo.Cuotas.OrderBy(c => c.NumeroCuota).ToList();
 decimal capitalPendiente =0m;
 decimal interesPendiente =0m;
 decimal moraPendiente =0m;

 foreach (var cuota in cuotas)
 {
 if (cuota == null) continue;
 var estaPagada = cuota.Estado == "Pagada" || cuota.Estado == "Pagada con Mora";
 if (estaPagada) continue;

 // capital pendiente de la cuota
 var restante = cuota.MontoTotal - cuota.MontoPagado;
 var saldoCapitalCuota = cuota.MontoPrincipal * (restante / (cuota.MontoTotal ==0 ?1 : cuota.MontoTotal));
 var saldoInteresCuota = cuota.MontoInteres * (restante / (cuota.MontoTotal ==0 ?1 : cuota.MontoTotal));

 capitalPendiente += Math.Max(0, saldoCapitalCuota);
 interesPendiente += Math.Max(0, saldoInteresCuota);
 moraPendiente += cuota.MontoMoraAcumulada;
 }

 // Si el préstamo tiene SaldoPendiente confiable, preferirlo para el capital
 capitalPendiente = prestamo.SaldoPendiente >0 ? prestamo.SaldoPendiente : capitalPendiente;

 // Obtener penalidad desde el producto (entero -> decimal)
 var penalidadPctEntero = prestamo.ProductoPrestamo?.PenalidadPagoAnticipadoEntero ??5;
 var penalidadDecimal = penalidadPctEntero /100m;

 var montoPenalidad = Math.Round(capitalPendiente * penalidadDecimal,2);
 var subtotal = Math.Round(capitalPendiente + interesPendiente + moraPendiente,2);
 var totalAPagar = Math.Round(subtotal + montoPenalidad,2);

 // Eliminar cálculos provisionales anteriores para este préstamo
 var provisionales = await _context.Pagos
 .Where(p => p.PrestamoId == prestamoId && p.Tipo == "PAGO_ANTICIPADO" && p.Estado == "PROVISIONAL")
 .ToListAsync();
 if (provisionales.Any())
 {
 _context.Pagos.RemoveRange(provisionales);
 await _context.SaveChangesAsync();
 }

 // Crear un pago provisional en base de datos para que el frontend pueda tomarlo
 var pagoProv = new Datos.Pago
 {
 PrestamoId = prestamo.Id,
 Monto = totalAPagar,
 MontoCapital = capitalPendiente,
 MontoPenalidad = montoPenalidad,
 FechaPago = DateTime.UtcNow,
 Tipo = "PAGO_ANTICIPADO",
 Estado = "PROVISIONAL",
 AnalistaId = null,
 MetodoPago = null,
 Observacion = "Cálculo de pago anticipado (provisional)"
 };

 _context.Pagos.Add(pagoProv);
 await _context.SaveChangesAsync();

 var dto = new CalculoPagoAnticipadoDto
 {
 PrestamoId = prestamo.Id,
 EstadoPrestamo = prestamo.Estado ?? string.Empty,
 ProductoNombre = prestamo.ProductoPrestamo?.Nombre ?? string.Empty,
 ClienteNombre = $"{prestamo.Usuario?.Nombre} {prestamo.Usuario?.Apellido}".Trim(),
 CapitalPendiente = capitalPendiente,
 InteresPendiente = interesPendiente,
 MoraPendiente = moraPendiente,
 PorcentajePenalidad = (int)penalidadPctEntero,
 MontoPenalidad = montoPenalidad,
 CuotasPagadas = cuotas.Count(c => c.Estado == "Pagada" || c.Estado == "Pagada con Mora"),
 CuotasPendientes = cuotas.Count - cuotas.Count(c => c.Estado == "Pagada" || c.Estado == "Pagada con Mora"),
 TotalCuotas = cuotas.Count,
 AhorroIntereses =0m, // cálculo opcional avanzado
 PuedeRealizarPago = true,
 Mensaje = "Cálculo generado y guardado (provisional)",
 FechaCalculo = DateTime.UtcNow
 };

 // Attach provisional payment info so frontend can use it
 dto.PagoProvisionalId = pagoProv.Id;
 dto.PagoProvisionalMonto = pagoProv.Monto;

 // Computed
 // subtotal e total ya calculados
 // Asignar propiedades de formato si existen
 return dto;
 }

 // =======================================================================
 // OPERACIONES (Solo Analistas)
 // =======================================================================

 public async Task<(bool success, string message, AbonoCapitalResultadoDto? resultado)> RegistrarAbonoCapitalAsync(int analistaId, AbonoCapitalDto dto)
 {
 using var transaction = await _context.Database.BeginTransactionAsync();

 try
 {
 // ???????????????????????????????????????????????????????????????
 // 1. VALIDACIONES PRELIMINARES
 // ???????????????????????????????????????????????????????????????

 var prestamo = await _context.Prestamos
 .Include(p => p.Cuotas)
 .Include(p => p.ProductoPrestamo)
 .Include(p => p.Usuario)
 .FirstOrDefaultAsync(p => p.Id == dto.PrestamoId);

 if (prestamo == null)
 return (false, "Préstamo no encontrado.", null);

 // NO permitir abono en préstamo completado
 if (prestamo.Estado?.Equals("COMPLETADO", StringComparison.OrdinalIgnoreCase) == true)
 return (false, "No se puede registrar un abono a capital en un préstamo completado.", null);

 // NO permitir abono si el préstamo no está en estado ACTIVO
 if (!prestamo.Estado?.Equals("ACTIVO", StringComparison.OrdinalIgnoreCase) == true)
 return (false, $"El préstamo debe estar en estado ACTIVO. Estado actual: {prestamo.Estado}", null);

 // Validar monto
 if (dto.MontoAbono <= 0)
 return (false, "El monto del abono debe ser mayor a 0.", null);

 if (dto.MontoAbono > prestamo.SaldoPendiente)
 return (false, $"El monto del abono ({dto.MontoAbono:C2}) no puede ser mayor al saldo pendiente ({prestamo.SaldoPendiente:C2}).", null);

 // ???????????????????????????????????????????????????????????????
 // 2. REGISTRAR PAGO (Cabecera)
 // ???????????????????????????????????????????????????????????????

 var pago = new Datos.Pago
 {
 PrestamoId = prestamo.Id,
 Monto = dto.MontoAbono,
 MontoCapital = dto.MontoAbono,
 MontoPenalidad = 0, // No hay penalidad en abono a capital
 FechaPago = DateTime.UtcNow,
 Tipo = "ABONO_CAPITAL",
 Estado = "COMPLETADO",
 AnalistaId = analistaId,
 MetodoPago = dto.MetodoPago,
 Observacion = dto.Comentarios ?? $"Abono a capital de {dto.MontoAbono:C2}"
 };

 _context.Pagos.Add(pago);
 await _context.SaveChangesAsync();

 // ???????????????????????????????????????????????????????????????
 // 3. ACTUALIZAR SALDO DEL PRÉSTAMO
 // ???????????????????????????????????????????????????????????????

 var saldoAnterior = prestamo.SaldoPendiente;
 prestamo.SaldoPendiente = Math.Max(0, prestamo.SaldoPendiente - dto.MontoAbono);
 prestamo.GananciaPendiente = Math.Max(0, prestamo.GananciaPendiente - (dto.MontoAbono * 0.1m)); // Aproximado
 _context.Entry(prestamo).State = EntityState.Modified;
 await _context.SaveChangesAsync();

 // ???????????????????????????????????????????????????????????????
 // 4. RECALCULAR CUOTAS FUTURAS
 // ???????????????????????????????????????????????????????????????

 var cuotas = prestamo.Cuotas.OrderBy(c => c.NumeroCuota).ToList();
 var abonoRestante = dto.MontoAbono;

 // Aplicar abono: 1) Mora 2) Intereses 3) Capital
 foreach (var cuota in cuotas)
 {
 if (abonoRestante <= 0)
 break;

 var estaPagada = cuota.Estado == "Pagada" || cuota.Estado == "Pagada con Mora";
 if (estaPagada)
 continue;

 // Aplicar a MORA primero
 if (cuota.MontoMoraAcumulada > 0)
 {
 var aplicoAlMora = Math.Min(abonoRestante, cuota.MontoMoraAcumulada);
 cuota.MontoMoraAcumulada -= aplicoAlMora;
 cuota.MontoPagado += aplicoAlMora;
 abonoRestante -= aplicoAlMora;

 if (abonoRestante <= 0)
 {
 _context.Entry(cuota).State = EntityState.Modified;
 continue;
 }
 }

 // Aplicar a INTERESES
 var interesPendiente = Math.Max(0, cuota.MontoInteres - (cuota.MontoPagado * (cuota.MontoInteres / (cuota.MontoTotal == 0 ? 1 : cuota.MontoTotal))));
 if (interesPendiente > 0)
 {
 var aplicoAlInteres = Math.Min(abonoRestante, interesPendiente);
 cuota.MontoPagado += aplicoAlInteres;
 abonoRestante -= aplicoAlInteres;

 if (abonoRestante <= 0)
 {
 _context.Entry(cuota).State = EntityState.Modified;
 continue;
 }
 }

 // Aplicar a CAPITAL
 var capitalPendiente = Math.Max(0, cuota.MontoPrincipal - (cuota.MontoPagado * (cuota.MontoPrincipal / (cuota.MontoTotal == 0 ? 1 : cuota.MontoTotal))));
 if (capitalPendiente > 0)
 {
 var aplicoAlCapital = Math.Min(abonoRestante, capitalPendiente);
 cuota.MontoPagado += aplicoAlCapital;
 abonoRestante -= aplicoAlCapital;
 }

 // Si la cuota está completamente pagada, marcarla
 if (cuota.MontoPagado >= cuota.MontoTotal)
 {
 cuota.Estado = "Pagada";
 cuota.FechaPagoReal = DateTime.UtcNow;
 cuota.PagadoPorAnalistaId = analistaId;
 cuota.MetodoPago = dto.MetodoPago;
 cuota.ReferenciaPago = dto.Referencia;
 cuota.ComentariosPago = dto.Comentarios;
 }
 else if (cuota.MontoPagado > 0)
 {
 // Cuota parcialmente pagada
 cuota.Estado = "Parcial";
 }

 _context.Entry(cuota).State = EntityState.Modified;
 }

 await _context.SaveChangesAsync();

 // ???????????????????????????????????????????????????????????????
 // 5. GENERAR RESULTADO
 // ???????????????????????????????????????????????????????????????

 var cuotasAfectadas = cuotas.Count(c => c.MontoPagado > 0);
 var cuotasPendientes = cuotas.Count(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora");
 var abonoAMora = dto.MontoAbono * 0.3m; // Aproximación
 var abonoAInteres = dto.MontoAbono * 0.4m;
 var abonoACapital = dto.MontoAbono * 0.3m;

 var analista = await _context.Usuarios.FindAsync(analistaId);

 await transaction.CommitAsync();

 // Notificar al cliente
 await _notificacionService.NotificarAbonoCapitalAsync(prestamo.UsuarioId, dto.MontoAbono, prestamo.Id, prestamo.SaldoPendiente);

 var resultado = new AbonoCapitalResultadoDto
 {
 PrestamoId = prestamo.Id,
 TipoPago = "ABONO_CAPITAL",
 MontoAbono = dto.MontoAbono,
 AbonoAMora = abonoAMora,
 AbonoAInteres = abonoAInteres,
 AbonoACapital = abonoACapital,
 Penalidad = 0,
 SaldoCapitalAnterior = saldoAnterior,
 SaldoCapitalActual = prestamo.SaldoPendiente,
 SaldoTotalPendiente = prestamo.SaldoPendiente,
 CuotasAfectadas = cuotasAfectadas,
 CuotasPendientes = cuotasPendientes,
 Mensaje = $"Abono a capital de {dto.MontoAbono:C2} registrado exitosamente. Saldo reducido de {saldoAnterior:C2} a {prestamo.SaldoPendiente:C2}.",
 FechaPago = DateTime.UtcNow,
 AnalistaId = analistaId,
 AnalistaNombre = analista == null ? string.Empty : $"{analista.Nombre} {analista.Apellido}".Trim()
 };

 return (true, resultado.Mensaje, resultado);
 }
 catch (Exception ex)
 {
 await transaction.RollbackAsync();
 return (false, $"Error al registrar abono a capital: {ex.Message}", null);
 }
 }
 public async Task<(bool success, string message, PagoAnticipadoResultadoDto? resultado)> EjecutarPagoAnticipadoAsync(int analistaId, PagoAnticipadoDto dto)
 {
 using var transaction = await _context.Database.BeginTransactionAsync();

 try
 {
 // Obtener el préstamo incluyendo producto y cuotas
 var prestamo = await _context.Prestamos
 .Include(p => p.Cuotas)
 .Include(p => p.ProductoPrestamo)
 .Include(p => p.Usuario)
 .FirstOrDefaultAsync(p => p.Id == dto.PrestamoId);

 if (prestamo == null)
 return (false, "Préstamo no encontrado.", null);

 // Requerir que solo analistas/operadores ejecuten esta operación en capas superiores (controlador)

 // Si se proporciona un PagoProvisionalId, usarlo como fuente
 Datos.Pago? pagoRegistrado = null;
 decimal montoPenalidad =0m;
 decimal montoTotalAnticipado =0m;
 decimal saldoPendiente = prestamo.SaldoPendiente;

 if (dto.PagoProvisionalId.HasValue)
 {
 var pagoProv = await _context.Pagos.FindAsync(dto.PagoProvisionalId.Value);
 if (pagoProv == null)
 return (false, "Pago provisional no encontrado.", null);
 if (!pagoProv.Estado.Equals("PROVISIONAL", StringComparison.OrdinalIgnoreCase))
 return (false, "El pago provisional ya fue procesado o no es válido.", null);
 if (pagoProv.PrestamoId != prestamo.Id)
 return (false, "El pago provisional no corresponde al préstamo indicado.", null);

 // Usar montos del pago provisional
 montoTotalAnticipado = pagoProv.Monto;
 montoPenalidad = pagoProv.MontoPenalidad;
 saldoPendiente = pagoProv.MontoCapital;

 // Si se envió un monto pagado explícito, validar que cubra el total
 if (dto.MontoPagado.HasValue && dto.MontoPagado.Value < montoTotalAnticipado)
 return (false, $"El monto recibido ({dto.MontoPagado.Value:C2}) no cubre el total a pagar {montoTotalAnticipado:C2} (capital + penalidad).", null);

 // Actualizar el pago provisional a completado (no crear nuevo)
 pagoProv.Estado = "COMPLETADO";
 pagoProv.AnalistaId = analistaId;
 pagoProv.MetodoPago = dto.MetodoPago ?? pagoProv.MetodoPago;
 pagoProv.Observacion = dto.Comentarios ?? pagoProv.Observacion;
 pagoProv.FechaPago = DateTime.UtcNow;
 // Si el analista especificó un monto diferente, actualizar Monto
 if (dto.MontoPagado.HasValue)
 {
 pagoProv.Monto = dto.MontoPagado.Value;
 }

 _context.Entry(pagoProv).State = EntityState.Modified;
 pagoRegistrado = pagoProv;
 }
 else
 {
 // No hay pago provisional: calcular penalidad en tiempo real y validar monto
 var producto = prestamo.ProductoPrestamo;
 var penalidadPct = producto != null ? (producto.PenalidadPagoAnticipadoEntero /100m) :0.05m; // default5%
 montoPenalidad = Math.Round(prestamo.SaldoPendiente * penalidadPct,2);
 montoTotalAnticipado = Math.Round(prestamo.SaldoPendiente + montoPenalidad,2);
 saldoPendiente = prestamo.SaldoPendiente;

 // Validar monto enviado
 if (!dto.MontoPagado.HasValue)
 return (false, "Debe indicar el monto recibido para procesar el pago anticipado.", null);

 if (dto.MontoPagado.Value < montoTotalAnticipado)
 return (false, $"El monto recibido ({dto.MontoPagado.Value:C2}) no cubre el total a pagar {montoTotalAnticipado:C2} (capital + penalidad).", null);

 // Registrar el pago (cabecera)
 var pago = new Datos.Pago
 {
 PrestamoId = prestamo.Id,
 Monto = dto.MontoPagado.Value,
 MontoCapital = saldoPendiente,
 MontoPenalidad = montoPenalidad,
 FechaPago = DateTime.UtcNow,
 Tipo = "PAGO_ANTICIPADO",
 Estado = "COMPLETADO",
 AnalistaId = analistaId,
 MetodoPago = dto.MetodoPago,
 Observacion = dto.Comentarios
 };

 _context.Pagos.Add(pago);
 pagoRegistrado = pago;
 }

 // Actualizar todas las cuotas: marcarlas pagadas y limpiar mora
 var cuotas = prestamo.Cuotas.ToList();
 int cuotasCanceladas =0;
 decimal totalCapitalPagado =0m;
 decimal totalInteresPagado =0m;
 decimal totalMoraPagada =0m;

 foreach (var cuota in cuotas)
 {
 if (cuota == null) continue;

 // calcular importes pendientes aproximados
 var pendienteCapital = Math.Max(0, cuota.MontoPrincipal - cuota.MontoPagado);
 var pendienteInteres = Math.Max(0, cuota.MontoInteres - (cuota.MontoPagado * (cuota.MontoInteres / (cuota.MontoTotal ==0 ?1 : cuota.MontoTotal))));

 totalCapitalPagado += pendienteCapital;
 totalInteresPagado += pendienteInteres;
 totalMoraPagada += cuota.MontoMoraAcumulada;

 cuota.Estado = "Pagada";
 cuota.MontoPagado = cuota.MontoTotal;
 cuota.MontoMoraAcumulada =0;
 cuota.MoraAplicada = false;
 cuota.FechaPagoReal = DateTime.UtcNow;
 cuota.PagadoPorAnalistaId = analistaId;
 cuota.MetodoPago = dto.MetodoPago;
 cuota.ReferenciaPago = dto.Referencia;
 cuota.ComentariosPago = dto.Comentarios;
 cuota.FechaUltimoCalculoMora = DateTime.UtcNow;

 cuotasCanceladas++;
 _context.Entry(cuota).State = EntityState.Modified;
 }

 // Actualizar el préstamo
 var estadoAnterior = prestamo.Estado;
 prestamo.SaldoPendiente =0m;
 prestamo.GananciaPendiente =0m;
 prestamo.Estado = "COMPLETADO"; // marcado como completado por pago anticipado
 prestamo.FechaCierre = DateTime.UtcNow;
 _context.Entry(prestamo).State = EntityState.Modified;

 // Normalizar otros préstamos con saldo0
 var ghostPrestamos = await _context.Prestamos
 .Where(p => p.SaldoPendiente <=0 && !p.Estado.Equals("COMPLETADO", StringComparison.OrdinalIgnoreCase))
 .ToListAsync();
 foreach (var g in ghostPrestamos)
 {
 g.Estado = "COMPLETADO";
 g.FechaCierre ??= DateTime.UtcNow;
 _context.Entry(g).State = EntityState.Modified;
 }

 await _context.SaveChangesAsync();
 await transaction.CommitAsync();

 // Reiniciar estado del cliente para permitir nuevas solicitudes (habilita nuevo préstamo)
 await _userService.ReiniciarEstadoClienteAsync(prestamo.Id, analistaId);

 // Notificar al cliente
 if (pagoRegistrado != null)
 await _notificacionService.NotificarPagoAnticipadoAsync(prestamo.UsuarioId, pagoRegistrado.Monto, montoPenalidad, prestamo.Id);

 var analista = await _context.Usuarios.FindAsync(analistaId);

 var resultado = new PagoAnticipadoResultadoDto
 {
 PrestamoId = prestamo.Id,
 CapitalPagado = totalCapitalPagado,
 InteresPagado = totalInteresPagado,
 MoraPagada = totalMoraPagada,
 PenalidadPagada = montoPenalidad,
 EstadoPrestamoAnterior = estadoAnterior ?? string.Empty,
 EstadoPrestamoNuevo = prestamo.Estado,
 CuotasCanceladas = cuotasCanceladas,
 FechaCierre = prestamo.FechaCierre,
 MontoPagado = pagoRegistrado?.Monto ??0m,
 TotalPagado = pagoRegistrado?.Monto ??0m,
 AnalistaId = analistaId,
 AnalistaNombre = analista == null ? string.Empty : $"{analista.Nombre} {analista.Apellido}".Trim(),
 Mensaje = "Pago anticipado registrado y préstamo completado."
 };

 // Adjuntar estado actualizado
 resultado.PrestamoActualizado = new PagoAnticipadoResultadoDto.PrestamoEstadoDto
 {
 PrestamoId = prestamo.Id,
 Estado = prestamo.Estado,
 FechaCierre = prestamo.FechaCierre,
 SaldoPendiente = prestamo.SaldoPendiente,
 TotalCuotas = cuotas.Count,
 CuotasPendientes = cuotas.Count(c => c.Estado != "Pagada" && c.Estado != "Pagada con Mora")
 };

 return (true, "Pago anticipado registrado y préstamo completado.", resultado);
 }
 catch (Exception ex)
 {
 await transaction.RollbackAsync();
 return (false, $"Error al procesar el pago anticipado: {ex.Message}", null);
 }
 }
 }
}
