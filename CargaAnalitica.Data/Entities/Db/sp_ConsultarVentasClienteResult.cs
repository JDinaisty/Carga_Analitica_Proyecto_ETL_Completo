using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargaAnalitica.Data.Entities
{
    public partial class sp_ConsultarVentasClienteResult
    {
        public int VentaID { get; set; }
        public DateTime FechaVenta { get; set; }
        [Column("TotalVenta", TypeName = "decimal(12,2)")]
        public decimal TotalVenta { get; set; }
        [StringLength(20)]
        public string EstadoOrden { get; set; }
        [StringLength(150)]
        public string Producto { get; set; }
        public int Cantidad { get; set; }
        [Column("PrecioUnitario", TypeName = "decimal(23,13)")]
        public decimal? PrecioUnitario { get; set; }
        [Column("Subtotal", TypeName = "decimal(12,2)")]
        public decimal Subtotal { get; set; }
    }
}
