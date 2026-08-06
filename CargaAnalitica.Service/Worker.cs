using CargaAnalitica.Data.Interfaces.Services;

namespace VentasETL
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IServiceProvider _serviceProvider;

        public Worker(ILogger<Worker> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Worker ETL ejecutándose a las: {time}", DateTimeOffset.Now);

                using (var scope = _serviceProvider.CreateScope())
                {
                    var orchestrator = scope.ServiceProvider.GetRequiredService<IEtlOrchestratorService>();
                    await orchestrator.EjecutarProcesoEtlAsync(stoppingToken);
                }

                // Esperar 24 horasmpara la próxima ejecución (No vi un tiempo establecido y me parece buena opcion)
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
        }
    }
}