namespace FerreteriaMVC.Tests.Unit.Services;

public class ProductoServiceTests
{
    private (FerreteriaMVC.Web.Data.AppDbContext db, ProductoService service) Setup()
    {
        var db = TestDbHelper.CreateInMemoryContext();
        return (db, new ProductoService(db));
    }

    private Producto CrearProducto(string codigo = "P-001") => new()
    {
        Codigo = codigo, Nombre = $"Producto {codigo}", PrecioCompra = 10, PrecioVenta = 20,
        Stock = 50, StockMinimo = 5, CategoriaId = 1, Activo = true
    };

    // --- CrearAsync ---
    [Fact]
    public async Task CrearAsync_ProductoValido_Exitoso()
    {
        var (_, svc) = Setup();
        var p = CrearProducto();
        var result = await svc.CrearAsync(p);
        Assert.NotEqual(0, result.Id);
        Assert.True(result.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public async Task CrearAsync_CodigoDuplicado_LanzaExcepcion()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(CrearProducto("DUP-001"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.CrearAsync(CrearProducto("DUP-001")));
    }

    [Fact]
    public async Task CrearAsync_PrecioVentaMenorQueCompra_LanzaExcepcion()
    {
        var (_, svc) = Setup();
        var p = CrearProducto();
        p.PrecioVenta = 5; p.PrecioCompra = 10;
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.CrearAsync(p));
    }

    [Fact]
    public async Task CrearAsync_PrecioVentaIgualCompra_LanzaExcepcion()
    {
        var (_, svc) = Setup();
        var p = CrearProducto();
        p.PrecioVenta = 10; p.PrecioCompra = 10;
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.CrearAsync(p));
    }

    // --- ActualizarAsync ---
    [Fact]
    public async Task ActualizarAsync_DatosValidos_Actualiza()
    {
        var (db, svc) = Setup();
        var p = await svc.CrearAsync(CrearProducto());
        p.Nombre = "Nombre Nuevo";
        await svc.ActualizarAsync(p);
        var updated = await svc.ObtenerPorIdAsync(p.Id);
        Assert.Equal("Nombre Nuevo", updated!.Nombre);
    }

    [Fact]
    public async Task ActualizarAsync_CodigoDuplicado_LanzaExcepcion()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(CrearProducto("A-001"));
        var p2 = await svc.CrearAsync(CrearProducto("B-001"));
        p2.Codigo = "A-001";
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.ActualizarAsync(p2));
    }

    [Fact]
    public async Task ActualizarAsync_PrecioInvalido_LanzaExcepcion()
    {
        var (_, svc) = Setup();
        var p = await svc.CrearAsync(CrearProducto());
        p.PrecioVenta = 1; p.PrecioCompra = 10;
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.ActualizarAsync(p));
    }

    // --- ObtenerTodosAsync con filtros ---
    [Fact]
    public async Task ObtenerTodosAsync_SinFiltros_RetornaTodos()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(CrearProducto("F-001"));
        var result = await svc.ObtenerTodosAsync();
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task ObtenerTodosAsync_FiltroBusqueda_Funciona()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(CrearProducto("UNICO-999"));
        var result = await svc.ObtenerTodosAsync(busqueda: "UNICO-999");
        Assert.Single(result);
    }

    [Fact]
    public async Task ObtenerTodosAsync_FiltroCategoria_Funciona()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(CrearProducto("CAT-001"));
        var result = await svc.ObtenerTodosAsync(categoriaId: 1);
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task ObtenerTodosAsync_SoloActivos_Funciona()
    {
        var (db, svc) = Setup();
        var p = await svc.CrearAsync(CrearProducto("ACT-001"));
        await svc.CambiarEstadoAsync(p.Id, false);
        var activos = await svc.ObtenerTodosAsync(soloActivos: true);
        Assert.DoesNotContain(activos, x => x.Id == p.Id);
    }

    [Fact]
    public async Task ObtenerTodosAsync_SoloStockBajo_Funciona()
    {
        var (_, svc) = Setup();
        var p = CrearProducto("SB-001");
        p.Stock = 2; p.StockMinimo = 10;
        await svc.CrearAsync(p);
        var result = await svc.ObtenerTodosAsync(soloStockBajo: true);
        Assert.Contains(result, x => x.Codigo == "SB-001");
    }

    // --- ObtenerPorIdAsync ---
    [Fact]
    public async Task ObtenerPorIdAsync_Existe_Retorna()
    {
        var (_, svc) = Setup();
        var p = await svc.CrearAsync(CrearProducto());
        var result = await svc.ObtenerPorIdAsync(p.Id);
        Assert.NotNull(result);
    }

    [Fact]
    public async Task ObtenerPorIdAsync_NoExiste_RetornaNull()
    {
        var (_, svc) = Setup();
        Assert.Null(await svc.ObtenerPorIdAsync(9999));
    }

    // --- CambiarEstadoAsync ---
    [Fact]
    public async Task CambiarEstadoAsync_Desactiva()
    {
        var (_, svc) = Setup();
        var p = await svc.CrearAsync(CrearProducto());
        await svc.CambiarEstadoAsync(p.Id, false);
        var updated = await svc.ObtenerPorIdAsync(p.Id);
        Assert.False(updated!.Activo);
    }

    [Fact]
    public async Task CambiarEstadoAsync_IdInexistente_LanzaExcepcion()
    {
        var (_, svc) = Setup();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => svc.CambiarEstadoAsync(9999, false));
    }

    // --- CodigoExisteAsync ---
    [Fact]
    public async Task CodigoExisteAsync_Existe_True()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(CrearProducto("EX-001"));
        Assert.True(await svc.CodigoExisteAsync("EX-001"));
    }

    [Fact]
    public async Task CodigoExisteAsync_ExceptoId_False()
    {
        var (_, svc) = Setup();
        var p = await svc.CrearAsync(CrearProducto("EX-002"));
        Assert.False(await svc.CodigoExisteAsync("EX-002", p.Id));
    }

    [Fact]
    public async Task CodigoExisteAsync_NoExiste_False()
    {
        var (_, svc) = Setup();
        Assert.False(await svc.CodigoExisteAsync("NO-EXISTE"));
    }

    // --- ContarAsync ---
    [Fact]
    public async Task ContarProductosAsync_RetornaCantidad()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(CrearProducto("CNT-001"));
        Assert.True(await svc.ContarProductosAsync() > 0);
    }

    [Fact]
    public async Task ContarStockBajoAsync_RetornaCantidad()
    {
        var (_, svc) = Setup();
        var p = CrearProducto("CNT-SB");
        p.Stock = 1; p.StockMinimo = 10;
        await svc.CrearAsync(p);
        Assert.True(await svc.ContarStockBajoAsync() > 0);
    }

    // --- ObtenerActivosParaCatalogoAsync ---
    [Fact]
    public async Task CatalogoAsync_SoloActivos()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(CrearProducto("CAT-A1"));
        var result = await svc.ObtenerActivosParaCatalogoAsync();
        Assert.All(result, p => Assert.True(p.Activo));
    }

    [Fact]
    public async Task CatalogoAsync_FiltroPrecioMin()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(CrearProducto("PREC-001"));
        var result = await svc.ObtenerActivosParaCatalogoAsync(precioMin: 15);
        Assert.All(result, p => Assert.True(p.PrecioVenta >= 15));
    }

    [Fact]
    public async Task CatalogoAsync_FiltroPrecioMax()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(CrearProducto("PREC-002"));
        var result = await svc.ObtenerActivosParaCatalogoAsync(precioMax: 25);
        Assert.All(result, p => Assert.True(p.PrecioVenta <= 25));
    }

    [Fact]
    public async Task CatalogoAsync_FiltroBusqueda()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(CrearProducto("BUSQ-XYZ"));
        var result = await svc.ObtenerActivosParaCatalogoAsync(busqueda: "BUSQ-XYZ");
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task CatalogoAsync_FiltroCategoria()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(CrearProducto("CAT-FLT"));
        var result = await svc.ObtenerActivosParaCatalogoAsync(categoriaId: 1);
        Assert.All(result, p => Assert.Equal(1, p.CategoriaId));
    }
}
