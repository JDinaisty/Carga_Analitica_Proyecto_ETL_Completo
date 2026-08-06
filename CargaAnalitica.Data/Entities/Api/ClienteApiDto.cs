namespace CargaAnalitica.Data.Entities.Api
{
    public class ClienteApiDto
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string UltimaActualizacion { get; set; } = string.Empty;
    }
}
