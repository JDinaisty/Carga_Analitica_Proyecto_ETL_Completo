using CargaAnalitica.Data.Entities.Api;
using CargaAnalitica.Data.Interfaces.Services;
using CargaAnalitica.Models.Responses;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text.Json;

namespace CargaAnalitica.Service.Services
{
    public class ApiExtractorService : IApiExtractorService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiExtractorService> _logger;
        private readonly string _stagingDirectoryBin;
        private readonly string _stagingDirectoryRoot;
        private readonly string _apiBaseUrl;

        public ApiExtractorService(
            HttpClient httpClient,
            ILogger<ApiExtractorService> logger,
            IConfiguration config)
        {
            _httpClient = httpClient;
            _logger = logger;

            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string configuredStaging = config["ExtractionSettings:StagingDirectory"] ?? "Staging";

            _stagingDirectoryBin = Path.IsPathRooted(configuredStaging)
                ? configuredStaging
                : Path.Combine(basePath, configuredStaging);

            var projectRoot = Directory.GetParent(basePath)?.Parent?.Parent?.Parent?.FullName;

            _stagingDirectoryRoot = projectRoot != null
                ? Path.Combine(projectRoot, configuredStaging)
                : _stagingDirectoryBin;

            _apiBaseUrl = config["ExtractionSettings:ApiBaseUrl"] ?? "https://localhost:7284/";
            _httpClient.BaseAddress = new Uri(_apiBaseUrl);
        }

        public async Task<EtlResponse<ApiData>> ExtraerYGuardarApiAsync(CancellationToken ct)
        {
            try
            {
                _logger.LogInformation("Iniciando extracción REAL desde la API REST en {Url}...", _apiBaseUrl);
                var data = new ApiData();

                // EXTRAER CLIENTES
                _logger.LogInformation("Consultando endpoint /api/v1/DataExtractor/clientes...");
                var responseClientes = await _httpClient.GetAsync("api/v1/DataExtractor/clientes", ct);
                responseClientes.EnsureSuccessStatusCode();
                data.Clientes = await responseClientes.Content.ReadFromJsonAsync<List<ClienteApiDto>>(cancellationToken: ct)
                                ?? new List<ClienteApiDto>();

                // EXTRAER PRODUCTOS
                _logger.LogInformation("Consultando endpoint /api/v1/DataExtractor/productos...");
                var responseProductos = await _httpClient.GetAsync("api/v1/DataExtractor/productos", ct);
                responseProductos.EnsureSuccessStatusCode();
                data.Productos = await responseProductos.Content.ReadFromJsonAsync<List<ProductoApiDto>>(cancellationToken: ct)
                                 ?? new List<ProductoApiDto>();

                _logger.LogInformation("Se extrajeron {CantClientes} clientes y {CantProductos} productos desde la API.",
                    data.Clientes.Count, data.Productos.Count);

                // GUARDAR EN STAGING
                _logger.LogInformation("Guardando datos API extraídos en archivos temporales (Staging)...");

                // Guardar en la carpeta de ejecución (bin)
                await GuardarEnStagingAsync(_stagingDirectoryBin, "api_clientes.json", data.Clientes, ct);
                await GuardarEnStagingAsync(_stagingDirectoryBin, "api_productos.json", data.Productos, ct);

                // Guardar en la raíz del proyecto
                if (_stagingDirectoryBin != _stagingDirectoryRoot)
                {
                    await GuardarEnStagingAsync(_stagingDirectoryRoot, "api_clientes.json", data.Clientes, ct);
                    await GuardarEnStagingAsync(_stagingDirectoryRoot, "api_productos.json", data.Productos, ct);
                }

                return EtlResponse<ApiData>.Ok(data, "Extracción API y guardado en Staging completado exitosamente.");
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Error de red o HTTP al comunicarse con la API. Asegúrese de que la API esté corriendo.");
                return EtlResponse<ApiData>.Fail("Error de conexión API", httpEx.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al extraer datos de la API.");
                return EtlResponse<ApiData>.Fail("Error en extracción API", ex.Message);
            }
        }

        private async Task GuardarEnStagingAsync<T>(string directory, string fileName, T data, CancellationToken ct)
        {
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string filePath = Path.Combine(directory, fileName);
            using var fileStream = File.Create(filePath);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true // Formato Pretty-print
            };

            await JsonSerializer.SerializeAsync(fileStream, data, options, cancellationToken: ct);
            _logger.LogInformation("Archivo staging guardado: {Path}", filePath);
        }
    }
}