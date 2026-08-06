#nullable disable

namespace CargaAnalitica.Data.Entities;

public partial class FactVenta
{
    public int IdFactVenta { get; set; }

    public int DateKey { get; set; }

    public int ClienteKey { get; set; }

    public int ProductoKey { get; set; }

    public int VendedorKey { get; set; }

    public int FuenteKey { get; set; }

    public string NumeroFactura { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitarioEfectivo { get; set; }

    public decimal CostoUnitarioEfectivo { get; set; }

    public decimal IngresoBruto { get; set; }

    public decimal CostoTotal { get; set; }

    public decimal MontoDescuento { get; set; }

    public decimal IngresoNeto { get; set; }

    public decimal MontoImpuesto { get; set; }

    public string MetodoPago { get; set; }
}