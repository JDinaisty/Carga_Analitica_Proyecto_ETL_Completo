using CargaAnalitica.Data.Context;
using CargaAnalitica.Data.Entities.Db;
using CargaAnalitica.Data.Interfaces.Services;
using CargaAnalitica.Models.Responses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace CargaAnalitica.Service.Services
{
    public class OltpExtractorService : IOltpExtractorService
    {
        private readonly VentasOltpDBContext _context;
        private readonly ILogger<OltpExtractorService> _logger;
        private readonly string _stagingDirectory;

        public OltpExtractorService(
            VentasOltpDBContext context,
            ILogger<OltpExtractorService> logger,
            IConfiguration config)
        {
            _context = context;
            _logger = logger;

            // Directorio donde se guardarán los archivos temporales (Staging)
            _stagingDirectory = config["ExtractionSettings:StagingDirectory"] ?? "C:\\ETL_Staging";
        }

        public async Task<EtlResponse<OltpData>> ExtraerYGuardarOltpAsync(CancellationToken ct)
        {
            try
            {
                _logger.LogInformation("Iniciando extracción de la Base de Datos OLTP...");

                // Se usa AsNoTracking para rendimiento al leer grandes volúmenes
                var data = new OltpData
                {
                    Ventas = await _context.Ventas.AsNoTracking().ToListAsync(ct),
                    VentasDetalles = await _context.VentasDetalles.AsNoTracking().ToListAsync(ct)
                };


                _logger.LogInformation("Guardando datos OLTP extraídos en archivos temporales (Staging)...");
                await GuardarEnStagingAsync("oltp_ventas.json", data.Ventas, ct);
                await GuardarEnStagingAsync("oltp_ventasdetalles.json", data.VentasDetalles, ct);

                return EtlResponse<OltpData>.Ok(data, "Extracción OLTP y guardado en Staging completado exitosamente.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al extraer datos de la BD Transaccional OLTP.");
                return EtlResponse<OltpData>.Fail("Error en extracción OLTP", ex.Message);
            }
        }

        private async Task GuardarEnStagingAsync<T>(string fileName, T data, CancellationToken ct)
        {
            if (!Directory.Exists(_stagingDirectory))
            {
                Directory.CreateDirectory(_stagingDirectory);
            }

            string filePath = Path.Combine(_stagingDirectory, fileName);
            using var fileStream = File.Create(filePath);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            await JsonSerializer.SerializeAsync(fileStream, data, options, cancellationToken: ct);
            _logger.LogInformation("Archivo staging guardado: {Path}", filePath);
        }
    }
}