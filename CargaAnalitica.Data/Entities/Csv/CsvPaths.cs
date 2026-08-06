namespace CargaAnalitica.Models
{
    /// <summary>
    /// Contenedor de las rutas de origen de los CSV actualizados.
    /// </summary>
    public class CsvPaths
    {
        public string ClientesPath { get; set; } = string.Empty;
        public string ProductosPath { get; set; } = string.Empty;
        public string VentasPath { get; set; } = string.Empty;
    }
}