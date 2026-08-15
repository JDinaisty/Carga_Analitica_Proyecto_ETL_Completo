namespace CargaAnalitica.Data.Entities.Dwh
{
    /// <summary>
    /// DTO que mapea exactamente con el User-Defined Table Type (UDT_StagingVentas) en SQL Server
    /// </summary>
    public class FactVentaStagingDto
    {
        public DateTime Fecha { get; set; }
        public string IdClienteOrigen { get; set; } = string.Empty;
        public string IdProductoOrigen { get; set; } = string.Empty;
        public string IdFuenteOrigen { get; set; } = string.Empty;
        public string NumeroFactura { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitarioEfectivo { get; set; }
        public decimal IngresoBruto { get; set; }
        public decimal IngresoNeto { get; set; }
    }
}
