using CargaAnalitica.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargaAnalitica.Data.Context.Configurations
{
    public partial class VwVentasPorPaiConfiguration : IEntityTypeConfiguration<VwVentasPorPai>
    {
        public void Configure(EntityTypeBuilder<VwVentasPorPai> entity)
        {
            entity
                .HasNoKey()
                .ToView("VW_VentasPorPais");

            entity.Property(e => e.FacturacionTotal).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.Pais).HasMaxLength(80);

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<VwVentasPorPai> entity);
    }
}
