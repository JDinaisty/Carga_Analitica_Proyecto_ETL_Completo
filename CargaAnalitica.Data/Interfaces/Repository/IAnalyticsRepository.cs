using CargaAnalitica.Data.Entities;
using CargaAnalitica.Data.Entities.Dwh;
using CargaAnalitica.Models.Responses;

namespace CargaAnalitica.Data.Interfaces.Repository
{
    public interface IAnalyticsRepository
    {
        Task<EtlResponse<bool>> UpsertDimClientesAsync(List<DimCliente> clientes, CancellationToken ct);
        Task<EtlResponse<bool>> UpsertDimProductosAsync(List<DimProducto> productos, CancellationToken ct);
        Task<EtlResponse<bool>> UpsertDimFuenteDatosAsync(List<DimFuenteDato> fuentes, CancellationToken ct);
        Task<EtlResponse<bool>> LoadFactVentasAsync(IEnumerable<FactVentaStagingDto> factVentas, CancellationToken ct);
    }
}
