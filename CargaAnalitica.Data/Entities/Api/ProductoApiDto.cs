namespace CargaAnalitica.Data.Entities.Api
{
    public class ProductoApiDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal PrecioActual { get; set; }
        public int StockDisponible { get; set; }
    }
}
