#nullable disable

namespace CargaAnalitica.Data.Entities;

public partial class DimFuenteDato
{
    public int FuenteKey { get; set; }

    public string IdFuenteOrigen { get; set; }

    public string TipoFuente { get; set; }

    public DateTime? FechaExtraccion { get; set; }

    public string EstadoCarga { get; set; }
}