namespace FerreteriaMVC.Tests.Unit.Services;

public class CompraServiceTests
{
    private (FerreteriaMVC.Web.Data.AppDbContext db, CompraService svc, Producto producto, Proveedor proveedor) Setup()
    {
        var db = TestDbHelper.CreateInMemoryContext();
        var svc = new CompraService(db);
        var prov = new Proveedor { Nombre = "Proveedor Test", Activo = true };
        db.Proveedores.Add(prov);
        var p = new Producto
        {
            Codigo = "C-001", Nombre = "Taladro", PrecioCompra = 50, PrecioVenta = 80,
            Stock = 10, StockMinimo = 5, CategoriaId = 1, Activo = true
        };
        db.Productos.Add(p);
        db.SaveChanges();
        return (db, svc, p, prov);
    }

    [Fact]
    public async Task RegistrarAsync_IncrementaStock()
    {
        var (db, svc, p, prov) = Setup();
        var compra = new Compra
        {
            ProveedorId = prov.Id,
            Detalles = new List<DetalleCompra> { new() { ProductoId = p.Id, Cantidad = 20, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(compra);
        Assert.Equal(30, db.Productos.Find(p.Id)!.Stock);
    }

    [Fact]
    public async Task RegistrarAsync_CalculaTotal()
    {
        var (_, svc, p, prov) = Setup();
        var compra = new Compra
        {
            ProveedorId = prov.Id,
            Detalles = new List<DetalleCompra> { new() { ProductoId = p.Id, Cantidad = 5, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(compra);
        Assert.Equal(250m, compra.Total);
    }

    [Fact]
    public async Task RegistrarAsync_ActualizaPrecioCompra()
    {
        var (db, svc, p, prov) = Setup();
        var compra = new Compra
        {
            ProveedorId = prov.Id,
            Detalles = new List<DetalleCompra> { new() { ProductoId = p.Id, Cantidad = 5, PrecioUnitario = 60 } }
        };
        await svc.RegistrarAsync(compra);
        Assert.Equal(60, db.Productos.Find(p.Id)!.PrecioCompra);
    }

    [Fact]
    public async Task RegistrarAsync_SinDetalles_LanzaExcepcion()
    {
        var (_, svc, _, prov) = Setup();
        var compra = new Compra { ProveedorId = prov.Id, Detalles = new List<DetalleCompra>() };
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.RegistrarAsync(compra));
    }

    [Fact]
    public async Task RegistrarAsync_MarcaFecha()
    {
        var (_, svc, p, prov) = Setup();
        var compra = new Compra
        {
            ProveedorId = prov.Id,
            Detalles = new List<DetalleCompra> { new() { ProductoId = p.Id, Cantidad = 1, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(compra);
        Assert.True(compra.Fecha <= DateTime.UtcNow);
    }

    [Fact]
    public async Task ObtenerTodasAsync_SinFiltro_Retorna()
    {
        var (_, svc, p, prov) = Setup();
        var compra = new Compra
        {
            ProveedorId = prov.Id,
            Detalles = new List<DetalleCompra> { new() { ProductoId = p.Id, Cantidad = 1, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(compra);
        var result = await svc.ObtenerTodasAsync();
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task ObtenerTodasAsync_ConFechas_Filtra()
    {
        var (_, svc, p, prov) = Setup();
        var compra = new Compra
        {
            ProveedorId = prov.Id,
            Detalles = new List<DetalleCompra> { new() { ProductoId = p.Id, Cantidad = 1, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(compra);
        var result = await svc.ObtenerTodasAsync(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(1));
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task ObtenerTodasAsync_ConProveedor_Filtra()
    {
        var (_, svc, p, prov) = Setup();
        var compra = new Compra
        {
            ProveedorId = prov.Id,
            Detalles = new List<DetalleCompra> { new() { ProductoId = p.Id, Cantidad = 1, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(compra);
        var result = await svc.ObtenerTodasAsync(proveedorId: prov.Id);
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task ObtenerPorIdAsync_Existe_Retorna()
    {
        var (_, svc, p, prov) = Setup();
        var compra = new Compra
        {
            ProveedorId = prov.Id,
            Detalles = new List<DetalleCompra> { new() { ProductoId = p.Id, Cantidad = 1, PrecioUnitario = 50 } }
        };
        await svc.RegistrarAsync(compra);
        Assert.NotNull(await svc.ObtenerPorIdAsync(compra.Id));
    }

    [Fact]
    public async Task ObtenerPorIdAsync_NoExiste_RetornaNull()
    {
        var (_, svc, _, _) = Setup();
        Assert.Null(await svc.ObtenerPorIdAsync(9999));
    }

    [Fact]
    public async Task RegistrarAsync_ProductoNoExiste_Lanza()
    {
        var (_, svc, _, prov) = Setup();
        var compra = new Compra
        {
            ProveedorId = prov.Id,
            Detalles = new List<DetalleCompra> { new() { ProductoId = 9999, Cantidad = 1, PrecioUnitario = 50 } }
        };
        await Assert.ThrowsAsync<KeyNotFoundException>(() => svc.RegistrarAsync(compra));
    }

    [Fact]
    public async Task RegistrarAsync_DetallesNull_Lanza()
    {
        var (_, svc, _, prov) = Setup();
        var compra = new Compra { ProveedorId = prov.Id, Detalles = null! };
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.RegistrarAsync(compra));
    }

    [Fact]
    public async Task RegistrarAsync_MultipleDetalles_IncrementaTodos()
    {
        var (db, svc, p, prov) = Setup();
        var p2 = new Producto { Codigo = "C-002", Nombre = "Clavo", PrecioCompra = 1, PrecioVenta = 3, Stock = 5, StockMinimo = 2, CategoriaId = 1, Activo = true };
        db.Productos.Add(p2);
        await db.SaveChangesAsync();
        var compra = new Compra
        {
            ProveedorId = prov.Id,
            Detalles = new List<DetalleCompra>
            {
                new() { ProductoId = p.Id, Cantidad = 10, PrecioUnitario = 50 },
                new() { ProductoId = p2.Id, Cantidad = 20, PrecioUnitario = 1 }
            }
        };
        await svc.RegistrarAsync(compra);
        Assert.Equal(20, db.Productos.Find(p.Id)!.Stock); // 10 + 10
        Assert.Equal(25, db.Productos.Find(p2.Id)!.Stock); // 5 + 20
        Assert.Equal(520m, compra.Total); // 10*50 + 20*1
    }
}
