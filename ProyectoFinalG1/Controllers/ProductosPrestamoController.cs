using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Servicios.Dto;
using Datos;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

/// <summary>
/// Controlador de Productos de Préstamo
/// ═══════════════════════════════════════════════════════════════
/// Permite gestionar productos de préstamo desde el frontend.
/// 
/// PERIODICIDADES VÁLIDAS:
/// - Diario: cuotas cada 1 día
/// - Semanal: cuotas cada 7 días  
/// - Quincenal: cuotas cada 15 días
/// - Mensual: cuotas cada 30 días
/// 
/// La tasa de mora se normaliza automáticamente:
/// - 5 = 5%
/// - 0.05 = 5%
/// ═══════════════════════════════════════════════════════════════
/// </summary>
[ApiController]
public class ProductosPrestamoController : ControllerBase
{
    private readonly IProductoPrestamoService _productoService;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProductosPrestamoController> _logger;

    public ProductosPrestamoController(
        IProductoPrestamoService productoService,
      ApplicationDbContext context,
  ILogger<ProductosPrestamoController> logger)
    {
        _productoService = productoService;
        _context = context;
        _logger = logger;
    }

    private int GetUserIdFromToken() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    // ═══════════════════════════════════════════════════════════════
    // 📋 CONSULTA DE PRODUCTOS (Público - Sin Autenticación)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Lista los productos de préstamo disponibles
    /// GET /api/productos-prestamo | GET /api/productos
    /// </summary>
    [HttpGet("api/productos-prestamo")]
    [HttpGet("api/productos")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductosDisponibles()
  {
        try
 {
      await ActivarProductosNulosAsync();

       var existenProductos = await _context.ProductosPrestamos.AnyAsync();
            if (!existenProductos)
            {
     await CrearProductosBaseAsync();
            }

     var productos = await _context.ProductosPrestamos
    .Where(p => p.EsActivo == true && !_context.AuditoriasProductos.Any(a => a.ProductoPrestamoId == p.Id && a.TipoCambio == "Eliminación"))
 .OrderBy(p => p.Monto)
 .Select(p => new
         {
        id = p.Id,
     nombre = p.Nombre,
          descripcion = p.Descripcion ?? string.Empty,
                monto = p.Monto,
    montoFormateado = $"RD$ {p.Monto:N2}",
         tipoPago = p.TipoPago ?? "Mensual",
         periodicidadDias = p.PeriodicidadDias,
        cuotas = p.Cuotas,
         valorCuota = p.ValorCuotaBase,
          valorCuotaFormateado = $"RD$ {p.ValorCuotaBase:N2}",
   tasaInteres = p.TasaInteres,
            tasaInteresFormateada = $"{p.TasaInteres:N2}%",
    tasaMora = p.TasaMora,
    tasaMoraFormateada = $"{p.TasaMora * 100:N0}%",
      gananciaTotal = p.GananciaTotal,
      gananciaTotalFormateada = $"RD$ {p.GananciaTotal:N2}",
         totalAPagar = p.Monto + p.GananciaTotal,
     totalAPagarFormateado = $"RD$ {(p.Monto + p.GananciaTotal):N2}",
     esActivo = p.EsActivo == true,
           esProductoBase = p.EsProductoBase
         })
            .ToListAsync();

   return Ok(new
       {
    success = true,
         total = productos.Count,
                mensaje = productos.Count > 0 ? "Productos disponibles" : "No hay productos",
       productos
    });
        }
      catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo productos");
return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Lista productos como array directo (compatible con frontend)
    /// GET /api/productos/lista
    /// </summary>
    [HttpGet("api/productos-prestamo/lista")]
    [HttpGet("api/productos/lista")]
  [AllowAnonymous]
 public async Task<IActionResult> GetProductosLista()
    {
        try
        {
 await ActivarProductosNulosAsync();

       var existenProductos = await _context.ProductosPrestamos.AnyAsync();
      if (!existenProductos)
            {
       await CrearProductosBaseAsync();
  }

       var productos = await _context.ProductosPrestamos
                .Where(p => p.EsActivo == true)
             .OrderBy(p => p.Monto)
        .Select(p => new
       {
      id = p.Id,
        nombre = p.Nombre,
  descripcion = p.Descripcion ?? string.Empty,
      monto = p.Monto,
     montoFormateado = $"RD$ {p.Monto:N2}",
      tipoPago = p.TipoPago ?? "Mensual",
       periodicidadDias = p.PeriodicidadDias,
     cuotas = p.Cuotas,
      valorCuota = p.ValorCuotaBase,
                valorCuotaFormateado = $"RD$ {p.ValorCuotaBase:N2}",
   tasaInteres = p.TasaInteres,
       tasaInteresFormateada = $"{p.TasaInteres:N2}%",
          tasaMora = p.TasaMora,
            gananciaTotal = p.GananciaTotal,
     totalAPagar = p.Monto + p.GananciaTotal,
         esActivo = true,
         esProductoBase = p.EsProductoBase
    })
        .ToListAsync();

   return Ok(productos);
    }
      catch (Exception ex)
        {
     _logger.LogError(ex, "Error obteniendo lista de productos");
       return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Inicializa productos y devuelve el estado
    /// GET /api/productos/inicializar
    /// </summary>
    [HttpGet("api/productos-prestamo/inicializar")]
    [HttpGet("api/productos/inicializar")]
    [AllowAnonymous]
    public async Task<IActionResult> InicializarProductos()
    {
        try
     {
   var activados = await ActivarProductosNulosAsync();
          var creados = await CrearProductosBaseAsync();

            var productos = await _context.ProductosPrestamos
  .OrderBy(p => p.Monto)
     .Select(p => new
    {
  id = p.Id,
     nombre = p.Nombre,
         monto = p.Monto,
    montoFormateado = $"RD$ {p.Monto:N2}",
        tipoPago = p.TipoPago,
     cuotas = p.Cuotas,
 tasaInteres = p.TasaInteres,
       esActivo = p.EsActivo == true,
   esProductoBase = p.EsProductoBase
                })
                .ToListAsync();

   return Ok(new
     {
            success = true,
     mensaje = $"✅ {productos.Count(p => p.esActivo)} productos disponibles",
     productosActivados = activados,
        productosCreados = creados,
     total = productos.Count,
           activos = productos.Count(p => p.esActivo),
        productos
          });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inicializando productos");
            return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Estado de productos
    /// GET /api/productos/estado
    /// </summary>
    [HttpGet("api/productos-prestamo/estado")]
    [HttpGet("api/productos/estado")]
    [AllowAnonymous]
    public async Task<IActionResult> GetEstadoProductos()
    {
        var productos = await _context.ProductosPrestamos
            .OrderBy(p => p.Monto)
  .Select(p => new
            {
          id = p.Id,
nombre = p.Nombre,
          monto = p.Monto,
         montoFormateado = $"RD$ {p.Monto:N2}",
         tipoPago = p.TipoPago,
                cuotas = p.Cuotas,
       tasaInteres = p.TasaInteres,
   tasaMora = p.TasaMora,
       esActivo = p.EsActivo == true,
 esProductoBase = p.EsProductoBase
    })
       .ToListAsync();

        var activos = productos.Count(p => p.esActivo);

        return Ok(new
        {
success = true,
   mensaje = activos >= 4 ? "✅ Productos configurados" : $"⚠️ Se esperan 4 productos. Hay {activos} activos.",
       total = productos.Count,
 activos,
          productosBase = productos.Count(p => p.esProductoBase),
            productos
        });
    }

    /// <summary>
    /// Detalle de un producto
    /// GET /api/productos/{id}/detalle
    /// </summary>
    [HttpGet("api/productos-prestamo/{id:int}/detalle")]
    [HttpGet("api/productos/{id:int}/detalle")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductoDetalle(int id)
    {
        var producto = await _context.ProductosPrestamos
  .Where(p => p.Id == id && p.EsActivo == true)
         .FirstOrDefaultAsync();

        if (producto == null)
   return NotFound(new { success = false, message = "Producto no encontrado." });

        return Ok(new
        {
       success = true,
     producto = new
   {
       id = producto.Id,
       nombre = producto.Nombre,
         descripcion = producto.Descripcion ?? string.Empty,
            esProductoFijo = producto.EsProductoBase,
      monto = producto.Monto,
  montoFormateado = $"RD$ {producto.Monto:N2}",
                tasaInteres = producto.TasaInteres,
     tasaInteresFormateada = $"{producto.TasaInteres:N2}%",
           cuotas = producto.Cuotas,
        tipoPago = producto.TipoPago,
    periodicidadDias = producto.PeriodicidadDias,
     valorCuota = producto.ValorCuotaBase,
      valorCuotaFormateado = $"RD$ {producto.ValorCuotaBase:N2}",
      gananciaTotal = producto.GananciaTotal,
     gananciaTotalFormateada = $"RD$ {producto.GananciaTotal:N2}",
            totalAPagar = producto.Monto + producto.GananciaTotal,
totalAPagarFormateado = $"RD$ {(producto.Monto + producto.GananciaTotal):N2}",
      tasaMora = producto.TasaMora,
     tasaMoraFormateada = $"{producto.TasaMora * 100:N0}",
                moraPorCuota = producto.ValorCuotaBase * producto.TasaMora,
     documentosRequeridos = new[] { "Cédula Frontal", "Cédula Reverso", "Comprobante de Ingresos" }
       }
      });
    }

    /// <summary>
    /// Cálculo de producto
    /// </summary>
    [HttpGet("api/productos-prestamo/{id:int}/calculo")]
 [HttpGet("api/productos/{id:int}/calculo")]
    [AllowAnonymous]
    public async Task<IActionResult> GetCalculoProducto(int id)
    {
        var producto = await _context.ProductosPrestamos
  .Where(p => p.Id == id && p.EsActivo == true)
 .FirstOrDefaultAsync();

      if (producto == null)
  return NotFound(new { success = false, message = "Producto no encontrado." });

        return Ok(new
        {
     success = true,
      calculo = new
            {
          productoId = producto.Id,
        nombreProducto = producto.Nombre,
    montoSolicitado = producto.Monto,
  tasaInteres = producto.TasaInteres,
        ganancia = producto.GananciaTotal,
  totalAPagar = producto.Monto + producto.GananciaTotal,
      numeroCuotas = producto.Cuotas,
 valorCuota = producto.ValorCuotaBase,
   tipoPago = producto.TipoPago,
       tasaMora = producto.TasaMora,
                moraPorCuotaVencida = producto.ValorCuotaBase * producto.TasaMora
         }
  });
    }

    /// <summary>
    /// Producto por ID
    /// </summary>
    [HttpGet("api/productos-prestamo/{id:int}")]
    [HttpGet("api/productos/{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var producto = await _context.ProductosPrestamos.FindAsync(id);
     if (producto == null)
          return NotFound(new { success = false, message = "Producto no encontrado." });

    return Ok(new
   {
 success = true,
 producto = new
      {
   id = producto.Id,
   nombre = producto.Nombre,
descripcion = producto.Descripcion,
     monto = producto.Monto,
  montoMinimo = producto.MontoMinimo,
     montoMaximo = producto.MontoMaximo,
     tipoPago = producto.TipoPago,
        periodicidadDias = producto.PeriodicidadDias,
    cuotas = producto.Cuotas,
         tasaInteres = producto.TasaInteres,
tasaMora = producto.TasaMora,
           penalidadPagoAnticipado = producto.PenalidadPagoAnticipado,
    penalidadPorcentaje = producto.PenalidadPagoAnticipado * 100,
     penalidadFormateada = $"{producto.PenalidadPagoAnticipado * 100:N0}%",
         plazoMinimo = producto.PlazoMinimo,
   plazoMaximo = producto.PlazoMaximo,
       valorCuota = producto.ValorCuotaBase,
           gananciaTotal = producto.GananciaTotal,
     esActivo = producto.EsActivo == true,
     esProductoBase = producto.EsProductoBase
        }
    });
    }

    // ═══════════════════════════════════════════════════════════════
 // 🔒 GESTIÓN DE PRODUCTOS (Solo SuperAdmin/Administrador)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Lista todos los productos (SuperAdmin)
    /// GET /api/productos/todos
    /// </summary>
    [HttpGet("api/productos-prestamo/todos")]
    [HttpGet("api/productos/todos")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllProducts()
    {
        try
      {
          await ActivarProductosNulosAsync();

            var existenProductos = await _context.ProductosPrestamos.AnyAsync();
            if (!existenProductos)
            {
           await CrearProductosBaseAsync();
            }

      var productos = await _context.ProductosPrestamos
  .OrderBy(p => p.Monto)
       .Select(p => new
           {
          id = p.Id,
   nombre = p.Nombre,
descripcion = p.Descripcion,
   monto = p.Monto,
          montoMinimo = p.MontoMinimo,
   montoMaximo = p.MontoMaximo,
       montoFormateado = $"RD$ {p.Monto:N2}",
    tipoPago = p.TipoPago,
  periodicidadDias = p.PeriodicidadDias,
      cuotas = p.Cuotas,
   tasaInteres = p.TasaInteres,
        tasaInteresFormateada = $"{p.TasaInteres:N2}%",
      tasaMora = p.TasaMora,
tasaMoraFormateada = $"{p.TasaMora * 100:N0}%",
         penalidadPagoAnticipado = p.PenalidadPagoAnticipado,
       penalidadPorcentaje = p.PenalidadPagoAnticipado * 100,
   penalidadFormateada = $"{p.PenalidadPagoAnticipado * 100:N0}%",
   plazoMinimo = p.PlazoMinimo,
  plazoMaximo = p.PlazoMaximo,
      gananciaTotal = p.GananciaTotal,
       valorCuotaBase = p.ValorCuotaBase,
     esActivo = p.EsActivo == true,
   esProductoBase = p.EsProductoBase,
 fechaCreacion = p.FechaCreacion
        })
    .ToListAsync();

     return Ok(new
 {
        success = true,
   total = productos.Count,
     activos = productos.Count(p => p.esActivo),
  inactivos = productos.Count(p => !p.esActivo),
      productos
       });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo todos los productos");
  return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
}
    }

    /// <summary>
  /// Actualizar un producto completo
    /// PUT /api/productos/{id}
    /// Solo SuperAdmin o Administrador
    /// </summary>
    [HttpPut("api/productos-prestamo/{id:int}")]
    [HttpPut("api/productos/{id:int}")]
    [Authorize(Roles = "SuperAdmin,Administrador")]
 public async Task<IActionResult> ActualizarProducto(int id, [FromBody] ActualizarProductoDto model)
    {
        try
        {
   var userId = GetUserIdFromToken();
        var producto = await _context.ProductosPrestamos.FindAsync(id);

  if (producto == null)
       return NotFound(new { success = false, message = "Producto no encontrado." });

// Normalizar tipo de pago (case insensitive)
     var tipoPagoNormalizado = PeriodicidadHelper.Normalizar(model.TipoPago);

            // Validar que el tipo de pago sea válido
         if (!PeriodicidadHelper.EsValido(model.TipoPago))
    {
  return BadRequest(new 
    { 
   success = false, 
          message = $"Periodicidad no válida: '{model.TipoPago}'. Use: Diario, Semanal, Quincenal o Mensual.",
      periodicidadesValidas = PeriodicidadHelper.TiposValidos
});
   }

         // Calcular periodicidad en días según el tipo de pago
        var periodicidadDias = PeriodicidadHelper.ObtenerDias(tipoPagoNormalizado);

       // Normalizar tasa de mora (acepta 5 = 5% o 0.05 = 5%)
    var tasaMoraNormalizada = PeriodicidadHelper.NormalizarTasaMora(model.TasaMora);

         // Normalizar penalidad por pago anticipado
         var penalidadNormalizada = PeriodicidadHelper.NormalizarTasaMora(model.PenalidadPagoAnticipado);

  // Guardar valores anteriores para auditoría
      var cambios = new List<string>();
 if (producto.Nombre != model.Nombre) 
  cambios.Add($"Nombre: {producto.Nombre} → {model.Nombre}");
      if (producto.TasaInteres != model.TasaInteres) 
        cambios.Add($"TasaInteres: {producto.TasaInteres}% → {model.TasaInteres}%");
            if (producto.TasaMora != tasaMoraNormalizada) 
   cambios.Add($"TasaMora: {producto.TasaMora * 100:N0}% → {tasaMoraNormalizada * 100:N0}%");
   if (producto.PenalidadPagoAnticipado != penalidadNormalizada) 
         cambios.Add($"Penalidad: {producto.PenalidadPagoAnticipado * 100:N0}% → {penalidadNormalizada * 100:N0}%");
   if (producto.TipoPago != tipoPagoNormalizado) 
   cambios.Add($"TipoPago: {producto.TipoPago} → {tipoPagoNormalizado} ({periodicidadDias} días)");
      if (model.Cuotas > 0 && producto.Cuotas != model.Cuotas) 
      cambios.Add($"Cuotas: {producto.Cuotas} → {model.Cuotas}");
  if (producto.EsActivo != model.EsActivo) 
       cambios.Add($"EsActivo: {producto.EsActivo} → {model.EsActivo}");

            // Actualizar producto
   producto.Nombre = model.Nombre;
         producto.Descripcion = model.Descripcion;
     producto.TipoPago = tipoPagoNormalizado;
     producto.PeriodicidadDias = periodicidadDias;
    producto.TasaInteres = model.TasaInteres;
   producto.TasaMora = tasaMoraNormalizada;
        producto.PenalidadPagoAnticipado = penalidadNormalizada;
    producto.PlazoMinimo = model.PlazoMinimo > 0 ? model.PlazoMinimo : producto.PlazoMinimo;
  producto.PlazoMaximo = model.PlazoMaximo > 0 ? model.PlazoMaximo : producto.PlazoMaximo;
producto.MontoMinimo = model.MontoMinimo > 0 ? model.MontoMinimo : producto.MontoMinimo;
 producto.MontoMaximo = model.MontoMaximo > 0 ? model.MontoMaximo : producto.MontoMaximo;
producto.EsActivo = model.EsActivo;
     producto.FechaModificacion = DateTime.UtcNow;
   producto.ModificadoPorUsuarioId = userId;

          // Actualizar cuotas si se proporcionan
 if (model.Cuotas > 0)
   {
        producto.Cuotas = model.Cuotas;
     }

            // Recalcular ganancia y valor de cuota
            producto.GananciaTotal = producto.Monto * (model.TasaInteres / 100);
      producto.ValorCuotaBase = (producto.Monto + producto.GananciaTotal) / producto.Cuotas;

 // Registrar auditoría si hubo cambios
if (cambios.Count > 0)
   {
        var auditoria = new AuditoriaProducto
         {
         ProductoPrestamoId = id,
         UsuarioId = userId,
 TipoCambio = "Actualizacion",
   CampoModificado = "Multiples",
   ValorAnterior = string.Join("; ", cambios.Select(c => c.Split('→')[0].Trim())),
  ValorNuevo = string.Join("; ", cambios.Select(c => c.Split('→').Length > 1 ? c.Split('→')[1].Trim() : c)),
           FechaCambio = DateTime.UtcNow,
    Descripcion = model.Motivo ?? $"Actualización de producto: {string.Join(", ", cambios)}"
 };
    _context.AuditoriasProductos.Add(auditoria);
  }

            await _context.SaveChangesAsync();

 _logger.LogInformation("✅ Producto {Id} actualizado: {TipoPago} ({PeriodicidadDias} días), {Cuotas} cuotas, Penalidad={Penalidad}%",
 id, producto.TipoPago, producto.PeriodicidadDias, producto.Cuotas, producto.PenalidadPagoAnticipado * 100);

         return Ok(new
      {
        success = true,
      message = $"Producto '{producto.Nombre}' actualizado correctamente.",
        cambiosRealizados = cambios,
  producto = new
       {
      id = producto.Id,
      nombre = producto.Nombre,
     descripcion = producto.Descripcion,
    monto = producto.Monto,
    tipoPago = producto.TipoPago,
   periodicidadDias = producto.PeriodicidadDias,
   cuotas = producto.Cuotas,
       tasaInteres = producto.TasaInteres,
tasaMora = producto.TasaMora,
  tasaMoraPorcentaje = $"{producto.TasaMora * 100:N0}%",
   penalidadPagoAnticipado = producto.PenalidadPagoAnticipado,
 penalidadPorcentaje = $"{producto.PenalidadPagoAnticipado * 100:N0}%",
    valorCuota = producto.ValorCuotaBase,
  gananciaTotal = producto.GananciaTotal,
   esActivo = producto.EsActivo == true
     }
   });
    }
        catch (Exception ex)
        {
      _logger.LogError(ex, "Error actualizando producto {Id}", id);
         return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Modificar tasa de interés (acceso rápido)
    /// PUT /api/productos/{id}/tasa
    /// </summary>
  [HttpPut("api/productos-prestamo/{id:int}/tasa")]
    [HttpPut("api/productos/{id:int}/tasa")]
    [Authorize(Roles = "SuperAdmin,Administrador")]
    public async Task<IActionResult> ModificarTasaInteres(int id, [FromBody] ModificarTasaDto model)
    {
        try
  {
       var userId = GetUserIdFromToken();
  var producto = await _context.ProductosPrestamos.FindAsync(id);

            if (producto == null)
          return NotFound(new { success = false, message = "Producto no encontrado." });

     if (model.NuevaTasaInteres < 0.01m || model.NuevaTasaInteres > 100)
         return BadRequest(new { success = false, message = "La tasa debe estar entre 0.01% y 100%." });

            var tasaAnterior = producto.TasaInteres;
            producto.TasaInteres = model.NuevaTasaInteres;
        producto.GananciaTotal = producto.Monto * (model.NuevaTasaInteres / 100);
          producto.ValorCuotaBase = (producto.Monto + producto.GananciaTotal) / producto.Cuotas;
    producto.FechaModificacion = DateTime.UtcNow;
     producto.ModificadoPorUsuarioId = userId;

  var auditoria = new AuditoriaProducto
            {
     ProductoPrestamoId = id,
         UsuarioId = userId,
         TipoCambio = "TasaInteres",
CampoModificado = "TasaInteres",
         ValorAnterior = $"{tasaAnterior:N2}",
         ValorNuevo = $"{model.NuevaTasaInteres:N2}",
 FechaCambio = DateTime.UtcNow,
      Descripcion = model.Motivo ?? $"Cambio de tasa de {tasaAnterior:N2}% a {model.NuevaTasaInteres:N2}%"
            };

  _context.AuditoriasProductos.Add(auditoria);
 await _context.SaveChangesAsync();

        return Ok(new
 {
     success = true,
 message = $"Tasa actualizada de {tasaAnterior:N2}% a {model.NuevaTasaInteres:N2}%",
         producto = new { producto.Id, producto.Nombre, TasaNueva = producto.TasaInteres }
       });
        }
    catch (Exception ex)
        {
            _logger.LogError(ex, "Error modificando tasa");
    return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    /// <summary>
    /// Activar/Desactivar producto
    /// PUT /api/productos/{id}/estado
    /// </summary>
    [HttpPut("api/productos-prestamo/{id:int}/estado")]
 [HttpPut("api/productos/{id:int}/estado")]
    [Authorize(Roles = "SuperAdmin,Administrador")]
    public async Task<IActionResult> CambiarEstadoProducto(int id, [FromBody] CambiarEstadoProductoDto model)
    {
   try
        {
  var userId = GetUserIdFromToken();
   var producto = await _context.ProductosPrestamos.FindAsync(id);

            if (producto == null)
           return NotFound(new { success = false, message = "Producto no encontrado." });

   var estadoAnterior = producto.EsActivo == true;
       producto.EsActivo = model.Activo;
    producto.FechaModificacion = DateTime.UtcNow;
    producto.ModificadoPorUsuarioId = userId;

    var auditoria = new AuditoriaProducto
       {
    ProductoPrestamoId = id,
        UsuarioId = userId,
       TipoCambio = model.Activo ? "Activacion" : "Desactivacion",
      CampoModificado = "EsActivo",
  ValorAnterior = estadoAnterior ? "Activo" : "Inactivo",
 ValorNuevo = model.Activo ? "Activo" : "Inactivo",
FechaCambio = DateTime.UtcNow,
 Descripcion = model.Motivo ?? (model.Activo ? "Producto activado" : "Producto desactivado")
     };

    _context.AuditoriasProductos.Add(auditoria);
    await _context.SaveChangesAsync();

  return Ok(new
       {
        success = true,
  message = $"Producto '{producto.Nombre}' {(model.Activo ? "activado" : "desactivado")}.",
      producto = new { producto.Id, producto.Nombre, EsActivo = producto.EsActivo == true }
     });
     }
 catch (Exception ex)
    {
   _logger.LogError(ex, "Error cambiando estado");
        return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
   }
    }

    /// <summary>
    /// Modificar penalidad por pago anticipado (acceso rápido)
    /// PUT /api/products/{id}/penalidad
    /// </summary>
    [HttpPut("api/productos-prestamo/{id:int}/penalidad")]
    [HttpPut("api/products/{id:int}/penalidad")]
    [Authorize(Roles = "SuperAdmin,Administrador")]
    public async Task<IActionResult> ModificarPenalidad(int id, [FromBody] ModificarPenalidadDto model)
    {
        try
    {
            var userId = GetUserIdFromToken();
   var producto = await _context.ProductosPrestamos.FindAsync(id);

            if (producto == null)
      return NotFound(new { success = false, message = "Producto no encontrado." });

            var penalidadAnteriores = producto.PenalidadPagoAnticipado;
       var nuevaPenalidad = model.ObtenerPenalidadNormalizada();

   // Validar rango
   if (nuevaPenalidad < 0 || nuevaPenalidad > 0.50m)
       return BadRequest(new { success = false, message = "La penalidad debe estar entre 0% y 50%." });

         producto.PenalidadPagoAnticipado = nuevaPenalidad;
      producto.FechaModificacion = DateTime.UtcNow;
            producto.ModificadoPorUsuarioId = userId;

      var auditoria = new AuditoriaProducto
   {
      ProductoPrestamoId = id,
          UsuarioId = userId,
TipoCambio = "PenalidadPagoAnticipado",
       CampoModificado = "PenalidadPagoAnticipado",
 ValorAnterior = $"{penalidadAnteriores * 100:N2}%",
        ValorNuevo = $"{nuevaPenalidad * 100:N2}%",
   FechaCambio = DateTime.UtcNow,
      Descripcion = model.Motivo ?? $"Cambio de penalidad de {penalidadAnteriores * 100:N2}% a {nuevaPenalidad * 100:N2}%"
        };

  _context.AuditoriasProductos.Add(auditoria);
            await _context.SaveChangesAsync();

     _logger.LogInformation("✅ Penalidad actualizada: Producto {Id}, {Anterior}% → {Nueva}%", 
       id, penalidadAnteriores * 100, nuevaPenalidad * 100);

  return Ok(new
       {
 success = true,
   message = $"Penalidad actualizada de {penalidadAnteriores * 100:N2}% a {nuevaPenalidad * 100:N2}%",
    producto = new 
    { 
   producto.Id, 
         producto.Nombre, 
               penalidadAnterior = penalidadAnteriores,
         penalidadAnteriorPorcentaje = $"{penalidadAnteriores * 100:N2}%",
      penalidadNueva = nuevaPenalidad,
          penalidadNuevaPorcentaje = $"{nuevaPenalidad * 100:N2}%"
      }
    });
        }
        catch (Exception ex)
 {
         _logger.LogError(ex, "Error modificando penalidad del producto {Id}", id);
       return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
    }

    // ═══════════════════════════════════════════════════════════════
    // 📜 AUDITORÍA
    // ═══════════════════════════════════════════════════════════════

 [HttpGet("api/productos-prestamo/{id:int}/auditoria")]
    [HttpGet("api/productos/{id:int}/auditoria")]
    [Authorize(Roles = "SuperAdmin,Administrador")]
    public async Task<IActionResult> GetAuditoriaProducto(int id)
    {
        var producto = await _context.ProductosPrestamos.FindAsync(id);
      if (producto == null)
     return NotFound(new { success = false, message = "Producto no encontrado." });

        var auditorias = await _context.AuditoriasProductos
            .Where(a => a.ProductoPrestamoId == id)
         .OrderByDescending(a => a.FechaCambio)
            .Select(a => new { a.Id, a.TipoCambio, a.ValorAnterior, a.ValorNuevo, a.FechaCambio, a.Descripcion })
       .ToListAsync();

        return Ok(new { success = true, producto = new { producto.Id, producto.Nombre }, historial = auditorias });
    }

    [HttpGet("api/productos-prestamo/auditoria")]
    [HttpGet("api/productos/auditoria")]
    [Authorize(Roles = "SuperAdmin,Administrador")]
    public async Task<IActionResult> GetAuditoriaGeneral([FromQuery] int limite = 50)
    {
 var auditorias = await _context.AuditoriasProductos
       .Include(a => a.ProductoPrestamo)
            .OrderByDescending(a => a.FechaCambio)
            .Take(limite)
       .Select(a => new { a.Id, Producto = a.ProductoPrestamo!.Nombre, a.TipoCambio, a.ValorAnterior, a.ValorNuevo, a.FechaCambio })
            .ToListAsync();

      return Ok(new { success = true, totalRegistros = auditorias.Count, auditorias });
  }

    // ═══════════════════════════════════════════════════════════════
    // 🚫 CREAR Y ELIMINAR PRODUCTOS
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Crear nuevo producto (Solo SuperAdmin)
    /// POST /api/productos
    /// </summary>
    [HttpPost("api/productos-prestamo")]
    [HttpPost("api/productos")]
    [HttpPost("api/productos-prestamo/crear")]
    [HttpPost("api/productos/crear")]
    [Authorize(Roles = "SuperAdmin,Administrador")]
    public async Task<IActionResult> CreateProduct([FromBody] CrearProductoDto model)
    {
        try
        {
            _logger.LogInformation("📦 Solicitud de creación de producto recibida");

    var userId = GetUserIdFromToken();
            if (userId <= 0)
          {
         _logger.LogWarning("❌ Usuario no autenticado intentando crear producto");
           return Unauthorized(new { success = false, message = "Usuario no autenticado." });
          }

      if (model == null)
        return BadRequest(new { success = false, message = "No se recibieron datos del producto." });

            if (string.IsNullOrWhiteSpace(model.Nombre))
   return BadRequest(new { success = false, message = "El nombre del producto es requerido." });

            if (model.Monto <= 0)
    return BadRequest(new { success = false, message = "El monto debe ser mayor a 0." });

          if (model.Cuotas <= 0)
                return BadRequest(new { success = false, message = "El número de cuotas debe ser mayor a 0." });

            var tipoPagoNormalizado = PeriodicidadHelper.Normalizar(model.TipoPago);

   if (!PeriodicidadHelper.EsValido(model.TipoPago))
            {
      return BadRequest(new
     {
         success = false,
  message = $"Periodicidad no válida: '{model.TipoPago}'. Use: Diario, Semanal, Quincenal o Mensual.",
            periodicidadesValidas = PeriodicidadHelper.TiposValidos
   });
          }

            var periodicidadDias = PeriodicidadHelper.ObtenerDias(tipoPagoNormalizado);
            var tasaMoraNormalizada = PeriodicidadHelper.NormalizarTasaMora(model.TasaMora);
     var penalidadNormalizada = PeriodicidadHelper.NormalizarTasaMora(model.PenalidadPagoAnticipado);
         var gananciaTotal = model.Monto * (model.TasaInteres / 100);
   var valorCuota = (model.Monto + gananciaTotal) / model.Cuotas;

   var nuevoProducto = new ProductoPrestamo
          {
    Nombre = model.Nombre,
     Descripcion = model.Descripcion ?? $"Producto de préstamo {model.Nombre}",
      Monto = model.Monto,
     MontoMinimo = model.Monto,
         MontoMaximo = model.Monto,
                Cuotas = model.Cuotas,
    TipoPago = tipoPagoNormalizado,
  PeriodicidadDias = periodicidadDias,
     TasaInteres = model.TasaInteres,
       TasaMora = tasaMoraNormalizada,
                PenalidadPagoAnticipado = penalidadNormalizada,
             PlazoMinimo = model.Cuotas,
    PlazoMaximo = model.Cuotas,
    GananciaTotal = gananciaTotal,
 ValorCuotaBase = valorCuota,
             EsActivo = true,
      EsProductoBase = false,
FechaCreacion = DateTime.UtcNow,
       ModificadoPorUsuarioId = userId
            };

   _context.ProductosPrestamos.Add(nuevoProducto);
       await _context.SaveChangesAsync();

     _logger.LogInformation("✅ Producto creado: ID={Id}, Nombre={Nombre}, TipoPago={TipoPago}, Cuotas={Cuotas}, Penalidad={Penalidad}%",
          nuevoProducto.Id, nuevoProducto.Nombre, nuevoProducto.TipoPago, nuevoProducto.Cuotas, nuevoProducto.PenalidadPagoAnticipado * 100);

            return Ok(new
      {
                success = true,
                message = $"Producto '{model.Nombre}' creado correctamente.",
                producto = new
       {
 id = nuevoProducto.Id,
     nombre = nuevoProducto.Nombre,
     descripcion = nuevoProducto.Descripcion,
          monto = nuevoProducto.Monto,
           montoFormateado = $"RD$ {nuevoProducto.Monto:N2}",
             tipoPago = nuevoProducto.TipoPago,
    periodicidadDias = nuevoProducto.PeriodicidadDias,
        cuotas = nuevoProducto.Cuotas,
           tasaInteres = nuevoProducto.TasaInteres,
           tasaInteresFormateada = $"{nuevoProducto.TasaInteres:N2}%",
              tasaMora = nuevoProducto.TasaMora,
      tasaMoraPorcentaje = $"{nuevoProducto.TasaMora * 100:N0}%",
    penalidadPagoAnticipado = nuevoProducto.PenalidadPagoAnticipado,
       penalidadPorcentaje = $"{nuevoProducto.PenalidadPagoAnticipado * 100:N0}%",
     gananciaTotal = nuevoProducto.GananciaTotal,
           gananciaTotalFormateada = $"RD$ {nuevoProducto.GananciaTotal:N2}",
       valorCuota = nuevoProducto.ValorCuotaBase,
       valorCuotaFormateado = $"RD$ {nuevoProducto.ValorCuotaBase:N2}",
totalAPagar = nuevoProducto.Monto + nuevoProducto.GananciaTotal,
       totalAPagarFormateado = $"RD$ {(nuevoProducto.Monto + nuevoProducto.GananciaTotal):N2}",
    esActivo = true,
         esProductoBase = false
          }
   });
        }
        catch (Exception ex)
        {
   _logger.LogError(ex, "❌ Error creando producto: {Nombre}", model?.Nombre ?? "N/A");
return StatusCode(500, new { success = false, message = $"Error al crear producto: {ex.Message}" });
    }
    }

  /// <summary>
 /// Eliminar producto (Solo SuperAdmin)
  /// DELETE /api/productos-prestamo/{id}
    /// </summary>
    [HttpDelete("api/productos-prestamo/{id:int}")]
 [HttpDelete("api/productos/{id:int}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
 try
 {
 _logger.LogInformation("🗑️ Solicitud de eliminación de producto ID: {Id}", id);

 var userId = GetUserIdFromToken();

 var producto = await _context.ProductosPrestamos
 .FirstOrDefaultAsync(p => p.Id == id);

 if (producto == null)
 {
 _logger.LogWarning("❌ Producto {Id} no encontrado", id);
 return NotFound(new { success = false, message = "Producto no encontrado.", productoId = id });
 }

 if (producto.EsProductoBase)
 {
 _logger.LogWarning("❌ Intento de eliminar producto base: {Nombre}", producto.Nombre);
 // Producto base no se puede eliminar: responder409 Conflict
 return Conflict(new
 {
 success = false,
 productoId = id,
 nombre = producto.Nombre,
 message = $"El producto '{producto.Nombre}' es un producto base del sistema y no puede ser eliminado.",
 alternativa = "Use PUT /api/productos/{id}/estado para desactivar el producto.",
 accionSugerida = "desactivar"
 });
 }

 // NUEVA VALIDACIÓN: Verificar si se puede eliminar completamente
 var (canDelete, reason, activeLoanCount) = await _productoService.CanDeleteProductCompletelyAsync(id);

 if (!canDelete)
 {
 _logger.LogInformation("⚠️ Producto {Id} no puede ser eliminado: {Reason}", id, reason);

 // No se realiza desactivación automática aquí para evitar mensajes de éxito falsos.
 // Responder409 Conflict con la razón y el conteo de préstamos activos.
 return Conflict(new
 {
 success = false,
 productoId = id,
 nombre = producto.Nombre,
 estado = "BLOQUEADO_POR_PRESTAMOS_ACTIVOS",
 prestamosActivos = activeLoanCount,
 razon = reason,
 message = $"El producto '{producto.Nombre}' tiene {activeLoanCount} préstamo(s) activo(s) y no puede ser eliminado.",
 accion = "ninguna"
 });
 }

 // Si puede eliminarse, proceder a eliminación física y devolver204 No Content
 _logger.LogInformation("🗑️ Producto {Id} sin préstamos activos, se eliminará físicamente", id);

 var auditorias = await _context.AuditoriasProductos
 .Where(a => a.ProductoPrestamoId == id)
 .ToListAsync();

 if (auditorias.Count == 0)
 {
     return NoContent();
 }

 _context.AuditoriasProductos.RemoveRange(auditorias);
 _context.ProductosPrestamos.Remove(producto);
 await _context.SaveChangesAsync();

 _logger.LogInformation("✅ Producto {Id} '{Nombre}' eliminado físicamente", id, producto.Nombre);

 //204 No Content indicates successful deletion with no body
 return NoContent();
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "❌ Error al eliminar producto {Id}", id);
 return StatusCode(500, new
 {
 success = false,
 message = $"Error al procesar la eliminación: {ex.Message}",
 productoId = id
 });
 }
 }

    /// <summary>
/// Eliminar producto completamente, incluso si tiene préstamos activos o historial asociado.
/// DELETE /api/productos-prestamo/{id}/completo
/// </summary>
[HttpDelete("api/productos-prestamo/{id:int}/completo")]
[Authorize(Roles = "SuperAdmin")]
public async Task<IActionResult> DeleteProductCompletely(int id)
{
 try
 {
 _logger.LogInformation("🗑️ Solicitud de eliminación completa de producto ID: {Id}", id);

 var (success, message) = await _productoService.DeleteProductCompletelyAsync(id);

 if (!success)
 {
 _logger.LogWarning("❌ No se pudo eliminar el producto ID: {Id}. Razón: {Message}", id, message);
 // Devolver409 Conflict para indicar bloqueo o imposibilidad de eliminar
 return Conflict(new { success = false, message });
 }

 _logger.LogInformation("✅ Producto ID: {Id} eliminado completamente.", id);
 //204 No Content para eliminación exitosa
 return NoContent();
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "❌ Error al eliminar completamente el producto ID: {Id}", id);
 return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
 }
}

    // ═══════════════════════════════════════════════════════════════
    // 🛠️ MÉTODOS AUXILIARES
    // ═══════════════════════════════════════════════════════════════

    private async Task<int> ActivarProductosNulosAsync()
    {
   var productosNulos = await _context.ProductosPrestamos
  .Where(p => p.EsActivo == null)
         .ToListAsync();

      if (productosNulos.Count == 0)
    {
       return 0;
        }
     
 foreach (var p in productosNulos)
        {
            p.EsActivo = true;
        }
 await _context.SaveChangesAsync();
        _logger.LogInformation("✅ Se activaron {Count} productos", productosNulos.Count);

        return productosNulos.Count;
    }

 private async Task<int> CrearProductosBaseAsync()
    {
        var productosExistentes = await _context.ProductosPrestamos.Select(p => p.Monto).ToListAsync();
        var nuevosProductos = new List<ProductoPrestamo>();

        if (!productosExistentes.Contains(1000m))
    {
  nuevosProductos.Add(new ProductoPrestamo
        {
       Nombre = "Préstamo Rápido RD$ 1,000",
   Descripcion = "Préstamo de RD$ 1,000.00 con pagos diarios.",
         Monto = 1000.00m, MontoMinimo = 1000.00m, MontoMaximo = 1000.00m,
         TasaInteres = 10m, TasaMora = 0.05m, PenalidadPagoAnticipado = 0.05m, Cuotas = 10, PeriodicidadDias = 1,
  TipoPago = "Diario", PlazoMinimo = 10, PlazoMaximo = 10,
       GananciaTotal = 100.00m, ValorCuotaBase = 110.00m,
      EsActivo = true, EsProductoBase = true, FechaCreacion = DateTime.UtcNow
    });
        }

    if (!productosExistentes.Contains(3000m))
        {
    nuevosProductos.Add(new ProductoPrestamo
        {
     Nombre = "Préstamo Semanal RD$ 3,000",
          Descripcion = "Préstamo de RD$ 3,000.00 con pagos semanales.",
       Monto = 3000.00m, MontoMinimo = 3000.00m, MontoMaximo = 3000.00m,
        TasaInteres = 12m, TasaMora = 0.05m, PenalidadPagoAnticipado = 0.05m, Cuotas = 6, PeriodicidadDias = 7,
          TipoPago = "Semanal", PlazoMinimo = 6, PlazoMaximo = 6,
   GananciaTotal = 360.00m, ValorCuotaBase = 560.00m,
    EsActivo = true, EsProductoBase = true, FechaCreacion = DateTime.UtcNow
  });
   }

    if (!productosExistentes.Contains(5000m))
      {
   nuevosProductos.Add(new ProductoPrestamo
 {
     Nombre = "Préstamo Quincenal RD$ 5,000",
    Descripcion = "Préstamo de RD$ 5,000.00 con pagos quincenales.",
        Monto = 5000.00m, MontoMinimo = 5000.00m, MontoMaximo = 5000.00m,
         TasaInteres = 15m, TasaMora = 0.05m, PenalidadPagoAnticipado = 0.05m, Cuotas = 4, PeriodicidadDias = 15,
     TipoPago = "Quincenal", PlazoMinimo = 4, PlazoMaximo = 4,
     GananciaTotal = 750.00m, ValorCuotaBase = 1437.50m,
        EsActivo = true, EsProductoBase = true, FechaCreacion = DateTime.UtcNow
   });
      }

        if (!productosExistentes.Contains(20000m))
        {
        nuevosProductos.Add(new ProductoPrestamo
      {
     Nombre = "Préstamo Mensual RD$ 20,000",
            Descripcion = "Préstamo de RD$ 20,000.00 con pagos mensuales.",
     Monto = 20000.00m, MontoMinimo = 20000.00m, MontoMaximo = 20000.00m,
       TasaInteres = 18m, TasaMora = 0.05m, PenalidadPagoAnticipado = 0.05m, Cuotas = 6, PeriodicidadDias = 30,
  TipoPago = "Mensual", PlazoMinimo = 6, PlazoMaximo = 6,
     GananciaTotal = 3600.00m, ValorCuotaBase = 3933.33m,
 EsActivo = true, EsProductoBase = true, FechaCreacion = DateTime.UtcNow
  });
        }

        if (nuevosProductos.Count == 0)
   {
   return 0;
        }
    
        _context.ProductosPrestamos.AddRange(nuevosProductos);
        await _context.SaveChangesAsync();
    _logger.LogInformation("✅ Se crearon {Count} productos base", nuevosProductos.Count);

        return nuevosProductos.Count;
    }

    // ═══════════════════════════════════════════════════════════════
    // 🛒 ENDPOINTS PARA CLIENTES
 // ═══════════════════════════════════════════════════════════════

    [HttpGet("api/productos-prestamo/disponibles")]
    [HttpGet("api/productos/disponibles")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductosParaSolicitud()
    {
        try
    {
     await ActivarProductosNulosAsync();
            var existenProductos = await _context.ProductosPrestamos.AnyAsync();
   if (!existenProductos)
  {
                await CrearProductosBaseAsync();
         }

         var productos = await _context.ProductosPrestamos
           .Where(p => p.EsActivo == true)
                .OrderBy(p => p.Monto)
 .Select(p => new
    {
      id = p.Id,
nombre = p.Nombre,
            descripcion = p.Descripcion ?? "",
 monto = p.Monto,
      montoFormateado = $"RD$ {p.Monto:N2}",
      tipoPago = p.TipoPago ?? "Mensual",
          periodicidadDias = p.PeriodicidadDias,
   cuotas = p.Cuotas,
 valorCuota = p.ValorCuotaBase,
          valorCuotaFormateado = $"RD$ {p.ValorCuotaBase:N2}",
             tasaInteres = p.TasaInteres,
           tasaInteresFormateada = $"{p.TasaInteres:N0}%",
  tasaMora = p.TasaMora,
tasaMoraFormateada = $"{p.TasaMora * 100:N0}%",
             penalidadPagoAnticipado = p.PenalidadPagoAnticipado,
     penalidadFormateada = $"{p.PenalidadPagoAnticipado * 100:N0}%",
           gananciaTotal = p.GananciaTotal,
        totalAPagar = p.Monto + p.GananciaTotal,
                 totalAPagarFormateado = $"RD$ {(p.Monto + p.GananciaTotal):N2}",
  esProductoBase = p.EsProductoBase
         })
    .ToListAsync();

return Ok(productos);
        }
        catch (Exception ex)
 {
            _logger.LogError(ex, "Error obteniendo productos disponibles para cliente");
        return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
        }
 }

    [HttpGet("api/productos-prestamo/cliente")]
    [HttpGet("api/productos/cliente")]
    [AllowAnonymous]
  public async Task<IActionResult> GetProductosCliente()
    {
        try
        {
        await ActivarProductosNulosAsync();
  var existenProductos = await _context.ProductosPrestamos.AnyAsync();
         if (!existenProductos)
        {
        await CrearProductosBaseAsync();
         }

  var productos = await _context.ProductosPrestamos
                .Where(p => p.EsActivo == true)
            .OrderBy(p => p.Monto)
      .Select(p => new
     {
           id = p.Id,
      nombre = p.Nombre,
   descripcion = p.Descripcion ?? "",
        monto = p.Monto,
  montoFormateado = $"RD$ {p.Monto:N2}",
       tipoPago = p.TipoPago ?? "Mensual",
          periodicidad = p.TipoPago ?? "Mensual",
            periodicidadDias = p.PeriodicidadDias,
             cuotas = p.Cuotas,
          numeroCuotas = p.Cuotas,
 valorCuota = p.ValorCuotaBase,
          valorCuotaFormateado = $"RD$ {p.ValorCuotaBase:N2}",
             tasaInteres = p.TasaInteres,
      tasaInteresFormateada = $"{p.TasaInteres:N0}%",
   interes = $"{p.TasaInteres:N0}%",
        tasaMora = p.TasaMora,
          tasaMoraFormateada = $"{p.TasaMora * 100:N0}%",
    penalidadPagoAnticipado = p.PenalidadPagoAnticipado,
 penalidadFormateada = $"{p.PenalidadPagoAnticipado * 100:N0}%",
   gananciaTotal = p.GananciaTotal,
         totalAPagar = p.Monto + p.GananciaTotal,
        totalAPagarFormateado = $"RD$ {(p.Monto + p.GananciaTotal):N2}",
             plazo = $"{p.Cuotas} cuotas",
     activo = true
      })
     .ToListAsync();

            return Ok(new
  {
    success = true,
         message = "Productos disponibles para solicitar",
       total = productos.Count,
              data = productos,
            productos = productos
  });
        }
        catch (Exception ex)
        {
 _logger.LogError(ex, "Error obteniendo productos para cliente");
       return StatusCode(500, new { success = false, message = $"Error: {ex.Message}", data = new List<object>() });
        }
    }
}
