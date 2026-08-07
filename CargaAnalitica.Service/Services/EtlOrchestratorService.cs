using CargaAnalitica.Data.Interfaces.Services;
using CargaAnalitica.Models;

namespace CargaAnalitica.Service.Services
{
    public class EtlOrchestratorService : IEtlOrchestratorService
    {
        private readonly IOltpExtractorService _oltpExtractor;
        private readonly ICsvExtractorService _csvExtractor;
        private readonly IApiExtractorService _apiExtractor;
        private readonly IEtlTransformerService _transformer;
        private readonly IEtlLoaderService _loader;
        private readonly IConfiguration _config;
        private readonly ILogger<EtlOrchestratorService> _logger;

        public EtlOrchestratorService(
            IOltpExtractorService oltpExtractor,
            ICsvExtractorService csvExtractor,
            IApiExtractorService apiExtractor,
            IEtlTransformerService transformer,
            IEtlLoaderService loader,
            IConfiguration config,
            ILogger<EtlOrchestratorService> logger)
        {
            _oltpExtractor = oltpExtractor;
            _csvExtractor = csvExtractor;
            _apiExtractor = apiExtractor;
            _transformer = transformer;
            _loader = loader;
            _config = config;
            _logger = logger;
        }

        public async Task EjecutarProcesoEtlAsync(CancellationToken ct)
        {
            _logger.LogInformation("==================================================");
            _logger.LogInformation("      INICIANDO PROCESO ETL COMPLETO (E-T-L)      ");
            _logger.LogInformation("==================================================");

            // 1. OBTENER RUTA DEL STAGING DIRECTORY
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string configuredStaging = _config["ExtractionSettings:StagingDirectory"] ?? "Staging";
            string stagingDirectory = Path.IsPathRooted(configuredStaging)
                ? configuredStaging
                : Path.Combine(basePath, configuredStaging);

            var csvPaths = new CsvPaths
            {
                ClientesPath = _config["ExtractionSettings:CustomersCsvPath"] ?? "customers.csv",
                ProductosPath = _config["ExtractionSettings:ProductsCsvPath"] ?? "products.csv",
                VentasPath = _config["ExtractionSettings:OrdersCsvPath"] ?? "orders.csv",
            };

            // --- FASE 1: EXTRACCIÓN (E) ---
            _logger.LogInformation("--- Iniciando Fase de Extracción ---");
            var taskOltp = _oltpExtractor.ExtraerYGuardarOltpAsync(ct);
            var taskCsv = _csvExtractor.ExtraerYGuardarCsvAsync(csvPaths, ct);
            var taskApi = _apiExtractor.ExtraerYGuardarApiAsync(ct);

            // Esperar que todas las extracciones escriban sus archivos JSON
            await Task.WhenAll(taskOltp, taskCsv, taskApi);
            _logger.LogInformation("--- Fase de Extracción finalizada. Datos guardados en Staging. ---");

            // --- FASE 2: TRANSFORMACIÓN (T) ---
            // Le pasamos la ruta del Staging para que lea los archivos generados en la fase 1
            _logger.LogInformation("--- Iniciando Fase de Carga ---");

            var resultadoTransformacion = await _transformer.TransformarDesdeStagingAsync(stagingDirectory, ct);

            if (!resultadoTransformacion.Success || resultadoTransformacion.Data == null)
            {
                _logger.LogError("La transformación falló. Abortando carga. Motivo: {Error}", resultadoTransformacion.ErrorDetails);
                return;
            }

            // --- FASE 3: CARGA (L) ---
            var resultadoCarga = await _loader.CargarDataWarehouseAsync(resultadoTransformacion.Data, ct);

            if (resultadoCarga.Success)
            {
                _logger.LogInformation("PROCESO ETL FINALIZADO CON ÉXITO.");
            }
            else
            {
                _logger.LogError("EL PROCESO ETL FINALIZÓ CON ERRORES DURANTE LA CARGA.");
            }
        }
    }
}