using CargaAnalitica.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargaAnalitica.Data.Context.Configurations
{
    public partial class DimProductoConfiguration : IEntityTypeConfiguration<DimProducto>
    {
        public void Configure(EntityTypeBuilder<DimProducto> entity)
        {
            entity.HasKey(e => e.ProductoKey).HasName("PK__DimProdu__902B831144DD7C2C");

            entity.ToTable("DimProducto");

            entity.Property(e => e.Categoria)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IdProductoOrigen)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.PrecioCatalogo).HasColumnType("decimal(18, 2)");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<DimProducto> entity);
    }
}
