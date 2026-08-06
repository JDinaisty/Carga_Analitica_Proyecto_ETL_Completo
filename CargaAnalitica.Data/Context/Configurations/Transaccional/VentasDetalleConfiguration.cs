using CargaAnalitica.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargaAnalitica.Data.Context.Configurations
{
    public partial class VentasDetalleConfiguration : IEntityTypeConfiguration<VentasDetalle>
    {
        public void Configure(EntityTypeBuilder<VentasDetalle> entity)
        {
            entity.HasKey(e => new { e.VentaId, e.ProductoId }).HasName("PK_Detalle");

            entity.ToTable("VENTAS_DETALLE");

            entity.Property(e => e.VentaId).HasColumnName("VentaID");
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.PrecioUnitario)
                .HasComputedColumnSql("(case when [Cantidad]=(0) then (0) else [Subtotal]/[Cantidad] end)", true)
                .HasColumnType("decimal(23, 13)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(12, 2)");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<VentasDetalle> entity);
    }
}
