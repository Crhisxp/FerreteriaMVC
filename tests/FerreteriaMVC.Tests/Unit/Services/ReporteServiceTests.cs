namespace FerreteriaMVC.Tests.Unit.Services;

public class ReporteServiceTests
{
    private FerreteriaMVC.Web.Data.AppDbContext SetupConDatos()
    {
        var db = TestDbHelper.CreateInMemoryContext();
        var producto = new Producto
        {
            Codigo = "RPT-001", Nombre = "Martillo", PrecioCompra = 10, PrecioVenta = 25,
            Stock = 50, StockMinimo = 5, CategoriaId = 1, Activo = true
        };
        var producto2 = new Producto
        {
            Codigo = "RPT-002", Nombre = "Destornillador", PrecioCompra = 5, PrecioVenta = 12,
            Stock = 30, StockMinimo = 5, CategoriaId = 1, Activo = true
        };
        db.Productos.AddRange(producto, producto2);
        db.SaveChanges();

        db.Ventas.AddRange(
            new Venta
            {
                UsuarioId = "u1", TipoComprobante = "Boleta", NumeroComprobante = "B-001",
                Fecha = DateTime.UtcNow, Subtotal = 75, Impuesto = 9, Total = 84,
                Detalles = new List<DetalleVenta> { new() { ProductoId = producto.Id, Cantidad = 3, PrecioUnitario = 25 } }
            },
            new Venta
            {
                UsuarioId = "u1", TipoComprobante = "Factura", NumeroComprobante = "F-001",
                Fecha = DateTime.UtcNow.AddDays(-5), Subtotal = 24, Impuesto = 2.88m, Total = 26.88m,
                Detalles = new List<DetalleVenta> { new() { ProductoId = producto2.Id, Cantidad = 2, PrecioUnitario = 12 } }
            }
        );
        db.SaveChanges();
        return db;
    }

    [Fact]
    public async Task ObtenerVentasPorRangoAsync_ConVentas_RetornaTotal()
    {
        var db = SetupConDatos();
        var svc = new ReporteService(db);
        var total = await svc.ObtenerVentasPorRangoAsync(DateTime.UtcNow.AddDays(-30), DateTime.UtcNow.AddDays(1));
        Assert.True(total > 0);
    }

    [Fact]
    public async Task ObtenerVentasPorRangoAsync_SinVentas_RetornaCero()
    {
        var db = SetupConDatos();
        var svc = new ReporteService(db);
        var total = await svc.ObtenerVentasPorRangoAsync(DateTime.UtcNow.AddYears(-10), DateTime.UtcNow.AddYears(-9));
        Assert.Equal(0, total);
    }

    [Fact]
    public async Task ObtenerMasVendidosAsync_RetornaProductos()
    {
        var db = SetupConDatos();
        var svc = new ReporteService(db);
        var result = await svc.ObtenerMasVendidosAsync(5);
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task ObtenerMasVendidosAsync_RespetaLimite()
    {
        var db = SetupConDatos();
        var svc = new ReporteService(db);
        var result = await svc.ObtenerMasVendidosAsync(1);
        Assert.Single(result);
    }

    [Fact]
    public async Task ObtenerValorInventarioAsync_Calcula()
    {
        var db = SetupConDatos();
        var svc = new ReporteService(db);
        var valor = await svc.ObtenerValorInventarioAsync();
        Assert.True(valor > 0);
    }

    [Fact]
    public async Task ObtenerGastoComprasMensualAsync_SinCompras_Cero()
    {
        var db = TestDbHelper.CreateInMemoryContext();
        var svc = new ReporteService(db);
        var gasto = await svc.ObtenerGastoComprasMensualAsync(2020, 1);
        Assert.Equal(0, gasto);
    }

    [Fact]
    public async Task ObtenerVentasMensualesAsync_RetornaDatos()
    {
        var db = SetupConDatos();
        var svc = new ReporteService(db);
        var ventas = await svc.ObtenerVentasMensualesAsync(DateTime.UtcNow.Year);
        Assert.NotNull(ventas);
    }
}
