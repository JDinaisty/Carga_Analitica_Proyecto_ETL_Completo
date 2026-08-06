#nullable disable

namespace CargaAnalitica.Data.Entities;

public partial class VentasDetalle
{
    public int VentaId { get; set; }

    public int ProductoId { get; set; }

    public int Cantidad { get; set; }

    public decimal Subtotal { get; set; }

    public decimal? PrecioUnitario { get; set; }
}