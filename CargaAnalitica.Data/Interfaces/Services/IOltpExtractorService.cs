using CargaAnalitica.Data.Entities.Db;
using CargaAnalitica.Models.Responses;

namespace CargaAnalitica.Data.Interfaces.Services
{
    public interface IOltpExtractorService
    {
        Task<EtlResponse<OltpData>> ExtraerYGuardarOltpAsync(CancellationToken ct);
    }
}