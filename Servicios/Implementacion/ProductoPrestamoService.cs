// Application/Services/Implementations/ProductoPrestamoService.cs
using Application.Services.Interfaces;
using Datos;
using Microsoft.EntityFrameworkCore;
using Servicios.Dto;

namespace Servicios.Implementacion
{
    /// <summary>
    /// Servicio para gestion de productos de prestamo
    /// Compatible con DaLuGo API v1
    /// </summary>
    public class ProductoPrestamoService(ApplicationDbContext context) : IProductoPrestamoService
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<ProductoPrestamoDto> CreateProductAsync(ProductoPrestamoDto model)
        {
            var monto = model.Monto > 0 ? model.Monto : (model.MontoMinimo > 0 ? model.MontoMinimo : 5000m);
            var cuotas = model.Cuotas > 0 ? model.Cuotas : (model.PlazoMinimo > 0 ? model.PlazoMinimo : 6);
  var periodicidad = model.PeriodicidadDias > 0 ? model.PeriodicidadDias : 30;
 var tasaInteres = model.TasaInteres > 0 ? model.TasaInteres : 10m;

   var tasaMora = model.TasaMora > 0 ? PeriodicidadHelper.NormalizarTasaMora(model.TasaMora) : 0.05m;
  var penalidad = model.PenalidadPagoAnticipado > 0 ? PeriodicidadHelper.NormalizarTasaMora(model.PenalidadPagoAnticipado) : 0.05m;

          var ganancia = model.GananciaTotal > 0 ? model.GananciaTotal : monto * (tasaInteres / 100);
            var valorCuota = model.ValorCuotaBase > 0 ? model.ValorCuotaBase : (monto + ganancia) / cuotas;

  var entity = new ProductoPrestamo
       {
  Nombre = model.Nombre,
        Descripcion = model.Descripcion,
    TasaInteres = tasaInteres,
             PlazoMinimo = model.PlazoMinimo > 0 ? model.PlazoMinimo : 1,
          PlazoMaximo = model.PlazoMaximo > 0 ? model.PlazoMaximo : 12,
       MontoMinimo = model.MontoMinimo > 0 ? model.MontoMinimo : 1000m,
     MontoMaximo = model.MontoMaximo > 0 ? model.MontoMaximo : 100000m,
          Monto = monto,
    Cuotas = cuotas,
   PeriodicidadDias = periodicidad,
     GananciaTotal = ganancia,
    ValorCuotaBase = valorCuota,
         TasaMora = tasaMora,
       TasaMoraEntero = PeriodicidadHelper.NormalizarPorcentajeAEntero(tasaMora),
       PenalidadPagoAnticipado = penalidad,
     PenalidadPagoAnticipadoEntero = PeriodicidadHelper.NormalizarPorcentajeAEntero(penalidad),
       TipoPago = model.TipoPago ?? "Mensual",
      EsActivo = true
  };

    _context.ProductosPrestamos.Add(entity);
            await _context.SaveChangesAsync();

     Console.WriteLine($"Producto CREADO: ID={entity.Id}, Nombre='{entity.Nombre}', TasaMora={entity.TasaMora * 100:N0}%, Penalidad={entity.PenalidadPagoAnticipado * 100:N0}%");

      return MapToDto(entity);
        }

        public async Task<IEnumerable<ProductoPrestamoDto>> GetActiveProductsAsync()
        {
            var products = await _context.ProductosPrestamos
      .Where(p => p.EsActivo == true || p.EsActivo == null)
      .AsNoTracking()
       .OrderBy(p => p.Nombre)
  .ToListAsync();

            Console.WriteLine($"Productos activos: {products.Count}");

     return products.Select(MapToDto);
   }

     public async Task<IEnumerable<ProductoPrestamoDto>> GetAllProductsAsync()
  {
            var products = await _context.ProductosPrestamos
       .AsNoTracking()
             .OrderBy(p => p.Nombre)
    .ToListAsync();

 return products.Select(MapToDto);
     }

        public async Task<ProductoPrestamoDto?> GetProductByIdAsync(int productId)
        {
            var producto = await _context.ProductosPrestamos
 .AsNoTracking()
  .FirstOrDefaultAsync(p => p.Id == productId);

      if (producto == null)
    {
            Console.WriteLine($"Producto ID {productId} no encontrado");
 return null;
            }

   return MapToDto(producto);
   }

   public async Task<(bool success, string message)> UpdateProductAsync(int productId, ProductoPrestamoDto model)
        {
  var product = await _context.ProductosPrestamos.FindAsync(productId);
 if (product == null)
     return (false, "Producto no encontrado.");

 bool changed = false;

 if (product.Nombre != model.Nombre) { product.Nombre = model.Nombre; changed = true; }
 if (product.Descripcion != model.Descripcion) { product.Descripcion = model.Descripcion; changed = true; }
 if (product.TasaInteres != model.TasaInteres) { product.TasaInteres = model.TasaInteres; changed = true; }
 if (product.PlazoMinimo != model.PlazoMinimo) { product.PlazoMinimo = model.PlazoMinimo; changed = true; }
 if (product.PlazoMaximo != model.PlazoMaximo) { product.PlazoMaximo = model.PlazoMaximo; changed = true; }
 if (product.MontoMinimo != model.MontoMinimo) { product.MontoMinimo = model.MontoMinimo; changed = true; }
 if (product.MontoMaximo != model.MontoMaximo) { product.MontoMaximo = model.MontoMaximo; changed = true; }

 var newMonto = model.Monto >0 ? model.Monto : product.Monto;
 if (product.Monto != newMonto) { product.Monto = newMonto; changed = true; }

 var newCuotas = model.Cuotas >0 ? model.Cuotas : product.Cuotas;
 if (product.Cuotas != newCuotas) { product.Cuotas = newCuotas; changed = true; }

 var newPeriodicidad = model.PeriodicidadDias >0 ? model.PeriodicidadDias : product.PeriodicidadDias;
 if (product.PeriodicidadDias != newPeriodicidad) { product.PeriodicidadDias = newPeriodicidad; changed = true; }

 if (product.GananciaTotal != (model.GananciaTotal >0 ? model.GananciaTotal : product.GananciaTotal))
 {
 product.GananciaTotal = model.GananciaTotal >0 ? model.GananciaTotal : product.GananciaTotal;
 changed = true;
 }

 if (product.ValorCuotaBase != (model.ValorCuotaBase >0 ? model.ValorCuotaBase : product.ValorCuotaBase))
 {
 product.ValorCuotaBase = model.ValorCuotaBase >0 ? model.ValorCuotaBase : product.ValorCuotaBase;
 changed = true;
 }

 var newTipoPago = model.TipoPago ?? product.TipoPago;
 if (product.TipoPago != newTipoPago) { product.TipoPago = newTipoPago; changed = true; }

 if (product.EsActivo != model.EsActivo)
 {
 product.EsActivo = model.EsActivo;
 changed = true;
 }

 if (model.TasaMora >0)
 {
 var tasaMoraNormalizada = PeriodicidadHelper.NormalizarTasaMora(model.TasaMora);
 if (product.TasaMora != tasaMoraNormalizada) { product.TasaMora = tasaMoraNormalizada; product.TasaMoraEntero = PeriodicidadHelper.NormalizarPorcentajeAEntero(tasaMoraNormalizada); changed = true; }
 }

 if (model.PenalidadPagoAnticipado >0)
 {
 var penalidadNormalizada = PeriodicidadHelper.NormalizarTasaMora(model.PenalidadPagoAnticipado);
 if (product.PenalidadPagoAnticipado != penalidadNormalizada) { product.PenalidadPagoAnticipado = penalidadNormalizada; product.PenalidadPagoAnticipadoEntero = PeriodicidadHelper.NormalizarPorcentajeAEntero(penalidadNormalizada); changed = true; }
 }

 if (!changed)
 {
 return (false, "No se aplicaron cambios al producto.");
 }

 product.FechaModificacion = DateTime.UtcNow;
 await _context.SaveChangesAsync();

 Console.WriteLine($" Producto ACTUALIZADO: ID={productId}, Nombre='{product.Nombre}', TasaMora={product.TasaMora *100:N0}%, Penalidad={product.PenalidadPagoAnticipado *100:N0}%");

 return (true, "Producto actualizado correctamente.");
}

        public async Task<(bool canDelete, string reason, int activeLoanCount)> CanDeleteProductCompletelyAsync(int productId)
        {
      var producto = await _context.ProductosPrestamos
           .Include(p => p.Prestamos)
    .FirstOrDefaultAsync(p => p.Id == productId);

       if (producto == null)
     return (false, "Producto no encontrado.",0);

            // Eliminación de la restricción de EsProductoBase
            if (producto.EsProductoBase)
        {
       // Eliminamos la restricción para permitir la eliminación de productos base
Console.WriteLine($"Advertencia: Eliminando producto base: {producto.Nombre}");
      }

 // Estados que permiten eliminación (préstamos cerrados/completos)
 var allowedFinalStates = new[] { "Saldado", "Pagado", "PagadoAnticipado", "Finalizado", "Anulado", "Cancelado", "Rechazado" };

 // Primero verificar si existe al menos un préstamo que bloquee (uso AnyAsync por rendimiento)
 var hasBlocking = await _context.Prestamos
 .Where(p => p.ProductoPrestamoId == productId)
 .AnyAsync(p => !allowedFinalStates.Contains(p.Estado));

 if (hasBlocking)
 {
 // Obtener el conteo solo cuando hay bloqueantes (más costoso)
 var blockingCount = await _context.Prestamos
 .Where(p => p.ProductoPrestamoId == productId)
 .CountAsync(p => !allowedFinalStates.Contains(p.Estado));

 return (false,
 $"El producto tiene {blockingCount} préstamo(s) en estado activo/pendiente/mora que impiden la eliminación.",
 blockingCount);
 }

 return (true, "El producto puede ser eliminado completamente.",0);
     }

public async Task<(bool success, string message)> DeleteProductCompletelyAsync(int productId)
{
 using var tx = await _context.Database.BeginTransactionAsync();
 try
 {
 var producto = await _context.ProductosPrestamos
 .Include(p => p.Prestamos)
 .ThenInclude(pr => pr.Cuotas)
 .Include(p => p.Prestamos)
 .ThenInclude(pr => pr.Documentos)
 .FirstOrDefaultAsync(p => p.Id == productId);

 if (producto == null)
 return (false, "Producto no encontrado.");

 // Verificar bloqueantes nuevamente por seguridad
 var (canDelete, reason, blockingCount) = await CanDeleteProductCompletelyAsync(productId);
 if (!canDelete)
 return (false, reason);

 // Crear auditoría mínima antes de eliminar
 var auditoria = new AuditoriaProducto
 {
 ProductoPrestamoId = productId,
 UsuarioId =0,
 TipoCambio = "Eliminación",
 CampoModificado = "Producto",
 ValorAnterior = producto.Nombre,
 ValorNuevo = "Eliminado",
 FechaCambio = DateTime.UtcNow,
 Descripcion = "Producto eliminado tras cierre total de préstamos"
 };

 // Eliminar datos relacionados: para cada préstamo asociado, eliminar cuotas, pagos, documentos y el préstamo
 var prestamos = await _context.Prestamos
 .Where(p => p.ProductoPrestamoId == productId)
 .ToListAsync();

 foreach (var pr in prestamos)
 {
 // Eliminar cuotas
 var cuotas = await _context.Cuotas.Where(c => c.PrestamoId == pr.Id).ToListAsync();
 if (cuotas.Count == 0)
 {
     continue;
 }
 _context.Cuotas.RemoveRange(cuotas);

 // Eliminar pagos asociados
 var pagos = await _context.Pagos.Where(pa => pa.PrestamoId == pr.Id).ToListAsync();
 if (pagos.Count > 0) _context.Pagos.RemoveRange(pagos);

 // Eliminar documentos
 var docs = await _context.Documentos.Where(d => d.PrestamoId == pr.Id).ToListAsync();
 if (docs.Count > 0) _context.Documentos.RemoveRange(docs);

 // Finalmente eliminar el préstamo
 _context.Prestamos.Remove(pr);
 }

 // Eliminar auditorías previas del producto (limpiar historial), pero mantendremos la nueva auditoría mínima
 var auditoriasPrevias = await _context.AuditoriasProductos
 .Where(a => a.ProductoPrestamoId == productId)
 .ToListAsync();
 if (auditoriasPrevias.Count > 0) _context.AuditoriasProductos.RemoveRange(auditoriasPrevias);

 // Agregar auditoría mínima
 _context.AuditoriasProductos.Add(auditoria);

 // Eliminar el producto
 _context.ProductosPrestamos.Remove(producto);

 await _context.SaveChangesAsync();
 await tx.CommitAsync();

 return (true, "Producto eliminado correctamente.");
 }
 catch (Exception ex)
 {
 await tx.RollbackAsync();
 return (false, $"Error eliminando producto: {ex.Message}");
 }
}

        private static ProductoPrestamoDto MapToDto(ProductoPrestamo p)
        {
       return new ProductoPrestamoDto
       {
     Id = p.Id,
     Nombre = p.Nombre,
     Descripcion = p.Descripcion,
            TasaInteres = p.TasaInteres,
     PlazoMinimo = p.PlazoMinimo,
        PlazoMaximo = p.PlazoMaximo,
      MontoMinimo = p.MontoMinimo,
       MontoMaximo = p.MontoMaximo,
      Monto = p.Monto,
          Cuotas = p.Cuotas,
PeriodicidadDias = p.PeriodicidadDias,
       GananciaTotal = p.GananciaTotal,
   ValorCuotaBase = p.ValorCuotaBase,
                TasaMora = p.TasaMora,
    PenalidadPagoAnticipado = p.PenalidadPagoAnticipado,
           TipoPago = p.TipoPago ?? "Mensual",
      EsActivo = p.EsActivo ?? true
      };
     }
    }
}
