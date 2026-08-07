#nullable disable

namespace CargaAnalitica.Data.Entities;

public partial class DimProducto
{
    public int ProductoKey { get; set; }

    public string IdProductoOrigen { get; set; }

    public string Nombre { get; set; }

    public string Categoria { get; set; }

    public decimal PrecioCatalogo { get; set; }

    public int FuenteKey { get; set; }
}