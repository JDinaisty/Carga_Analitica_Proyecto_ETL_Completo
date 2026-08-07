using CargaAnalitica.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargaAnalitica.Data.Context.Configurations
{
    public partial class VwAuditoriaConsistenciaTotaleConfiguration : IEntityTypeConfiguration<VwAuditoriaConsistenciaTotale>
    {
        public void Configure(EntityTypeBuilder<VwAuditoriaConsistenciaTotale> entity)
        {
            entity
                .HasNoKey()
                .ToView("VW_AuditoriaConsistenciaTotales");

            entity.Property(e => e.DiferenciaCalculada).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.EstadoValidacion)
                .IsRequired()
                .HasMaxLength(13)
                .IsUnicode(false);
            entity.Property(e => e.TotalRealEnDetalles).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.TotalRegistradoEnVenta).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.VentaId).HasColumnName("VentaID");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<VwAuditoriaConsistenciaTotale> entity);
    }
}
