using CargaAnalitica.Models;
using CargaAnalitica.Models.Responses;

namespace CargaAnalitica.Data.Interfaces.Services
{
    public interface ICsvExtractorService
    {
        Task<EtlResponse<CsvData>> ExtraerYGuardarCsvAsync(CsvPaths paths, CancellationToken ct);
    }
}