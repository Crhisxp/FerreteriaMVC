using Microsoft.EntityFrameworkCore;
using FerreteriaMVC.Web.Data;
using FerreteriaMVC.Web.Models;
using FerreteriaMVC.Web.Services.Interfaces;

namespace FerreteriaMVC.Web.Services;

public class ProductoService : IProductoService
{
    private readonly AppDbContext _db;

    public ProductoService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Producto>> ObtenerTodosAsync(
        string? busqueda = null, int? categoriaId = null, bool? soloActivos = null, bool? soloStockBajo = null)
    {
        var query = _db.Productos.Include(p => p.Categoria).AsQueryable();

        if (!string.IsNullOrWhiteSpace(busqueda))
            query = query.Where(p => p.Nombre.Contains(busqueda) || p.Codigo.Contains(busqueda));

        if (categoriaId.HasValue)
            query = query.Where(p => p.CategoriaId == categoriaId.Value);

        if (soloActivos.HasValue)
            query = query.Where(p => p.Activo == soloActivos.Value);

        if (soloStockBajo == true)
            query = query.Where(p => p.Stock <= p.StockMinimo);

        return await query.OrderBy(p => p.Nombre).ToListAsync();
    }

    public async Task<Producto?> ObtenerPorIdAsync(int id)
        => await _db.Productos.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Producto> CrearAsync(Producto producto)
    {
        if (await CodigoExisteAsync(producto.Codigo))
            throw new InvalidOperationException($"Ya existe un producto con el código '{producto.Codigo}'.");

        if (producto.PrecioVenta <= producto.PrecioCompra)
            throw new InvalidOperationException("El precio de venta debe ser mayor al precio de compra.");

        producto.CreatedAt = DateTime.UtcNow;
        _db.Productos.Add(producto);
        await _db.SaveChangesAsync();
        return producto;
    }

    public async Task ActualizarAsync(Producto producto)
    {
        if (await CodigoExisteAsync(producto.Codigo, producto.Id))
            throw new InvalidOperationException($"Ya existe otro producto con el código '{producto.Codigo}'.");

        if (producto.PrecioVenta <= producto.PrecioCompra)
            throw new InvalidOperationException("El precio de venta debe ser mayor al precio de compra.");

        _db.Productos.Update(producto);
        await _db.SaveChangesAsync();
    }

    public async Task CambiarEstadoAsync(int id, bool activo)
    {
        var producto = await _db.Productos.FindAsync(id)
            ?? throw new KeyNotFoundException($"Producto con Id {id} no encontrado.");
        producto.Activo = activo;
        await _db.SaveChangesAsync();
    }

    public async Task<bool> CodigoExisteAsync(string codigo, int? exceptoId = null)
    {
        var query = _db.Productos.Where(p => p.Codigo == codigo);
        if (exceptoId.HasValue) query = query.Where(p => p.Id != exceptoId.Value);
        return await query.AnyAsync();
    }

    public async Task<int> ContarProductosAsync()
        => await _db.Productos.CountAsync(p => p.Activo);

    public async Task<int> ContarStockBajoAsync()
        => await _db.Productos.CountAsync(p => p.Activo && p.Stock <= p.StockMinimo);

    public async Task<IEnumerable<Producto>> ObtenerActivosParaCatalogoAsync(
        string? busqueda = null, int? categoriaId = null, decimal? precioMin = null, decimal? precioMax = null)
    {
        var query = _db.Productos.Include(p => p.Categoria)
            .Where(p => p.Activo && p.Stock > 0);

        if (!string.IsNullOrWhiteSpace(busqueda))
            query = query.Where(p => p.Nombre.Contains(busqueda) || p.Descripcion!.Contains(busqueda));

        if (categoriaId.HasValue)
            query = query.Where(p => p.CategoriaId == categoriaId.Value);

        if (precioMin.HasValue)
            query = query.Where(p => p.PrecioVenta >= precioMin.Value);

        if (precioMax.HasValue)
            query = query.Where(p => p.PrecioVenta <= precioMax.Value);

        return await query.OrderBy(p => p.Nombre).ToListAsync();
    }
}
