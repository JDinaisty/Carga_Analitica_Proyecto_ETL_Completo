using CargaAnalitica.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargaAnalitica.Data.ContextAnalitic.Configurations
{
    public partial class DimFuenteDatoConfiguration : IEntityTypeConfiguration<DimFuenteDato>
    {
        public void Configure(EntityTypeBuilder<DimFuenteDato> entity)
        {
            entity.HasKey(e => e.FuenteKey).HasName("PK__DimFuent__6C83FD22EFEE8518");

            entity.Property(e => e.EstadoCarga)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FechaExtraccion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IdFuenteOrigen)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TipoFuente)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false);

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<DimFuenteDato> entity);
    }
}
