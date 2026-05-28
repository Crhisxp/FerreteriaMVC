using Microsoft.EntityFrameworkCore;
using FerreteriaMVC.Web.Data;
using FerreteriaMVC.Web.Models;
using FerreteriaMVC.Web.Services.Interfaces;

namespace FerreteriaMVC.Web.Services;

/// <summary>
/// Servicio de compras. Registra compras e incrementa stock de forma atómica (RN2).
/// </summary>
public class CompraService : ICompraService
{
    private readonly AppDbContext _db;

    public CompraService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Compra>> ObtenerTodasAsync(
        DateTime? desde = null, DateTime? hasta = null, int? proveedorId = null)
    {
        var query = _db.Compras
            .Include(c => c.Proveedor)
            .Include(c => c.Detalles).ThenInclude(d => d.Producto)
            .AsQueryable();

        if (desde.HasValue) query = query.Where(c => c.Fecha >= desde.Value);
        if (hasta.HasValue) query = query.Where(c => c.Fecha <= hasta.Value);
        if (proveedorId.HasValue) query = query.Where(c => c.ProveedorId == proveedorId.Value);

        return await query.OrderByDescending(c => c.Fecha).ToListAsync();
    }

    public async Task<Compra?> ObtenerPorIdAsync(int id)
        => await _db.Compras
            .Include(c => c.Proveedor)
            .Include(c => c.Detalles).ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Compra> RegistrarAsync(Compra compra)
    {
        if (compra.Detalles == null || !compra.Detalles.Any())
            throw new InvalidOperationException("La compra debe tener al menos un detalle.");

        // Calcular total
        compra.Total = compra.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
        compra.Fecha = DateTime.UtcNow;

        // Transacción atómica: registrar compra + actualizar stock (RN2)
        using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            _db.Compras.Add(compra);
            await _db.SaveChangesAsync();

            // Incrementar stock de cada producto
            foreach (var detalle in compra.Detalles)
            {
                var producto = await _db.Productos.FindAsync(detalle.ProductoId)
                    ?? throw new KeyNotFoundException($"Producto con Id {detalle.ProductoId} no encontrado.");

                producto.Stock += detalle.Cantidad;
                // Actualizar precio de compra si cambió
                producto.PrecioCompra = detalle.PrecioUnitario;
            }

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return compra;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
