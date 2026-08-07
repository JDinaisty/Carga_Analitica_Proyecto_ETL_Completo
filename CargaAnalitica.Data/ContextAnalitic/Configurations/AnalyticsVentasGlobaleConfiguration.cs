using CargaAnalitica.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargaAnalitica.Data.ContextAnalitic.Configurations
{
    public partial class AnalyticsVentasGlobaleConfiguration : IEntityTypeConfiguration<AnalyticsVentasGlobale>
    {
        public void Configure(EntityTypeBuilder<AnalyticsVentasGlobale> entity)
        {
            entity
                .HasNoKey()
                .ToView("Analytics_Ventas_Globales");

            entity.Property(e => e.CategoríaProducto)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Categoría Producto");
            entity.Property(e => e.CiudadCliente)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Ciudad Cliente");
            entity.Property(e => e.CostoTotal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Costo Total");
            entity.Property(e => e.DescuentoAplicado)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Descuento Aplicado");
            entity.Property(e => e.FuenteDeDatosOrigen)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Fuente de Datos Origen");
            entity.Property(e => e.IngresoBruto)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Ingreso Bruto");
            entity.Property(e => e.IngresoNeto)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Ingreso Neto");
            entity.Property(e => e.Mes)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MétodoDePago)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Método de Pago");
            entity.Property(e => e.NombreCliente)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Nombre Cliente");
            entity.Property(e => e.NombreProducto)
                .IsRequired()
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Nombre Producto");
            entity.Property(e => e.NúmeroDeFactura)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Número de Factura");
            entity.Property(e => e.PaísCliente)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("País Cliente");
            entity.Property(e => e.PrecioUnitario)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Precio Unitario");
            entity.Property(e => e.SegmentoCliente)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Segmento Cliente");
            entity.Property(e => e.UnidadesVendidas).HasColumnName("Unidades Vendidas");
            entity.Property(e => e.UtilidadNeta)
                .HasColumnType("decimal(19, 2)")
                .HasColumnName("Utilidad Neta");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<AnalyticsVentasGlobale> entity);
    }
}
