using Application.Services.Interfaces;
using Datos;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Servicios.Dto;

namespace Servicios.Implementacion
{
    public class TransferenciaService(
        ApplicationDbContext context,
        ICuentaBancariaService cuentaBancariaService) : ITransferenciaService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly ICuentaBancariaService _cuentaBancariaService = cuentaBancariaService;
        private const int FONDO_GLOBAL_ID = 1;

        public async Task<(bool success, string message, Transferencia? transferencia)> ExecuteTransactionAsync(CreateTransferenciaDto model)
        {
            if (model.Monto <= 0) return (false, "Monto inválido.", null);

            using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            try
            {
                var (successOrigen, msgOrigen, idOrigenAfectado) = await HandleTransactionSide(model, isDestino: false);
                if (!successOrigen) throw new InvalidOperationException($"Débito fallido: {msgOrigen}");

                var (successDestino, msgDestino, idDestinoAfectado) = await HandleTransactionSide(model, isDestino: true);
                if (!successDestino) throw new InvalidOperationException($"Crédito fallido: {msgDestino}");

                var nuevaTransferencia = new Transferencia
                {
                    Monto = model.Monto,
                    Descripcion = model.Descripcion,
                    Fecha = DateTime.UtcNow,

                    CarteraVirtualOrigenId = idOrigenAfectado.Tipo == "CarteraVirtual" ? idOrigenAfectado.Id : null,
                    FondoGlobalOrigenId = idOrigenAfectado.Tipo == "FondoGlobal" ? idOrigenAfectado.Id : null,
                    CuentaBancariaOrigenId = idOrigenAfectado.Tipo == "CuentaBancaria" ? idOrigenAfectado.Id : null,

                    CarteraVirtualDestinoId = idDestinoAfectado.Tipo == "CarteraVirtual" ? idDestinoAfectado.Id : null,
                    FondoGlobalDestinoId = idDestinoAfectado.Tipo == "FondoGlobal" ? idDestinoAfectado.Id : null,
                    CuentaBancariaDestinoId = idDestinoAfectado.Tipo == "CuentaBancaria" ? idDestinoAfectado.Id : null
                };
                _context.Transferencias.Add(nuevaTransferencia);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return (true, "Transferencia ejecutada exitosamente.", nuevaTransferencia);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Fallo la ejecución transaccional: {ex.Message}", null);
            }
        }

        private async Task<(bool success, string message, (int Id, string Tipo))> HandleTransactionSide(CreateTransferenciaDto model, bool isDestino)
        {
            decimal montoAplicado = isDestino ? model.Monto : -model.Monto;

            int? carteraId = isDestino ? model.CarteraVirtualDestinoId : model.CarteraVirtualOrigenId;
            int? fondoId = isDestino ? model.FondoGlobalDestinoId : model.FondoGlobalOrigenId;
            int? cuentaId = isDestino ? model.CuentaBancariaDestinoId : model.CuentaBancariaOrigenId;

            if (carteraId.HasValue)
            {
                var cartera = await _context.CarterasVirtuales.FindAsync(carteraId.Value);
                if (cartera == null)
                    return (false, "Cartera Virtual no encontrada.", (0, "CarteraVirtual"));

                if (!isDestino && cartera.Saldo + montoAplicado < 0)
                    return (false, "Saldo insuficiente en la Cartera Virtual.", (0, "CarteraVirtual"));

                cartera.Saldo += montoAplicado;
                _context.Entry(cartera).State = EntityState.Modified;

                return (true, "Cartera Virtual actualizada en memoria.", (carteraId.Value, "CarteraVirtual"));
            }
            else if (fondoId.HasValue)
            {
                var fondo = await _context.FondoGlobal.FindAsync(FONDO_GLOBAL_ID);
                if (fondo == null)
                    return (false, "Fondo Global no encontrado.", (0, "FondoGlobal"));

                if (!isDestino && fondo.SaldoActual + montoAplicado < 0)
                    return (false, "Fondo Global insuficiente.", (0, "FondoGlobal"));

                fondo.SaldoActual += montoAplicado;
                _context.Entry(fondo).State = EntityState.Modified;

                return (true, "Fondo Global actualizado.", (FONDO_GLOBAL_ID, "FondoGlobal"));
            }
            else if (cuentaId.HasValue)
            {
                var cuenta = await _context.CuentasBancarias.FindAsync(cuentaId.Value);
                if (cuenta == null)
                    return (false, "Cuenta Bancaria no encontrada.", (0, "CuentaBancaria"));

                if (!isDestino && cuenta.Saldo + montoAplicado < 0)
                    return (false, "Saldo insuficiente en la Cuenta Bancaria.", (0, "CuentaBancaria"));

                cuenta.Saldo += montoAplicado;
                _context.Entry(cuenta).State = EntityState.Modified;

                return (true, "Cuenta Bancaria actualizada.", (cuentaId.Value, "CuentaBancaria"));
            }

            return (false, "No se identificó una cuenta afectada.", (0, "N/A"));
        }

        public async Task<IEnumerable<TransferenciaDto>> GetTransferHistoryByUserIdAsync(int userId)
        {
            var cartera = await _context.CarterasVirtuales
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.UsuarioId == userId);

            if (cartera == null)
                return [];

            int carteraId = cartera.Id;

            var transferencias = await _context.Transferencias
                .AsNoTracking()
                .Where(t => t.CarteraVirtualOrigenId == carteraId || t.CarteraVirtualDestinoId == carteraId)
                .Include(t => t.CuentaOrigen)
                .Include(t => t.CuentaDestino)
                .Include(t => t.CarteraVirtualOrigen)
                .Include(t => t.CarteraVirtualDestino)
                .Include(t => t.FondoGlobalOrigen)
                .Include(t => t.FondoGlobalDestino)
                .OrderByDescending(t => t.Fecha)
                .ToListAsync();

            return transferencias.Select(t => new TransferenciaDto
            {
                Monto = t.Monto,
                Fecha = t.Fecha,
                Descripcion = t.Descripcion,
                OrigenTipo = GetEntityName(t.CuentaBancariaOrigenId, t.CarteraVirtualOrigenId, t.FondoGlobalOrigenId),
                OrigenDetalle = GetEntityDetail(t.CuentaOrigen?.NumeroCuenta, t.CarteraVirtualOrigen?.NumeroCarteraVirtual, t.FondoGlobalOrigenId),
                DestinoTipo = GetEntityName(t.CuentaBancariaDestinoId, t.CarteraVirtualDestinoId, t.FondoGlobalDestinoId),
                DestinoDetalle = GetEntityDetail(t.CuentaDestino?.NumeroCuenta, t.CarteraVirtualDestino?.NumeroCarteraVirtual, t.FondoGlobalDestinoId),
                Entrada = t.CarteraVirtualDestinoId == carteraId
            });
        }

        public async Task<FondoGlobalDto> GetFondoGlobalStatusAsync()
        {
            var fondo = await _context.FondoGlobal.FirstAsync();
            var comprometido = await _context.Prestamos
                .Where(p => p.Estado == "Aprobado")
                .SumAsync(p => p.MontoAprobado);

            return new FondoGlobalDto
            {
                Id = fondo.Id,
                SaldoActual = fondo.SaldoActual,
                FechaUltimaActualizacion = fondo.FechaUltimaActualizacion,
                MontoComprometido = comprometido
            };
        }

        public async Task<IEnumerable<TransferenciaDto>> FilterByTypeAsync(int userId, string tipoOperacion)
        {
            var cartera = await _context.CarterasVirtuales
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.UsuarioId == userId);

            if (cartera == null)
                return [];

            int carteraId = cartera.Id;
            var query = _context.Transferencias
                .AsNoTracking()
                .Where(t => t.CarteraVirtualOrigenId == carteraId || t.CarteraVirtualDestinoId == carteraId);

            tipoOperacion = tipoOperacion.ToLower();
            query = tipoOperacion switch
            {
                "deposito" => query.Where(t => t.CuentaBancariaOrigenId != null && t.CarteraVirtualDestinoId != null),
                "retiro" => query.Where(t => t.CarteraVirtualOrigenId != null && t.CuentaBancariaDestinoId != null),
                "pago" => query.Where(t => t.CarteraVirtualOrigenId != null && t.FondoGlobalDestinoId != null),
                "desembolso" => query.Where(t => t.FondoGlobalOrigenId != null && t.CarteraVirtualDestinoId != null),
                _ => query
            };

            var transferencias = await query.OrderByDescending(t => t.Fecha).ToListAsync();

            return transferencias.Select(t => new TransferenciaDto
            {
                Monto = t.Monto,
                Fecha = t.Fecha,
                Descripcion = t.Descripcion,
                OrigenTipo = GetEntityName(t.CuentaBancariaOrigenId, t.CarteraVirtualOrigenId, t.FondoGlobalOrigenId),
                OrigenDetalle = GetEntityDetail(t.CuentaOrigen?.NumeroCuenta, t.CarteraVirtualOrigen?.NumeroCarteraVirtual, t.FondoGlobalOrigenId),
                DestinoTipo = GetEntityName(t.CuentaBancariaDestinoId, t.CarteraVirtualDestinoId, t.FondoGlobalDestinoId),
                DestinoDetalle = GetEntityDetail(t.CuentaDestino?.NumeroCuenta, t.CarteraVirtualDestino?.NumeroCarteraVirtual, t.FondoGlobalDestinoId),
                Entrada = t.CarteraVirtualDestinoId == carteraId
            });
        }

        private static string GetEntityName(int? cuentaId, int? carteraId, int? fondoId)
        {
            if (cuentaId.HasValue) return "Cuenta Bancaria";
            if (carteraId.HasValue) return "Cartera Virtual";
            if (fondoId.HasValue) return "Fondo Global";
            return "N/A";
        }

        private static string GetEntityDetail(string? cuentaDetalle, string? carteraDetalle, int? fondoId)
        {
            if (cuentaDetalle != null) return cuentaDetalle;
            if (carteraDetalle != null) return carteraDetalle;
            if (fondoId.HasValue) return "Capital del Negocio";
            return "N/A";
        }
    }
}

