using CargaAnalitica.Models;
using CargaAnalitica.Models.Responses;

namespace CargaAnalitica.Data.Interfaces.Services
{
    public interface IEtlTransformerService
    {
        // El transformador ahora lee físicamente desde la carpeta de staging
        Task<EtlResponse<DataWarehouseModel>> TransformarDesdeStagingAsync(string stagingDirectory, CancellationToken ct);
    }
}