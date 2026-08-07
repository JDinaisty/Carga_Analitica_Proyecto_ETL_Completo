using CargaAnalitica.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargaAnalitica.Data.ContextAnalitic.Configurations
{
    public partial class FactVentaConfiguration : IEntityTypeConfiguration<FactVenta>
    {
        public void Configure(EntityTypeBuilder<FactVenta> entity)
        {
            entity.HasKey(e => e.IdFactVenta).IsClustered(false);

            entity.Property(e => e.CostoTotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CostoUnitarioEfectivo).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.IngresoBruto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.IngresoNeto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MetodoPago)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MontoDescuento).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MontoImpuesto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.NumeroFactura)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PrecioUnitarioEfectivo).HasColumnType("decimal(18, 2)");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<FactVenta> entity);
    }
}
