using CargaAnalitica.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargaAnalitica.Data.Context.Configurations
{
    public partial class DimVendedorConfiguration : IEntityTypeConfiguration<DimVendedor>
    {
        public void Configure(EntityTypeBuilder<DimVendedor> entity)
        {
            entity.HasKey(e => e.VendedorKey).HasName("PK__DimVende__8EB1CB09A8528B2B");

            entity.ToTable("DimVendedor");

            entity.Property(e => e.CanalVenta)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IdVendedorOrigen)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false);

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<DimVendedor> entity);
    }
}
