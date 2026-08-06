#nullable disable

namespace CargaAnalitica.Data.Entities;

public partial class DimVendedor
{
    public int VendedorKey { get; set; }

    public string IdVendedorOrigen { get; set; }

    public string Nombre { get; set; }

    public string CanalVenta { get; set; }
}