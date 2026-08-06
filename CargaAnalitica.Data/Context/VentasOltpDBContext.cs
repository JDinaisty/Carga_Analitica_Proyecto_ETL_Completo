using CargaAnalitica.Data.Entities;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace CargaAnalitica.Data.Context;

public partial class VentasOltpDBContext : DbContext
{
    public VentasOltpDBContext(DbContextOptions<VentasOltpDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Venta> Ventas { get; set; }

    public virtual DbSet<VentasDetalle> VentasDetalles { get; set; }

    public virtual DbSet<VwAuditoriaConsistenciaTotale> VwAuditoriaConsistenciaTotales { get; set; }

    public virtual DbSet<VwHistorialValorCliente> VwHistorialValorClientes { get; set; }

    public virtual DbSet<VwRendimientoProducto> VwRendimientoProductos { get; set; }

    public virtual DbSet<VwResumenVentasDetallado> VwResumenVentasDetallados { get; set; }

    public virtual DbSet<VwVentasPorPai> VwVentasPorPais { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new Configurations.CategoriaConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.ClienteConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.ProductoConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.VentaConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.VentasDetalleConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.VwAuditoriaConsistenciaTotaleConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.VwHistorialValorClienteConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.VwRendimientoProductoConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.VwResumenVentasDetalladoConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.VwVentasPorPaiConfiguration());

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
