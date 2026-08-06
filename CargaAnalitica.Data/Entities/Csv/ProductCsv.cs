namespace AnalisisVentas.Data.Entities.Csv
{
    public class ProductCsv
    {
        /// <summary>
        /// Identificador único del producto.
        /// </summary>
        public int ProductID { get; set; }

        /// <summary>
        /// Nombre descriptivo del producto.
        /// </summary>
        public string ProductName { get; set; } = string.Empty;

        /// <summary>
        /// Categoría a la que pertenece el producto.
        /// </summary>
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Precio unitario o de catálogo del producto.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Cantidad de unidades disponibles en el inventario.
        /// </summary>
        public int Stock { get; set; }
    }
}