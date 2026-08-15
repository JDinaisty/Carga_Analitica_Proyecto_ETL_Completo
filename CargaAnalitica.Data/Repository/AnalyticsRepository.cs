using CargaAnalitica.Data.ContextAnalitic;
using CargaAnalitica.Data.Entities;
using CargaAnalitica.Data.Entities.Dwh;
using CargaAnalitica.Data.Interfaces.Repository;
using CargaAnalitica.Models.Responses;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;

namespace CargaAnalitica.Repositories
{
    public class AnalyticsRepository : IAnalyticsRepository
    {
        private readonly VentasOlapDBContext _context;
        private readonly ILogger<AnalyticsRepository> _logger;
        private readonly string _connectionString;

        public AnalyticsRepository(VentasOlapDBContext context, ILogger<AnalyticsRepository> logger)
        {
            _context = context;
            _logger = logger;
            _connectionString = _context.Database.GetDbConnection().ConnectionString;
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

        public async Task<EtlResponse<bool>> LoadFactVentasAsync(IEnumerable<FactVentaStagingDto> factVentas, CancellationToken ct)
        {
            if (factVentas == null || !factVentas.Any())
            {
                _logger.LogInformation("No hay registros de hechos para procesar.");
                return EtlResponse<bool>.Ok(true, "0 filas para procesar");
            }

            try
            {
                DataTable data = ObtenerDataTableFact(factVentas);

                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync(ct);

                    using (SqlCommand command = new SqlCommand("dbo.sp_CargarFactVentas_Incremental", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 300;

                        SqlParameter tvp = command.Parameters.AddWithValue("@DatosStaging", data);
                        tvp.SqlDbType = SqlDbType.Structured;
                        tvp.TypeName = "dbo.UDT_StagingVentas";

                        var result = await command.ExecuteScalarAsync(ct);

                        int filasInsertadas = result != null && result != DBNull.Value
                            ? Convert.ToInt32(result)
                            : 0;

                        _logger.LogInformation("Procedimiento ejecutado. Filas nuevas insertadas: {Count}", filasInsertadas);
                    }
                }

                return EtlResponse<bool>.Ok(true, "Carga de FactVentas completada exitosamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error crítico al cargar FactVentas usando el Procedure.");
                return EtlResponse<bool>.Fail("Error en Carga de Hechos", ex.Message);
            }
        }

        private DataTable ObtenerDataTableFact(IEnumerable<FactVentaStagingDto> factVentas)
        {
            DataTable table = new DataTable("UDT_StagingVentas");

            table.Columns.Add("Fecha", typeof(DateTime));
            table.Columns.Add("IdClienteOrigen", typeof(string));
            table.Columns.Add("IdProductoOrigen", typeof(string));
            table.Columns.Add("IdFuenteOrigen", typeof(string));
            table.Columns.Add("NumeroFactura", typeof(string));
            table.Columns.Add("Cantidad", typeof(int));
            table.Columns.Add("PrecioUnitarioEfectivo", typeof(decimal));
            table.Columns.Add("IngresoBruto", typeof(decimal));
            table.Columns.Add("IngresoNeto", typeof(decimal));

            foreach (var fv in factVentas)
            {
                table.Rows.Add(
                    fv.Fecha,
                    fv.IdClienteOrigen,
                    fv.IdProductoOrigen,
                    fv.IdFuenteOrigen,
                    fv.NumeroFactura,
                    fv.Cantidad,
                    fv.PrecioUnitarioEfectivo,
                    fv.IngresoBruto,
                    fv.IngresoNeto
                );
            }

            return table;
        }
    }
}