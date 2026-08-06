using CargaAnalitica.Data.Interfaces.Services;
using CargaAnalitica.Models;

namespace CargaAnalitica.Service.Services
{
    public class EtlOrchestratorService : IEtlOrchestratorService
    {
        private readonly IOltpExtractorService _oltpExtractor;
        private readonly ICsvExtractorService _csvExtractor;
        private readonly IConfiguration _config;
        private readonly ILogger<EtlOrchestratorService> _logger;
        private readonly IApiExtractorService _apiExtractor;

        public EtlOrchestratorService(
            IOltpExtractorService oltpExtractor,
            ICsvExtractorService csvExtractor,
            IConfiguration config,
            ILogger<EtlOrchestratorService> logger,
            IApiExtractorService apiExtractor)
        {
            _oltpExtractor = oltpExtractor;
            _csvExtractor = csvExtractor;
            _config = config;
            _logger = logger;
            _apiExtractor = apiExtractor;
        }

        public async Task EjecutarProcesoEtlAsync(CancellationToken ct)
        {
            _logger.LogInformation("--- INICIANDO PROCESO ETL COMPLETO ---");

            // CONFIGURACIÓN DE RUTAS CSV
            var csvPaths = new CsvPaths
            {
                ClientesPath = _config["ExtractionSettings:CustomersCsvPath"] ?? "customers.csv",
                ProductosPath = _config["ExtractionSettings:ProductsCsvPath"] ?? "products.csv",
                VentasPath = _config["ExtractionSettings:OrdersCsvPath"] ?? "orders.csv",
            };

            // EXTRACCIÓN (En paralelo para máximo rendimiento)
            var taskOltp = _oltpExtractor.ExtraerYGuardarOltpAsync(ct);
            var taskCsv = _csvExtractor.ExtraerYGuardarCsvAsync(csvPaths, ct);
            var taskApi = _apiExtractor.ExtraerYGuardarApiAsync(ct);

            await Task.WhenAll(taskOltp, taskCsv, taskApi);

            var resultadoOltp = await taskOltp;
            var resultadoCsv = await taskCsv;
            var resultadoApi = await taskApi;



            _logger.LogInformation("--- PROCESO ETL FINALIZADO ---");
        }
    }
}
