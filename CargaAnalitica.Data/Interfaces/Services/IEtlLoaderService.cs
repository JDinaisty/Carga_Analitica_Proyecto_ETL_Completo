using CargaAnalitica.Models;
using CargaAnalitica.Models.Responses;

namespace CargaAnalitica.Data.Interfaces.Services
{
    public interface IEtlLoaderService
    {
        Task<EtlResponse<bool>> CargarDataWarehouseAsync(DataWarehouseModel dwModel, CancellationToken ct);
    }
}
