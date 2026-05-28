namespace FerreteriaMVC.Tests.Unit.Services;

public class CategoriaServiceTests
{
    private (FerreteriaMVC.Web.Data.AppDbContext db, CategoriaService svc) Setup()
    {
        var db = TestDbHelper.CreateInMemoryContext();
        return (db, new CategoriaService(db));
    }

    [Fact]
    public async Task CrearAsync_CategoriaValida_Exitoso()
    {
        var (_, svc) = Setup();
        var c = new Categoria { Nombre = "Categoría Test Única XYZ" };
        var result = await svc.CrearAsync(c);
        Assert.NotEqual(0, result.Id);
    }

    [Fact]
    public async Task CrearAsync_NombreDuplicado_LanzaExcepcion()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(new Categoria { Nombre = "Duplicada" });
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.CrearAsync(new Categoria { Nombre = "Duplicada" }));
    }

    [Fact]
    public async Task ObtenerTodasAsync_SinFiltro_RetornaTodas()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(new Categoria { Nombre = "Test" });
        var result = await svc.ObtenerTodasAsync();
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task ObtenerTodasAsync_SoloActivas_Filtra()
    {
        var (_, svc) = Setup();
        var c = await svc.CrearAsync(new Categoria { Nombre = "Inactiva" });
        await svc.CambiarEstadoAsync(c.Id, false);
        var activas = await svc.ObtenerTodasAsync(soloActivas: true);
        Assert.DoesNotContain(activas, x => x.Id == c.Id);
    }

    [Fact]
    public async Task ObtenerPorIdAsync_Existe_Retorna()
    {
        var (_, svc) = Setup();
        var c = await svc.CrearAsync(new Categoria { Nombre = "Buscar" });
        Assert.NotNull(await svc.ObtenerPorIdAsync(c.Id));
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
        var c = await svc.CrearAsync(new Categoria { Nombre = "Original" });
        c.Nombre = "Modificada";
        await svc.ActualizarAsync(c);
        var updated = await svc.ObtenerPorIdAsync(c.Id);
        Assert.Equal("Modificada", updated!.Nombre);
    }

    [Fact]
    public async Task ActualizarAsync_NombreDuplicado_LanzaExcepcion()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(new Categoria { Nombre = "Existente" });
        var c2 = await svc.CrearAsync(new Categoria { Nombre = "Otra" });
        c2.Nombre = "Existente";
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.ActualizarAsync(c2));
    }

    [Fact]
    public async Task CambiarEstadoAsync_Desactiva()
    {
        var (_, svc) = Setup();
        var c = await svc.CrearAsync(new Categoria { Nombre = "Activa" });
        await svc.CambiarEstadoAsync(c.Id, false);
        var updated = await svc.ObtenerPorIdAsync(c.Id);
        Assert.False(updated!.Activo);
    }

    [Fact]
    public async Task CambiarEstadoAsync_IdInexistente_Lanza()
    {
        var (_, svc) = Setup();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => svc.CambiarEstadoAsync(9999, false));
    }

    [Fact]
    public async Task NombreExisteAsync_Existe_True()
    {
        var (_, svc) = Setup();
        await svc.CrearAsync(new Categoria { Nombre = "Existe" });
        Assert.True(await svc.NombreExisteAsync("Existe"));
    }

    [Fact]
    public async Task NombreExisteAsync_ExceptoId_False()
    {
        var (_, svc) = Setup();
        var c = await svc.CrearAsync(new Categoria { Nombre = "Self" });
        Assert.False(await svc.NombreExisteAsync("Self", c.Id));
    }

    [Fact]
    public async Task NombreExisteAsync_NoExiste_False()
    {
        var (_, svc) = Setup();
        Assert.False(await svc.NombreExisteAsync("Inexistente"));
    }
}
