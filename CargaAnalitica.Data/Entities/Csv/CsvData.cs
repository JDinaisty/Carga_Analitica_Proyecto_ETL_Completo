using AnalisisVentas.Data.Entities.Csv;

namespace CargaAnalitica.Models
{
    /// <summary>
    /// Contenedor para la extracción de los 3 archivos CSV.
    /// </summary>
    public class CsvData
    {
        public List<CustomerCsv> Clientes { get; set; } = new();
        public List<ProductCsv> Productos { get; set; } = new();
        public List<OrderCsv> Ventas { get; set; } = new();
    }
}