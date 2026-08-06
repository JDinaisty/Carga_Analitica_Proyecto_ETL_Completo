using CargaAnalitica.Data.Entities.Api;
using CargaAnalitica.Models.Responses;

namespace CargaAnalitica.Data.Interfaces.Services
{
    public interface IApiExtractorService
    {
        Task<EtlResponse<ApiData>> ExtraerYGuardarApiAsync(CancellationToken ct);
    }
}
