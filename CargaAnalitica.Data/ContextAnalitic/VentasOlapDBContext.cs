using CargaAnalitica.Data.Entities;
using Microsoft.EntityFrameworkCore;
#nullable disable

namespace CargaAnalitica.Data.ContextAnalitic;

public partial class VentasOlapDBContext : DbContext
{
    public VentasOlapDBContext(DbContextOptions<VentasOlapDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AnalyticsVentasGlobale> AnalyticsVentasGlobales { get; set; }

    public virtual DbSet<DimCliente> DimClientes { get; set; }

    public virtual DbSet<DimFuenteDato> DimFuenteDatos { get; set; }

    public virtual DbSet<DimProducto> DimProductos { get; set; }

    public virtual DbSet<DimTiempo> DimTiempos { get; set; }

    public virtual DbSet<FactVenta> FactVentas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new Configurations.AnalyticsVentasGlobaleConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.DimClienteConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.DimFuenteDatoConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.DimProductoConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.DimTiempoConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.FactVentaConfiguration());

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
