using CargaAnalitica.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace CargaAnalitica.Data.Context.Configurations
{
    public partial class VwHistorialValorClienteConfiguration : IEntityTypeConfiguration<VwHistorialValorCliente>
    {
        public void Configure(EntityTypeBuilder<VwHistorialValorCliente> entity)
        {
            entity
                .HasNoKey()
                .ToView("VW_HistorialValorClientes");

            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.NombreCliente)
                .IsRequired()
                .HasMaxLength(201);
            entity.Property(e => e.Pais).HasMaxLength(80);
            entity.Property(e => e.TicketPromedio).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.TotalMontoGastado).HasColumnType("decimal(38, 2)");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<VwHistorialValorCliente> entity);
    }
}
