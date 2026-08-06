namespace AnalisisVentas.Data.Entities.Csv
{
    public class CustomerCsv
    {
        /// <summary>
        /// Identificador único del cliente.
        /// </summary>
        public int CustomerID { get; set; }

        /// <summary>
        /// Primer nombre del cliente.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Apellido del cliente.
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Correo electrónico de contacto del cliente.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Número de teléfono del cliente.
        /// </summary>
        public string Phone { get; set; } = string.Empty;

        /// <summary>
        /// Ciudad de residencia del cliente.
        /// </summary>
        public string City { get; set; } = string.Empty;

        /// <summary>
        /// País de residencia del cliente.
        /// </summary>
        public string Country { get; set; } = string.Empty;
    }
}