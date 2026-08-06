using CargaAnalitica.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargaAnalitica.Data.Context.Configurations
{
    public partial class VwRendimientoProductoConfiguration : IEntityTypeConfiguration<VwRendimientoProducto>
    {
        public void Configure(EntityTypeBuilder<VwRendimientoProducto> entity)
        {
            entity
                .HasNoKey()
                .ToView("VW_RendimientoProductos");

            entity.Property(e => e.NombreCategoria)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.NombreProducto)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.PrecioBase).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.TotalIngresosGenerados).HasColumnType("decimal(38, 2)");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<VwRendimientoProducto> entity);
    }
}
