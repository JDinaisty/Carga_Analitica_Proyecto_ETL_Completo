using AnalisisVentas.Data.Entities.Csv;
using CargaAnalitica.Data.Entities;
using CargaAnalitica.Data.Entities.Api;
using CargaAnalitica.Data.Entities.Dwh;
using CargaAnalitica.Data.Interfaces.Services;
using CargaAnalitica.Models;
using CargaAnalitica.Models.Responses;
using System.Text.Json;

namespace CargaAnalitica.Service.Services
{
    public class EtlTransformerService : IEtlTransformerService
    {
        private readonly ILogger<EtlTransformerService> _logger;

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

                // 1. GENERAR FUENTES DE DATOS
                dwModel.Fuentes = new List<DimFuenteDato>
                {
                    new DimFuenteDato { FuenteKey = SRC_API_KEY, IdFuenteOrigen = "SRC-API", TipoFuente = "Servicio REST", EstadoCarga = "PROCESADO", FechaExtraccion = DateTime.Now },
                    new DimFuenteDato { FuenteKey = SRC_CSV_KEY, IdFuenteOrigen = "SRC-CSV", TipoFuente = "Archivos Planos", EstadoCarga = "PROCESADO", FechaExtraccion = DateTime.Now },
                    new DimFuenteDato { FuenteKey = SRC_OLTP_KEY, IdFuenteOrigen = "SRC-OLTP", TipoFuente = "SQL Server Transaccional", EstadoCarga = "PROCESADO", FechaExtraccion = DateTime.Now }
                };

                // 2. LEER ARCHIVOS JSON DESDE STAGING
                var apiClientes = await LeerJsonAsync<List<ClienteApiDto>>(stagingDirectory, "api_clientes.json", ct) ?? new();
                var apiProductos = await LeerJsonAsync<List<ProductoApiDto>>(stagingDirectory, "api_productos.json", ct) ?? new();

                var csvClientes = await LeerJsonAsync<List<CustomerCsv>>(stagingDirectory, "csv_customers.json", ct) ?? new();
                var csvProductos = await LeerJsonAsync<List<ProductCsv>>(stagingDirectory, "csv_products.json", ct) ?? new();
                var csvVentas = await LeerJsonAsync<List<OrderCsv>>(stagingDirectory, "csv_orders.json", ct) ?? new();
                var csvDetalles = await LeerJsonAsync<List<OrderDetailCsv>>(stagingDirectory, "csv_orderdetails.json", ct) ?? new();

                var oltpVentas = await LeerJsonAsync<List<Venta>>(stagingDirectory, "oltp_ventas.json", ct) ?? new();
                var oltpDetalles = await LeerJsonAsync<List<VentasDetalle>>(stagingDirectory, "oltp_ventasdetalles.json", ct) ?? new();

                // 3. TRANSFORMAR CLIENTES (Jerarquía: API -> CSV)
                _logger.LogInformation("Transformando Clientes...");

                // Prioridad 1: API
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

                // Prioridad 2: CSV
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

                // 4. TRANSFORMAR PRODUCTOS (Jerarquía: API -> CSV)
                _logger.LogInformation("Transformando Productos...");

                // Prioridad 1: API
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

                // Prioridad 2: CSV
                foreach (var p in csvProductos)
                {
                    if (!dwModel.Productos.Any(existente => existente.Nombre.Equals(p.ProductName, StringComparison.OrdinalIgnoreCase)))
                    {
                        dwModel.Productos.Add(new DimProducto
                        {
                            IdProductoOrigen = $"CSV-{p.ProductID}",
                            Nombre = p.ProductName,
                            Categoria = string.IsNullOrWhiteSpace(p.Category) ? "Sin Categoría" : p.Category,
                            PrecioCatalogo = ParseDecimal(p.Price),
                            FuenteKey = SRC_CSV_KEY
                        });
                    }
                }

                // 5. TRANSFORMAR HECHOS DE VENTAS
                _logger.LogInformation("Transformando Hechos de Ventas...");

                var idsClientesExistentes = dwModel.Clientes.Select(c => c.IdClienteOrigen).ToHashSet();
                var idsProductosExistentes = dwModel.Productos.Select(p => p.IdProductoOrigen).ToHashSet();

                // 5.1 Procesar Ventas de CSV
                var hechosCsv = from det in csvDetalles
                                join cab in csvVentas on det.OrderID equals cab.OrderID
                                select new FactVentaStagingDto
                                {
                                    Fecha = ParseDate(cab.OrderDate),
                                    IdClienteOrigen = ResolverIdGenerico(idsClientesExistentes, cab.CustomerID.ToString()),
                                    IdProductoOrigen = ResolverIdGenerico(idsProductosExistentes, det.ProductID.ToString()),
                                    IdFuenteOrigen = "SRC-CSV",
                                    NumeroFactura = $"CSV-INV-{cab.OrderID}",
                                    Cantidad = ParseInt(det.Quantity),
                                    PrecioUnitarioEfectivo = det.Quantity > 0 ? (det.TotalPrice / det.Quantity) : 0m,
                                    IngresoBruto = det.TotalPrice,
                                    IngresoNeto = det.TotalPrice
                                };

                dwModel.HechosVentasStaging.AddRange(hechosCsv);

                // 5.2 Procesar Ventas de OLTP
                var hechosOltp = from det in oltpDetalles
                                 join cab in oltpVentas on det.VentaId equals cab.VentaId
                                 select new FactVentaStagingDto
                                 {
                                     Fecha = cab.FechaVenta,
                                     IdClienteOrigen = ResolverIdGenerico(idsClientesExistentes, cab.ClienteId.ToString()),
                                     IdProductoOrigen = ResolverIdGenerico(idsProductosExistentes, det.ProductoId.ToString()),
                                     IdFuenteOrigen = "SRC-OLTP",
                                     NumeroFactura = $"INV-{cab.VentaId}",
                                     Cantidad = det.Cantidad,
                                     PrecioUnitarioEfectivo = det.PrecioUnitario.GetValueOrDefault(),
                                     IngresoBruto = det.Cantidad * det.PrecioUnitario.GetValueOrDefault(),
                                     IngresoNeto = det.Cantidad * det.PrecioUnitario.GetValueOrDefault()
                                 };

                dwModel.HechosVentasStaging.AddRange(hechosOltp);

                _logger.LogInformation("Transformación completada: {CantClientes} clientes, {CantProductos} productos, {CantFuentes} fuentes, {CantHechos} hechos listos.",
                    dwModel.Clientes.Count, dwModel.Productos.Count, dwModel.Fuentes.Count, dwModel.HechosVentasStaging.Count);

                return EtlResponse<DataWarehouseModel>.Ok(dwModel, "Transformación completada con éxito.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error crítico durante la transformación de datos desde Staging.");
                return EtlResponse<DataWarehouseModel>.Fail("Error en Transformación", ex.Message);
            }
        }

        private async Task<T?> LeerJsonAsync<T>(string directory, string fileName, CancellationToken ct)
        {
            string filePath = Path.Combine(directory, fileName);
            if (!File.Exists(filePath))
            {
                _logger.LogWarning("El archivo staging {File} no existe. Se omite de la lectura.", fileName);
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

        private string ResolverIdGenerico(HashSet<string> idsExistentesDimension, string? rawId)
        {
            if (string.IsNullOrWhiteSpace(rawId)) return "UNKNOWN";

            string apiId = $"API-{rawId}";
            if (idsExistentesDimension.Contains(apiId)) return apiId;

            string csvId = $"CSV-{rawId}";
            if (idsExistentesDimension.Contains(csvId)) return csvId;

            return "UNKNOWN";
        }

        private DateTime ParseDate(object? value)
        {
            if (value is DateTime dt) return dt;
            if (value is string str && DateTime.TryParse(str, out var parsedDt)) return parsedDt;
            return DateTime.UtcNow;
        }

        private decimal ParseDecimal(object? value)
        {
            if (value == null) return 0m;
            if (value is decimal d) return d;
            if (value is double dbl) return (decimal)dbl;
            if (value is int i) return (decimal)i;
            if (value is float f) return (decimal)f;
            if (value is string str && decimal.TryParse(str, out var parsedD)) return parsedD;
            return 0m;
        }

        private int ParseInt(object? value)
        {
            if (value == null) return 0;
            if (value is int i) return i;
            if (value is double dbl) return (int)dbl;
            if (value is decimal d) return (int)d;
            if (value is string str && int.TryParse(str, out var parsedI)) return parsedI;
            return 0;
        }
    }
}