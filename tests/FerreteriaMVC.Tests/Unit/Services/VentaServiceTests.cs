using Microsoft.EntityFrameworkCore;

namespace FerreteriaMVC.Tests.Unit.Services;

public class VentaServiceTests
{
    private (FerreteriaMVC.Web.Data.AppDbContext db, VentaService svc, Producto producto) Setup()
    {
        var db = TestDbHelper.CreateInMemoryContext();
        TestDbHelper.SeedTestUser(db, "u1");
        var svc = new VentaService(db);
        var p = new Producto
        {
            Codigo = "V-001", Nombre = "Sierra", PrecioCompra = 30, PrecioVenta = 50,
            Stock = 100, StockMinimo = 5, CategoriaId = 1, Activo = true
        };
        db.Productos.Add(p);
        db.SaveChanges();
        return (db, svc, p);
    }

    [Fact]
    public async Task RegistrarAsync_VentaValida_DescuentaStock()
    {
        var (db, svc, p) = Setup();
        var venta = new Venta
        {
            UsuarioId = "u1", TipoComprobante = "Boleta",
            Detalles = new List<DetalleVenta> { new() { ProductoId = p.Id, Cantidad = 5, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(venta);
        Assert.Equal(95, db.Productos.Find(p.Id)!.Stock);
        Assert.NotNull(venta.NumeroComprobante);
    }

    [Fact]
    public async Task RegistrarAsync_StockInsuficiente_LanzaExcepcion()
    {
        var (_, svc, p) = Setup();
        var venta = new Venta
        {
            UsuarioId = "u1", TipoComprobante = "Boleta",
            Detalles = new List<DetalleVenta> { new() { ProductoId = p.Id, Cantidad = 999, PrecioUnitario = 50 } }
        };
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.RegistrarAsync(venta));
    }

    [Fact]
    public async Task RegistrarAsync_SinDetalles_LanzaExcepcion()
    {
        var (_, svc, _) = Setup();
        var venta = new Venta { UsuarioId = "u1", TipoComprobante = "Boleta", Detalles = new List<DetalleVenta>() };
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.RegistrarAsync(venta));
    }

    [Fact]
    public async Task RegistrarAsync_CalculaImpuesto12Porciento()
    {
        var (_, svc, p) = Setup();
        var venta = new Venta
        {
            UsuarioId = "u1", TipoComprobante = "Factura",
            Detalles = new List<DetalleVenta> { new() { ProductoId = p.Id, Cantidad = 2, PrecioUnitario = 100 } }
        };
        await svc.RegistrarAsync(venta);
        Assert.Equal(200m, venta.Subtotal);
        Assert.Equal(24m, venta.Impuesto); // 200 * 0.12
        Assert.Equal(224m, venta.Total);
    }

    [Fact]
    public async Task RegistrarAsync_GeneraNumeroComprobante()
    {
        var (_, svc, p) = Setup();
        var venta = new Venta
        {
            UsuarioId = "u1", TipoComprobante = "Boleta",
            Detalles = new List<DetalleVenta> { new() { ProductoId = p.Id, Cantidad = 1, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(venta);
        Assert.StartsWith("B-", venta.NumeroComprobante);
    }

    [Fact]
    public async Task RegistrarAsync_Factura_GeneraPrefijo()
    {
        var (_, svc, p) = Setup();
        var venta = new Venta
        {
            UsuarioId = "u1", TipoComprobante = "Factura",
            Detalles = new List<DetalleVenta> { new() { ProductoId = p.Id, Cantidad = 1, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(venta);
        Assert.StartsWith("F-", venta.NumeroComprobante);
    }

    [Fact]
    public async Task ObtenerTodasAsync_SinFiltro_RetornaVentas()
    {
        var (_, svc, p) = Setup();
        var venta = new Venta
        {
            UsuarioId = "u1", TipoComprobante = "Boleta",
            Detalles = new List<DetalleVenta> { new() { ProductoId = p.Id, Cantidad = 1, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(venta);
        var result = await svc.ObtenerTodasAsync();
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task ObtenerTodasAsync_ConFechas_Filtra()
    {
        var (_, svc, p) = Setup();
        var venta = new Venta
        {
            UsuarioId = "u1", TipoComprobante = "Boleta",
            Detalles = new List<DetalleVenta> { new() { ProductoId = p.Id, Cantidad = 1, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(venta);
        var result = await svc.ObtenerTodasAsync(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(1));
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task ObtenerPorIdAsync_Existe_Retorna()
    {
        var (_, svc, p) = Setup();
        var venta = new Venta
        {
            UsuarioId = "u1", TipoComprobante = "Boleta",
            Detalles = new List<DetalleVenta> { new() { ProductoId = p.Id, Cantidad = 1, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(venta);
        var result = await svc.ObtenerPorIdAsync(venta.Id);
        Assert.NotNull(result);
    }

    [Fact]
    public async Task ObtenerVentasHoyAsync_RetornaTotal()
    {
        var (_, svc, p) = Setup();
        var venta = new Venta
        {
            UsuarioId = "u1", TipoComprobante = "Boleta",
            Detalles = new List<DetalleVenta> { new() { ProductoId = p.Id, Cantidad = 1, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(venta);
        var total = await svc.ObtenerVentasHoyAsync();
        Assert.True(total > 0);
    }

    [Fact]
    public async Task ObtenerPorIdAsync_NoExiste_RetornaNull()
    {
        var (_, svc, _) = Setup();
        Assert.Null(await svc.ObtenerPorIdAsync(9999));
    }

    [Fact]
    public async Task ObtenerVentasHoyAsync_SinVentas_RetornaCero()
    {
        var (_, svc, _) = Setup();
        var total = await svc.ObtenerVentasHoyAsync();
        Assert.Equal(0m, total);
    }

    [Fact]
    public async Task ObtenerTodasAsync_FiltroUsuarioId()
    {
        var (db, svc, p) = Setup();
        TestDbHelper.SeedTestUser(db, "user-filter-test");
        var venta = new Venta
        {
            UsuarioId = "user-filter-test", TipoComprobante = "Boleta",
            Detalles = new List<DetalleVenta> { new() { ProductoId = p.Id, Cantidad = 1, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(venta);
        var ventasUser = await svc.ObtenerTodasAsync(usuarioId: "user-filter-test");
        Assert.NotEmpty(ventasUser);
        var ventasOtro = await svc.ObtenerTodasAsync(usuarioId: "otro-user");
        Assert.Empty(ventasOtro);
    }

    [Fact]
    public async Task GenerarNumeroComprobanteAsync_Boleta_FormatoCorrecto()
    {
        var (_, svc, p) = Setup();
        var venta = new Venta
        {
            UsuarioId = "u1", TipoComprobante = "Boleta",
            Detalles = new List<DetalleVenta> { new() { ProductoId = p.Id, Cantidad = 1, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(venta);
        Assert.Matches(@"B-\d{8}", venta.NumeroComprobante);
    }

    [Fact]
    public async Task RegistrarAsync_ProductoNoExiste_Lanza()
    {
        var (_, svc, _) = Setup();
        var venta = new Venta
        {
            UsuarioId = "u1", TipoComprobante = "Boleta",
            Detalles = new List<DetalleVenta> { new() { ProductoId = 9999, Cantidad = 1, PrecioUnitario = 50 } }
        };
        await Assert.ThrowsAsync<KeyNotFoundException>(() => svc.RegistrarAsync(venta));
    }

    [Fact]
    public async Task RegistrarAsync_MultipleDetalles_DescuentaTodos()
    {
        var (db, svc, p) = Setup();
        var p2 = new Producto { Codigo = "V-002", Nombre = "Clavo", PrecioCompra = 1, PrecioVenta = 3, Stock = 50, StockMinimo = 5, CategoriaId = 1, Activo = true };
        db.Productos.Add(p2);
        await db.SaveChangesAsync();
        var venta = new Venta
        {
            UsuarioId = "u1", TipoComprobante = "Factura",
            Detalles = new List<DetalleVenta>
            {
                new() { ProductoId = p.Id, Cantidad = 2, PrecioUnitario = 50 },
                new() { ProductoId = p2.Id, Cantidad = 10, PrecioUnitario = 3 }
            }
        };
        await svc.RegistrarAsync(venta);
        Assert.Equal(98, db.Productos.Find(p.Id)!.Stock);
        Assert.Equal(40, db.Productos.Find(p2.Id)!.Stock);
    }
}

