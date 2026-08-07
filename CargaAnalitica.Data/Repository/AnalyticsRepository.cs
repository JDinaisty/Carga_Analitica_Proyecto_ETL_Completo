using CargaAnalitica.Data.ContextAnalitic;
using CargaAnalitica.Data.Entities;
using CargaAnalitica.Data.Interfaces.Repository;
using CargaAnalitica.Models.Responses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CargaAnalitica.Repositories
{
    public class AnalyticsRepository : IAnalyticsRepository
    {
        private readonly VentasOlapDBContext _context;
        private readonly ILogger<AnalyticsRepository> _logger;

        public AnalyticsRepository(VentasOlapDBContext context, ILogger<AnalyticsRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<EtlResponse<bool>> UpsertDimClientesAsync(List<DimCliente> clientes, CancellationToken ct)
        {
            try
            {
                int insertados = 0;
                var idsExistentes = await _context.DimClientes
                    .Select(c => c.IdClienteOrigen)
                    .ToListAsync(ct);

                var nuevosClientes = clientes
                    .Where(c => !idsExistentes.Contains(c.IdClienteOrigen))
                    .ToList();

                if (nuevosClientes.Any())
                {
                    await _context.DimClientes.AddRangeAsync(nuevosClientes, ct);
                    insertados = await _context.SaveChangesAsync(ct);
                }

                return EtlResponse<bool>.Ok(true, $"Se insertaron {insertados} nuevos clientes en DimCliente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al insertar en DimCliente.");
                return EtlResponse<bool>.Fail("Error de BD Analítica", ex.Message);
            }
        }

        public async Task<EtlResponse<bool>> UpsertDimProductosAsync(List<DimProducto> productos, CancellationToken ct)
        {
            try
            {
                int insertados = 0;
                var idsExistentes = await _context.DimProductos
                    .Select(p => p.IdProductoOrigen)
                    .ToListAsync(ct);

                var nuevosProductos = productos
                    .Where(p => !idsExistentes.Contains(p.IdProductoOrigen))
                    .ToList();

                if (nuevosProductos.Any())
                {
                    await _context.DimProductos.AddRangeAsync(nuevosProductos, ct);
                    insertados = await _context.SaveChangesAsync(ct);
                }

                return EtlResponse<bool>.Ok(true, $"Se insertaron {insertados} nuevos productos en DimProducto.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al insertar en DimProducto.");
                return EtlResponse<bool>.Fail("Error de BD Analítica", ex.Message);
            }
        }

        public async Task<EtlResponse<bool>> UpsertDimFuenteDatosAsync(List<DimFuenteDato> fuentes, CancellationToken ct)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(ct);
            try
            {
                int insertados = 0;
                var idsExistentes = await _context.DimFuenteDatos
                    .Select(f => f.FuenteKey)
                    .ToListAsync(ct);

                var nuevasFuentes = fuentes
                    .Where(f => !idsExistentes.Contains(f.FuenteKey))
                    .ToList();

                if (nuevasFuentes.Any())
                {
                    await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT DimFuenteDatos ON", ct);

                    await _context.DimFuenteDatos.AddRangeAsync(nuevasFuentes, ct);
                    insertados = await _context.SaveChangesAsync(ct);

                    await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT DimFuenteDatos OFF", ct);
                }

                await transaction.CommitAsync(ct);
                return EtlResponse<bool>.Ok(true, $"Se insertaron {insertados} nuevas fuentes en DimFuenteDatos.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(ct);
                _logger.LogError(ex, "Error al insertar en DimFuenteDatos. Asegúrate de tener permisos para IDENTITY_INSERT.");
                return EtlResponse<bool>.Fail("Error de BD Analítica (FuenteDatos)", ex.Message);
            }
        }
    }
}