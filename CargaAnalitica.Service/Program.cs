using CargaAnalitica.Data.Context;
using CargaAnalitica.Data.Interfaces.Services;
using CargaAnalitica.Service.Services;
using Microsoft.EntityFrameworkCore;
using VentasETL;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        builder.Services.AddDbContext<VentasOltpDBContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("OltpDB")));

        // Servicios de Extracción base
        builder.Services.AddScoped<IOltpExtractorService, OltpExtractorService>();
        builder.Services.AddScoped<ICsvExtractorService, CsvExtractorService>();
        builder.Services.AddHttpClient<IApiExtractorService, ApiExtractorService>();

        // Orquestador ETL
        builder.Services.AddScoped<IEtlOrchestratorService, EtlOrchestratorService>();

        // Worker Service
        builder.Services.AddHostedService<Worker>();

        var host = builder.Build();
        host.Run();
    }
}