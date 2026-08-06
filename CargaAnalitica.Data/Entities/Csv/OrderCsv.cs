namespace AnalisisVentas.Data.Entities.Csv
{
    public class OrderCsv
    {
        /// <summary>
        /// Identificador único del pedido o factura.
        /// </summary>
        public int OrderID { get; set; }

        /// <summary>
        /// Identificador del cliente que realizó el pedido.
        /// </summary>
        public int CustomerID { get; set; }

        /// <summary>
        /// Fecha en la que se realizó el pedido.
        /// </summary>
        public DateTime OrderDate { get; set; }

        /// <summary>
        /// Estado actual del pedido (ej. Shipped, Pending).
        /// </summary>
        public string Status { get; set; } = string.Empty;
    }
}