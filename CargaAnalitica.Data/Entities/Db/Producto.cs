#nullable disable

namespace CargaAnalitica.Data.Entities;

public partial class Producto
{
    public int ProductoId { get; set; }

    public int CategoriaId { get; set; }

    public string Nombre { get; set; }

    public decimal PrecioBase { get; set; }

    public int StockActual { get; set; }
}