using CargaAnalitica.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargaAnalitica.Data.Context.Configurations
{
    public partial class VentaConfiguration : IEntityTypeConfiguration<Venta>
    {
        public void Configure(EntityTypeBuilder<Venta> entity)
        {
            entity.HasKey(e => e.VentaId).HasName("PK__VENTAS__5B41514C21390F74");

            entity.ToTable("VENTAS");

            entity.Property(e => e.VentaId)
                .ValueGeneratedNever()
                .HasColumnName("VentaID");
            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.EstadoOrden)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.FechaVenta).HasColumnType("datetime");
            entity.Property(e => e.TotalVenta).HasColumnType("decimal(12, 2)");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<Venta> entity);
    }
}
