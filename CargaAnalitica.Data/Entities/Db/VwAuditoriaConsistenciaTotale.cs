#nullable disable

namespace CargaAnalitica.Data.Entities;

public partial class VwAuditoriaConsistenciaTotale
{
    public int VentaId { get; set; }

    public decimal TotalRegistradoEnVenta { get; set; }

    public decimal TotalRealEnDetalles { get; set; }

    public decimal? DiferenciaCalculada { get; set; }

    public string EstadoValidacion { get; set; }
}