#nullable disable

namespace CargaAnalitica.Data.Entities;

public partial class Venta
{
    public int VentaId { get; set; }

    public int ClienteId { get; set; }

    public DateTime FechaVenta { get; set; }

    public decimal TotalVenta { get; set; }

    public string EstadoOrden { get; set; }
}