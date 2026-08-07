using CargaAnalitica.Data.Entities;

namespace CargaAnalitica.Models
{
    /// <summary>
    /// Contenedor que agrupa todas las entidades transformadas listas para ser cargadas en el Data Warehouse.
    /// </summary>
    public class DataWarehouseModel
    {
        public List<DimCliente> Clientes { get; set; } = new();
        public List<DimProducto> Productos { get; set; } = new();
        public List<DimFuenteDato> Fuentes { get; set; } = new();
        public List<FactVenta> HechosVentas { get; set; } = new();
    }
}