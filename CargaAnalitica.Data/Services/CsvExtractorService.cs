using System.Globalization;
using System.Text.Json;
using CsvHelper;
using CsvHelper.Configuration;
using CargaAnalitica.Models;
using CargaAnalitica.Models.Responses;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using CargaAnalitica.Data.Interfaces.Services;

namespace CargaAnalitica.Service.Services
{
    public class CsvExtractorService : ICsvExtractorService
    {
        private readonly ILogger<CsvExtractorService> _logger;
        private readonly string _stagingDirectory;

        public CsvExtractorService(ILogger<CsvExtractorService> logger, IConfiguration config)
        {
            _logger = logger;
            _stagingDirectory = config["ExtractionSettings:StagingDirectory"] ?? "C:\\ETL_Staging";
        }

        public async Task<EtlResponse<CsvData>> ExtraerYGuardarCsvAsync(CsvPaths paths, CancellationToken ct)
        {
            try
            {
                _logger.LogInformation("Iniciando extracción de los 4 archivos CSV...");
                var data = new CsvData();
                var config = new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = true };

                data.Clientes = await LeerCsvAsync<AnalisisVentas.Data.Entities.Csv.CustomerCsv>(NormalizarRuta(paths.ClientesPath), config, ct);
                data.Productos = await LeerCsvAsync<AnalisisVentas.Data.Entities.Csv.ProductCsv>(NormalizarRuta(paths.ProductosPath), config, ct);
                data.Ventas = await LeerCsvAsync<AnalisisVentas.Data.Entities.Csv.OrderCsv>(NormalizarRuta(paths.VentasPath), config, ct);

                _logger.LogInformation("Guardando datos CSV extraídos en archivos temporales (Staging)...");
                await GuardarEnStagingAsync("csv_customers.json", data.Clientes, ct);
                await GuardarEnStagingAsync("csv_products.json", data.Productos, ct);
                await GuardarEnStagingAsync("csv_orders.json", data.Ventas, ct);

                return EtlResponse<CsvData>.Ok(data, "Extracción CSV y guardado en Staging completado exitosamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error crítico al extraer archivos CSV.");
                return EtlResponse<CsvData>.Fail("Error en extracción CSV", ex.Message);
            }
        }

        // Método auxiliar para resolver rutas de forma dinámica y absoluta
        private string NormalizarRuta(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return string.Empty;

            // Si la ruta ya es absoluta (ej: C:\Datos\archivo.csv), la deja igual.
            if (Path.IsPathRooted(path)) return path;

            // Si es relativa, busca el archivo en la carpeta donde la app corre físicamente en este instante
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
        }

        private async Task<List<T>> LeerCsvAsync<T>(string filePath, CsvConfiguration config, CancellationToken ct)
        {
            if (!File.Exists(filePath))
            {
                // Ahora el Log te imprimirá la ruta ABSOLUTA exacta que falló, permitiéndo ver de verdad dónde lo busca .NET
                _logger.LogWarning("Archivo CSV no encontrado en la ruta especificada: {Path}", filePath);
                return new List<T>();
            }

            _logger.LogInformation("Leyendo CSV desde: {Path}", filePath);

            var list = new List<T>();
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, config);

            await foreach (var record in csv.GetRecordsAsync<T>(ct).WithCancellation(ct))
            {
                list.Add(record);
            }

            return list;
        }

        private async Task GuardarEnStagingAsync<T>(string fileName, T data, CancellationToken ct)
        {
            if (!Directory.Exists(_stagingDirectory))
            {
                Directory.CreateDirectory(_stagingDirectory);
            }

            string filePath = Path.Combine(_stagingDirectory, fileName);
            using var fileStream = File.Create(filePath);

            var options = new JsonSerializerOptions { WriteIndented = true };
            await JsonSerializer.SerializeAsync(fileStream, data, options, cancellationToken: ct);
            _logger.LogInformation("Archivo staging guardado: {Path}", filePath);
        }
    }
}
