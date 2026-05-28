using Microsoft.EntityFrameworkCore;
using FerreteriaMVC.Web.Data;
using FerreteriaMVC.Web.Models;
using FerreteriaMVC.Web.Services.Interfaces;

namespace FerreteriaMVC.Web.Services;

public class CategoriaService : ICategoriaService
{
    private readonly AppDbContext _db;

    public CategoriaService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Categoria>> ObtenerTodasAsync(bool soloActivas = false)
    {
        var query = _db.Categorias.AsQueryable();
        if (soloActivas) query = query.Where(c => c.Activo);
        return await query.OrderBy(c => c.Nombre).ToListAsync();
    }

    public async Task<Categoria?> ObtenerPorIdAsync(int id)
        => await _db.Categorias.FindAsync(id);

    public async Task<Categoria> CrearAsync(Categoria categoria)
    {
        if (await NombreExisteAsync(categoria.Nombre))
            throw new InvalidOperationException($"Ya existe una categoría con el nombre '{categoria.Nombre}'.");

        _db.Categorias.Add(categoria);
        await _db.SaveChangesAsync();
        return categoria;
    }

    public async Task ActualizarAsync(Categoria categoria)
    {
        if (await NombreExisteAsync(categoria.Nombre, categoria.Id))
            throw new InvalidOperationException($"Ya existe otra categoría con el nombre '{categoria.Nombre}'.");

        _db.Categorias.Update(categoria);
        await _db.SaveChangesAsync();
    }

    public async Task CambiarEstadoAsync(int id, bool activo)
    {
        var cat = await _db.Categorias.FindAsync(id)
            ?? throw new KeyNotFoundException($"Categoría con Id {id} no encontrada.");
        cat.Activo = activo;
        await _db.SaveChangesAsync();
    }

    public async Task<bool> NombreExisteAsync(string nombre, int? exceptoId = null)
    {
        var query = _db.Categorias.Where(c => c.Nombre == nombre);
        if (exceptoId.HasValue) query = query.Where(c => c.Id != exceptoId.Value);
        return await query.AnyAsync();
    }
}
