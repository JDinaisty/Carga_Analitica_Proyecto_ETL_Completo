using CargaAnalitica.Data.Interfaces.Repository;
using CargaAnalitica.Data.Interfaces.Services;
using CargaAnalitica.Models;
using CargaAnalitica.Models.Responses;

namespace CargaAnalitica.Service.Services
{
    public class EtlLoaderService : IEtlLoaderService
    {
        private readonly IAnalyticsRepository _repository;
        private readonly ILogger<EtlLoaderService> _logger;

        public EtlLoaderService(IAnalyticsRepository repository, ILogger<EtlLoaderService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<EtlResponse<bool>> CargarDataWarehouseAsync(DataWarehouseModel dwModel, CancellationToken ct)
        {
            _logger.LogInformation("Iniciando fase de CARGA (Load) hacia la Base de Datos Analítica...");

            try
            {
                // 1. CARGAR PRIMERO LAS FUENTES DE DATOS (Tabla Padre)
                if (dwModel.Fuentes.Any())
                {
                    _logger.LogInformation("Cargando DimFuenteDatos...");
                    var resFuentes = await _repository.UpsertDimFuenteDatosAsync(dwModel.Fuentes, ct);
                    if (!resFuentes.Success)
                    {
                        _logger.LogError("Fallo al cargar Fuentes: {Error}. Abortando carga de dimensiones dependientes.", resFuentes.ErrorDetails);
                        return EtlResponse<bool>.Fail("Error en Carga de Fuentes", resFuentes.ErrorDetails);
                    }
                }

                // 2. CARGAR DIMENSIONES DEPENDIENTES (Tablas Hijas)
                if (dwModel.Clientes.Any())
                {
                    _logger.LogInformation("Cargando DimCliente...");
                    var resClientes = await _repository.UpsertDimClientesAsync(dwModel.Clientes, ct);
                    if (!resClientes.Success) _logger.LogWarning(resClientes.ErrorDetails);
                }

                if (dwModel.Productos.Any())
                {
                    _logger.LogInformation("Cargando DimProducto...");
                    var resProductos = await _repository.UpsertDimProductosAsync(dwModel.Productos, ct);
                    if (!resProductos.Success) _logger.LogWarning(resProductos.ErrorDetails);
                }

                _logger.LogInformation("Fase de CARGA de Dimensiones finalizada exitosamente.");

                // 3. CARGAR TABLA DE HECHOS (Al final, cuando las llaves están listas)
                if (dwModel.HechosVentasStaging.Any())
                {
                    _logger.LogInformation("Cargando FactVentas mediante Stored Procedure...");
                    var resFact = await _repository.LoadFactVentasAsync(dwModel.HechosVentasStaging, ct);
                    if (!resFact.Success)
                    {
                        _logger.LogError("Error al cargar la tabla de hechos: {Error}", resFact.ErrorDetails);
                        return EtlResponse<bool>.Fail("Error en Carga de Hechos", resFact.ErrorDetails);
                    }
                }

                return EtlResponse<bool>.Ok(true, "Carga del DW exitosa.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error crítico durante la fase de Carga (Load).");
                return EtlResponse<bool>.Fail("Error en Carga", ex.Message);
            }
        }
    }
}