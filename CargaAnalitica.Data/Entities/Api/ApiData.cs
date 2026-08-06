namespace CargaAnalitica.Data.Entities.Api
{
    /// <summary>
    /// Contenedor para los datos extraídos desde la API REST.
    /// </summary>
    public class ApiData
    {
        public List<ClienteApiDto> Clientes { get; set; } = new();
        public List<ProductoApiDto> Productos { get; set; } = new();
    }
}
