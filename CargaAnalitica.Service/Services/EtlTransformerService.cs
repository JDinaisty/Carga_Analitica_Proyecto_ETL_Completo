using CargaAnalitica.Data.Entities;
using CargaAnalitica.Data.Entities.Api;
using AnalisisVentas.Data.Entities.Csv;
using CargaAnalitica.Data.Interfaces.Services;
using CargaAnalitica.Models;
using CargaAnalitica.Models.Responses;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace CargaAnalitica.Service.Services
{
    public class EtlTransformerService : IEtlTransformerService
    {
        private readonly ILogger<EtlTransformerService> _logger;

        // Definición explícita y predecible de las llaves foráneas para DimFuenteDatos
        private const int SRC_API_KEY = 1;
        private const int SRC_CSV_KEY = 2;
        private const int SRC_OLTP_KEY = 3;

        public EtlTransformerService(ILogger<EtlTransformerService> logger)
        {
            _logger = logger;
        }

        public async Task<EtlResponse<DataWarehouseModel>> TransformarDesdeStagingAsync(string stagingDirectory, CancellationToken ct)
        {
            try
            {
                _logger.LogInformation("Iniciando fase de TRANSFORMACIÓN leyendo desde Staging ({Dir})...", stagingDirectory);
                var dwModel = new DataWarehouseModel();

                // GENERAR FUENTES DE DATOS (Con IDs explícitos)
                dwModel.Fuentes = new List<DimFuenteDato>
                {
                    new DimFuenteDato { FuenteKey = SRC_API_KEY, IdFuenteOrigen = "SRC-API", TipoFuente = "Servicio REST", EstadoCarga = "PROCESADO", FechaExtraccion = DateTime.Now },
                    new DimFuenteDato { FuenteKey = SRC_CSV_KEY, IdFuenteOrigen = "SRC-CSV", TipoFuente = "Archivos Planos", EstadoCarga = "PROCESADO", FechaExtraccion = DateTime.Now },
                    new DimFuenteDato { FuenteKey = SRC_OLTP_KEY, IdFuenteOrigen = "SRC-OLTP", TipoFuente = "SQL Server Transaccional", EstadoCarga = "PROCESADO", FechaExtraccion = DateTime.Now }
                };

                // LEER ARCHIVOS JSON DESDE STAGING
                var apiClientes = await LeerJsonAsync<List<ClienteApiDto>>(stagingDirectory, "api_clientes.json", ct) ?? new();
                var apiProductos = await LeerJsonAsync<List<ProductoApiDto>>(stagingDirectory, "api_productos.json", ct) ?? new();

                var csvClientes = await LeerJsonAsync<List<CustomerCsv>>(stagingDirectory, "csv_customers.json", ct) ?? new();
                var csvProductos = await LeerJsonAsync<List<ProductCsv>>(stagingDirectory, "csv_products.json", ct) ?? new();

                // TRANSFORMAR CLIENTES (Jerarquía: API -> CSV)
                _logger.LogInformation("Transformando Clientes...");

                // Prioridad 1: API -> FuenteKey = 1
                foreach (var c in apiClientes)
                {
                    dwModel.Clientes.Add(new DimCliente
                    {
                        IdClienteOrigen = $"API-{c.Id}",
                        Nombre = c.NombreCompleto,
                        Email = string.IsNullOrWhiteSpace(c.Email) ? "Sin Correo" : c.Email,
                        Pais = string.IsNullOrWhiteSpace(c.Pais) ? "Desconocido" : c.Pais,
                        Ciudad = string.IsNullOrWhiteSpace(c.Ciudad) ? "Desconocida" : c.Ciudad,
                        TipoCliente = "API_Import",
                        FuenteKey = SRC_API_KEY
                    });
                }

                // Prioridad 2: CSV -> FuenteKey = 2 (Ignorar si el Email ya vino por API)
                foreach (var c in csvClientes)
                {
                    if (!dwModel.Clientes.Any(existente => existente.Email.Equals(c.Email, StringComparison.OrdinalIgnoreCase)))
                    {
                        dwModel.Clientes.Add(new DimCliente
                        {
                            IdClienteOrigen = $"CSV-{c.CustomerID}",
                            Nombre = $"{c.FirstName} {c.LastName}".Trim(),
                            Email = string.IsNullOrWhiteSpace(c.Email) ? "Sin Correo" : c.Email,
                            Pais = string.IsNullOrWhiteSpace(c.Country) ? "Desconocido" : c.Country,
                            Ciudad = string.IsNullOrWhiteSpace(c.City) ? "Desconocida" : c.City,
                            TipoCliente = "CSV_Import",
                            FuenteKey = SRC_CSV_KEY
                        });
                    }
                }

                // TRANSFORMAR PRODUCTOS (Jerarquía: API -> CSV)
                _logger.LogInformation("Transformando Productos...");

                // Prioridad 1: API -> FuenteKey = 1
                foreach (var p in apiProductos)
                {
                    dwModel.Productos.Add(new DimProducto
                    {
                        IdProductoOrigen = $"API-{p.Id}",
                        Nombre = p.Nombre,
                        Categoria = string.IsNullOrWhiteSpace(p.Categoria) ? "Sin Categoría" : p.Categoria,
                        PrecioCatalogo = p.PrecioActual,
                        FuenteKey = SRC_API_KEY
                    });
                }

                // Prioridad 2: CSV -> FuenteKey = 2
                foreach (var p in csvProductos)
                {
                    if (!dwModel.Productos.Any(existente => existente.Nombre.Equals(p.ProductName, StringComparison.OrdinalIgnoreCase)))
                    {
                        dwModel.Productos.Add(new DimProducto
                        {
                            IdProductoOrigen = $"CSV-{p.ProductID}",
                            Nombre = p.ProductName,
                            Categoria = string.IsNullOrWhiteSpace(p.Category) ? "Sin Categoría" : p.Category,
                            PrecioCatalogo = p.Price,
                            FuenteKey = SRC_CSV_KEY
                        });
                    }
                }

                _logger.LogInformation("Transformación completada: {CantClientes} clientes, {CantProductos} productos, {CantFuentes} fuentes listos.",
                    dwModel.Clientes.Count, dwModel.Productos.Count, dwModel.Fuentes.Count);

                return EtlResponse<DataWarehouseModel>.Ok(dwModel, "Transformación basada en Staging completada con éxito.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error crítico durante la transformación de datos desde Staging.");
                return EtlResponse<DataWarehouseModel>.Fail("Error en Transformación (Lectura Staging)", ex.Message);
            }
        }

        private async Task<T?> LeerJsonAsync<T>(string directory, string fileName, CancellationToken ct)
        {
            string filePath = Path.Combine(directory, fileName);
            if (!File.Exists(filePath))
            {
                _logger.LogWarning("El archivo staging {File} no existe.", fileName);
                return default;
            }

            try
            {
                using var stream = File.OpenRead(filePath);
                return await JsonSerializer.DeserializeAsync<T>(stream, cancellationToken: ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al leer o deserializar el archivo staging: {File}", fileName);
                return default;
            }
        }
    }
}