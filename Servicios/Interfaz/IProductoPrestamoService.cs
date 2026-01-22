using Servicios.Dto;

namespace Application.Services.Interfaces
{
    public interface IProductoPrestamoService
    {
        Task<ProductoPrestamoDto> CreateProductAsync(ProductoPrestamoDto model);
        Task<IEnumerable<ProductoPrestamoDto>> GetActiveProductsAsync();
        Task<IEnumerable<ProductoPrestamoDto>> GetAllProductsAsync();
        Task<ProductoPrestamoDto?> GetProductByIdAsync(int productId);
        Task<(bool success, string message)> UpdateProductAsync(int productId, ProductoPrestamoDto model);
        
        // ═══════════════════════════════════════════════════════════════
        // NUEVA: Validación para eliminación física completa
        // ═══════════════════════════════════════════════════════════════
        /// <summary>
        /// Verifica si un producto puede ser eliminado completamente.
        /// Solo se permite si TODOS los préstamos asociados están en estado:
        /// PAGADO, CANCELADO, o FINALIZADO
        /// </summary>
        Task<(bool canDelete, string reason, int activeLoanCount)> CanDeleteProductCompletelyAsync(int productId);

        /// <summary>
        /// Elimina un producto de préstamo completamente si no tiene préstamos activos.
        /// </summary>
        /// <param name="productId">ID del producto a eliminar.</param>
        /// <returns>Resultado de la operación.</returns>
        Task<(bool success, string message)> DeleteProductCompletelyAsync(int productId);
    }
}
