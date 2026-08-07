#nullable disable

namespace CargaAnalitica.Data.Entities;

public partial class AnalyticsVentasGlobale
{
    public int Año { get; set; }

    public string Mes { get; set; }

    public int Trimestre { get; set; }

    public string NombreCliente { get; set; }

    public string PaísCliente { get; set; }

    public string CiudadCliente { get; set; }

    public string SegmentoCliente { get; set; }

    public string NombreProducto { get; set; }

    public string CategoríaProducto { get; set; }

    public string NúmeroDeFactura { get; set; }

    public string MétodoDePago { get; set; }

    public int UnidadesVendidas { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal IngresoBruto { get; set; }

    public decimal DescuentoAplicado { get; set; }

    public decimal IngresoNeto { get; set; }

    public decimal CostoTotal { get; set; }

    public decimal? UtilidadNeta { get; set; }

    public string FuenteDeDatosOrigen { get; set; }
}