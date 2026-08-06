namespace CargaAnalitica.Data.Interfaces.Services
{
    public interface IEtlOrchestratorService
    {
        Task EjecutarProcesoEtlAsync(CancellationToken ct);
    }
}
