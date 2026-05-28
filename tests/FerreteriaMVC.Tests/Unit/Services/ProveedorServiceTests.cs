namespace FerreteriaMVC.Tests.Unit.Services;

public class ProveedorServiceTests
{
    private (FerreteriaMVC.Web.Data.AppDbContext db, ProveedorService svc) Setup()
    {
        var db = TestDbHelper.CreateInMemoryContext();
        return (db, new ProveedorService(db));
    }

    [Fact]
    public async Task CrearAsync_ProveedorValido_Exitoso()
    {
        var (_, svc) = Setup();
        var p = new Proveedor { Nombre = "Distribuidor", RUC = "12345678901" };
        var result = await svc.CrearAsync(p);
        Assert.NotEqual(0, result.Id);
    }

    [Fact]
    public async Task CrearAsync_RucDuplicado_LanzaExcepcion()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(new Proveedor { Nombre = "A", RUC = "DUP-RUC" });
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            svc.CrearAsync(new Proveedor { Nombre = "B", RUC = "DUP-RUC" }));
    }

    [Fact]
    public async Task CrearAsync_RucNull_NoLanzaExcepcion()
    {
        var (_, svc) = Setup();
        var p = await svc.CrearAsync(new Proveedor { Nombre = "Sin RUC" });
        Assert.NotEqual(0, p.Id);
    }

    [Fact]
    public async Task CrearAsync_RucEmpty_NoLanzaExcepcion()
    {
        var (_, svc) = Setup();
        var p = await svc.CrearAsync(new Proveedor { Nombre = "Empty RUC", RUC = "" });
        Assert.NotEqual(0, p.Id);
    }

    [Fact]
    public async Task ObtenerTodosAsync_SinFiltro_Retorna()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(new Proveedor { Nombre = "Test" });
        var result = await svc.ObtenerTodosAsync();
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task ObtenerTodosAsync_SoloActivos_Filtra()
    {
        var (_, svc) = Setup();
        var p = await svc.CrearAsync(new Proveedor { Nombre = "Inactivo" });
        await svc.CambiarEstadoAsync(p.Id, false);
        var activos = await svc.ObtenerTodosAsync(soloActivos: true);
        Assert.DoesNotContain(activos, x => x.Id == p.Id);
    }

    [Fact]
    public async Task ObtenerPorIdAsync_Existe_Retorna()
    {
        var (_, svc) = Setup();
        var p = await svc.CrearAsync(new Proveedor { Nombre = "Buscar" });
        Assert.NotNull(await svc.ObtenerPorIdAsync(p.Id));
    }

    [Fact]
    public async Task ObtenerPorIdAsync_NoExiste_RetornaNull()
    {
        var (_, svc) = Setup();
        Assert.Null(await svc.ObtenerPorIdAsync(9999));
    }

    [Fact]
    public async Task ActualizarAsync_DatosValidos_Actualiza()
    {
        var (_, svc) = Setup();
        var p = await svc.CrearAsync(new Proveedor { Nombre = "Original" });
        p.Nombre = "Modificado";
        await svc.ActualizarAsync(p);
        var updated = await svc.ObtenerPorIdAsync(p.Id);
        Assert.Equal("Modificado", updated!.Nombre);
    }

    [Fact]
    public async Task ActualizarAsync_RucDuplicado_LanzaExcepcion()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(new Proveedor { Nombre = "A", RUC = "EXIST" });
        var p2 = await svc.CrearAsync(new Proveedor { Nombre = "B", RUC = "OTHER" });
        p2.RUC = "EXIST";
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.ActualizarAsync(p2));
    }

    [Fact]
    public async Task ActualizarAsync_MismoRuc_NoLanza()
    {
        var (_, svc) = Setup();
        var p = await svc.CrearAsync(new Proveedor { Nombre = "Self", RUC = "SELF-RUC" });
        p.Nombre = "Self Updated";
        await svc.ActualizarAsync(p); // No debe lanzar ya que es el mismo proveedor
        Assert.Equal("Self Updated", (await svc.ObtenerPorIdAsync(p.Id))!.Nombre);
    }

    [Fact]
    public async Task CambiarEstadoAsync_Desactiva()
    {
        var (_, svc) = Setup();
        var p = await svc.CrearAsync(new Proveedor { Nombre = "Activo" });
        await svc.CambiarEstadoAsync(p.Id, false);
        Assert.False((await svc.ObtenerPorIdAsync(p.Id))!.Activo);
    }

    [Fact]
    public async Task CambiarEstadoAsync_IdInexistente_Lanza()
    {
        var (_, svc) = Setup();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => svc.CambiarEstadoAsync(9999, false));
    }

    [Fact]
    public async Task RucExisteAsync_Existe_True()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(new Proveedor { Nombre = "X", RUC = "R-001" });
        Assert.True(await svc.RucExisteAsync("R-001"));
    }

    [Fact]
    public async Task RucExisteAsync_ExceptoId_False()
    {
        var (_, svc) = Setup();
        var p = await svc.CrearAsync(new Proveedor { Nombre = "X", RUC = "R-002" });
        Assert.False(await svc.RucExisteAsync("R-002", p.Id));
    }

    [Fact]
    public async Task RucExisteAsync_NoExiste_False()
    {
        var (_, svc) = Setup();
        Assert.False(await svc.RucExisteAsync("NO-EXISTE"));
    }
}
