using CargaAnalitica.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargaAnalitica.Data.Context.Configurations
{
    public partial class VwResumenVentasDetalladoConfiguration : IEntityTypeConfiguration<VwResumenVentasDetallado>
    {
        public void Configure(EntityTypeBuilder<VwResumenVentasDetallado> entity)
        {
            entity
                .HasNoKey()
                .ToView("VW_ResumenVentasDetallado");

            entity.Property(e => e.Ciudad).HasMaxLength(80);
            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.CorreoCliente)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.EstadoOrden)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.FechaVenta).HasColumnType("datetime");
            entity.Property(e => e.NombreCategoria)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.NombreCliente)
                .IsRequired()
                .HasMaxLength(201);
            entity.Property(e => e.NombreProducto)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.Pais).HasMaxLength(80);
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(23, 13)");
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.TotalFactura).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.VentaId).HasColumnName("VentaID");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<VwResumenVentasDetallado> entity);
    }
}
