using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FerreteriaMVC.Web.Models;

namespace FerreteriaMVC.Web.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<Compra> Compras => Set<Compra>();
    public DbSet<DetalleCompra> DetallesCompra => Set<DetalleCompra>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Categoria ──
        modelBuilder.Entity<Categoria>(e =>
        {
            e.HasIndex(c => c.Nombre).IsUnique();
            e.Property(c => c.Nombre).HasMaxLength(100);
        });

        // ── Producto ──
        modelBuilder.Entity<Producto>(e =>
        {
            e.HasIndex(p => p.Codigo).IsUnique();
            e.Property(p => p.Codigo).HasMaxLength(50);
            e.Property(p => p.Nombre).HasMaxLength(200);
            e.Property(p => p.PrecioCompra).HasPrecision(18, 2);
            e.Property(p => p.PrecioVenta).HasPrecision(18, 2);
            e.HasOne(p => p.Categoria)
             .WithMany(c => c.Productos)
             .HasForeignKey(p => p.CategoriaId)
             .OnDelete(DeleteBehavior.Restrict);
            // Ignorar propiedad computada
            e.Ignore(p => p.StockBajo);
        });

        // ── Proveedor ──
        modelBuilder.Entity<Proveedor>(e =>
        {
            e.HasIndex(p => p.RUC).IsUnique().HasFilter("[RUC] IS NOT NULL");
            e.Property(p => p.RUC).HasMaxLength(20);
        });

        // ── Compra ──
        modelBuilder.Entity<Compra>(e =>
        {
            e.Property(c => c.Total).HasPrecision(18, 2);
            e.HasOne(c => c.Proveedor)
             .WithMany(p => p.Compras)
             .HasForeignKey(c => c.ProveedorId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── DetalleCompra ──
        modelBuilder.Entity<DetalleCompra>(e =>
        {
            e.Property(d => d.PrecioUnitario).HasPrecision(18, 2);
            e.Ignore(d => d.Subtotal); // Computado en código
            e.HasOne(d => d.Compra)
             .WithMany(c => c.Detalles)
             .HasForeignKey(d => d.CompraId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(d => d.Producto)
             .WithMany(p => p.DetallesCompra)
             .HasForeignKey(d => d.ProductoId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Venta ──
        modelBuilder.Entity<Venta>(e =>
        {
            e.Property(v => v.Subtotal).HasPrecision(18, 2);
            e.Property(v => v.Impuesto).HasPrecision(18, 2);
            e.Property(v => v.Total).HasPrecision(18, 2);
            e.HasOne(v => v.Usuario)
             .WithMany(u => u.Ventas)
             .HasForeignKey(v => v.UsuarioId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── DetalleVenta ──
        modelBuilder.Entity<DetalleVenta>(e =>
        {
            e.Property(d => d.PrecioUnitario).HasPrecision(18, 2);
            e.Ignore(d => d.Subtotal);
            e.HasOne(d => d.Venta)
             .WithMany(v => v.Detalles)
             .HasForeignKey(d => d.VentaId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(d => d.Producto)
             .WithMany(p => p.DetallesVenta)
             .HasForeignKey(d => d.ProductoId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Pedido ──
        modelBuilder.Entity<Pedido>(e =>
        {
            e.Property(p => p.Total).HasPrecision(18, 2);
            e.Property(p => p.Estado).HasMaxLength(20);
            e.HasOne(p => p.Cliente)
             .WithMany(u => u.Pedidos)
             .HasForeignKey(p => p.ClienteId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── DetallePedido ──
        modelBuilder.Entity<DetallePedido>(e =>
        {
            e.Property(d => d.PrecioUnitario).HasPrecision(18, 2);
            e.Ignore(d => d.Subtotal);
            e.HasOne(d => d.Pedido)
             .WithMany(p => p.Detalles)
             .HasForeignKey(d => d.PedidoId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(d => d.Producto)
             .WithMany(p => p.DetallesPedido)
             .HasForeignKey(d => d.ProductoId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Seed: Categorías base ──
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Herramientas Manuales", Descripcion = "Martillos, destornilladores, llaves, etc.", Activo = true },
            new Categoria { Id = 2, Nombre = "Herramientas Eléctricas", Descripcion = "Taladros, sierras, amoladoras, etc.", Activo = true },
            new Categoria { Id = 3, Nombre = "Materiales de Construcción", Descripcion = "Cemento, arena, ladrillos, etc.", Activo = true },
            new Categoria { Id = 4, Nombre = "Pinturas y Acabados", Descripcion = "Pinturas, brochas, rodillos, solventes", Activo = true },
            new Categoria { Id = 5, Nombre = "Electricidad", Descripcion = "Cables, interruptores, focos, enchufes", Activo = true },
            new Categoria { Id = 6, Nombre = "Plomería", Descripcion = "Tubos, conexiones, válvulas, pegamentos", Activo = true },
            new Categoria { Id = 7, Nombre = "Tornillería y Fijación", Descripcion = "Tornillos, clavos, pernos, anclas", Activo = true },
            new Categoria { Id = 8, Nombre = "Seguridad Industrial", Descripcion = "Guantes, cascos, gafas, arneses", Activo = true }
        );
    }
}
