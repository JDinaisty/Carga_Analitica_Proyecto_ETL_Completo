namespace CargaAnalitica.Models.Responses
{
    /// <summary>
    /// Patrón de respuesta estandarizado para mantener el flujo del Worker sin lanzar excepciones fatales.
    /// </summary>
    public class EtlResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public string? ErrorDetails { get; set; }

        public static EtlResponse<T> Ok(T data, string message = "Operación exitosa")
        {
            return new EtlResponse<T> { Success = true, Data = data, Message = message };
        }

        public static EtlResponse<T> Fail(string message, string? errorDetails = null)
        {
            return new EtlResponse<T> { Success = false, Message = message, ErrorDetails = errorDetails };
        }
    }
}