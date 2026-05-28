using Microsoft.EntityFrameworkCore;
using FerreteriaMVC.Web.Data;
using FerreteriaMVC.Web.Models;
using FerreteriaMVC.Web.Services.Interfaces;

namespace FerreteriaMVC.Web.Services;

public class ProveedorService : IProveedorService
{
    private readonly AppDbContext _db;

    public ProveedorService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Proveedor>> ObtenerTodosAsync(bool soloActivos = false)
    {
        var query = _db.Proveedores.AsQueryable();
        if (soloActivos) query = query.Where(p => p.Activo);
        return await query.OrderBy(p => p.Nombre).ToListAsync();
    }

    public async Task<Proveedor?> ObtenerPorIdAsync(int id)
        => await _db.Proveedores.FindAsync(id);

    public async Task<Proveedor> CrearAsync(Proveedor proveedor)
    {
        if (!string.IsNullOrEmpty(proveedor.RUC) && await RucExisteAsync(proveedor.RUC))
            throw new InvalidOperationException($"Ya existe un proveedor con el RUC '{proveedor.RUC}'.");

        _db.Proveedores.Add(proveedor);
        await _db.SaveChangesAsync();
        return proveedor;
    }

    public async Task ActualizarAsync(Proveedor proveedor)
    {
        if (!string.IsNullOrEmpty(proveedor.RUC) && await RucExisteAsync(proveedor.RUC, proveedor.Id))
            throw new InvalidOperationException($"Ya existe otro proveedor con el RUC '{proveedor.RUC}'.");

        _db.Proveedores.Update(proveedor);
        await _db.SaveChangesAsync();
    }

    public async Task CambiarEstadoAsync(int id, bool activo)
    {
        var proveedor = await _db.Proveedores.FindAsync(id)
            ?? throw new KeyNotFoundException($"Proveedor con Id {id} no encontrado.");
        proveedor.Activo = activo;
        await _db.SaveChangesAsync();
    }

    public async Task<bool> RucExisteAsync(string ruc, int? exceptoId = null)
    {
        var query = _db.Proveedores.Where(p => p.RUC == ruc);
        if (exceptoId.HasValue) query = query.Where(p => p.Id != exceptoId.Value);
        return await query.AnyAsync();
    }
}
