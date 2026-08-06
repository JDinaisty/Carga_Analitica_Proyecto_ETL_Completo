#nullable disable
using CargaAnalitica.Data.Entities;

namespace CargaAnalitica.Data.Context
{
    public partial interface IVentasOltpDBContextProcedures
    {
        Task<List<sp_ConsultarVentasClienteResult>> sp_ConsultarVentasClienteAsync(int? clienteID, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> sp_InsertarVentaCabeceraAsync(int? ventaID, int? clienteID, DateTime? fechaVenta, string estadoOrden, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> sp_InsertarVentaDetalleAsync(int? ventaID, int? productoID, int? cantidad, decimal? subtotal, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> sp_RegistrarCategoriaAsync(string nombreCategoria, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> sp_RegistrarClienteAsync(int? clienteID, string nombre, string apellido, string email, string telefono, string ciudad, string pais, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
        Task<int> sp_RegistrarProductoAsync(int? productoID, int? categoriaID, string nombre, decimal? precioBase, int? stockActual, OutputParameter<int> returnValue = null, CancellationToken cancellationToken = default);
    }
}
