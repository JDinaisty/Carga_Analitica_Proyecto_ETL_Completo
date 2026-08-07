using CargaAnalitica.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargaAnalitica.Data.ContextAnalitic.Configurations
{
    public partial class DimTiempoConfiguration : IEntityTypeConfiguration<DimTiempo>
    {
        public void Configure(EntityTypeBuilder<DimTiempo> entity)
        {
            entity.HasKey(e => e.DateKey).HasName("PK__DimTiemp__40DF45E3B9BBD9ED");

            entity.ToTable("DimTiempo");

            entity.Property(e => e.DateKey).ValueGeneratedNever();
            entity.Property(e => e.DiaNombreSemana)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MesNombre)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false);

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<DimTiempo> entity);
    }
}
