namespace AnalisisVentas.Data.Entities.Csv
{
    public class OrderDetailCsv
    {
        /// <summary>
        /// Identificador del pedido al que pertenece este detalle.
        /// </summary>
        public int OrderID { get; set; }

        /// <summary>
        /// Identificador del producto vendido.
        /// </summary>
        public int ProductID { get; set; }

        /// <summary>
        /// Cantidad de unidades vendidas del producto.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Precio total por la cantidad de productos en esta línea de detalle.
        /// </summary>
        public decimal TotalPrice { get; set; }
    }
}