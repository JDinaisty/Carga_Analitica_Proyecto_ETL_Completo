
#nullable disable

namespace CargaAnalitica.Data.Entities;

public partial class VwHistorialValorCliente
{
    public int ClienteId { get; set; }

    public string NombreCliente { get; set; }

    public string Email { get; set; }

    public string Pais { get; set; }

    public int? TotalOrdenesRealizadas { get; set; }

    public decimal TotalMontoGastado { get; set; }

    public decimal? TicketPromedio { get; set; }
}