#nullable disable

namespace CargaAnalitica.Data.Entities;

public partial class VwRendimientoProducto
{
    public int ProductoId { get; set; }

    public string NombreProducto { get; set; }

    public string NombreCategoria { get; set; }

    public decimal PrecioBase { get; set; }

    public int StockActual { get; set; }

    public int TotalUnidadesVendidas { get; set; }

    public decimal TotalIngresosGenerados { get; set; }
}