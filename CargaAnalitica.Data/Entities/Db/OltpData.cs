namespace CargaAnalitica.Data.Entities.Db
{
    /// <summary>
    /// Contenedor en memoria para la extracción masiva de la DB Transaccional.
    /// </summary>
    public class OltpData
    {
        public List<Venta> Ventas { get; set; } = new();
        public List<VentasDetalle> VentasDetalles { get; set; } = new();
    }
}