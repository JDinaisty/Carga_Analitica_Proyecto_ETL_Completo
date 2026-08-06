#nullable disable

namespace CargaAnalitica.Data.Entities;

public partial class VwVentasPorPai
{
    public string Pais { get; set; }

    public int? TotalClientesRegistrados { get; set; }

    public int? TotalOrdenesProcesadas { get; set; }

    public decimal FacturacionTotal { get; set; }
}