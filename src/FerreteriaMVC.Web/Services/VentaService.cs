using Microsoft.EntityFrameworkCore;
using FerreteriaMVC.Web.Data;
using FerreteriaMVC.Web.Models;
using FerreteriaMVC.Web.Services.Interfaces;

namespace FerreteriaMVC.Web.Services;

/// <summary>
/// Servicio de ventas. Valida stock, descuenta y genera comprobante (RN1, RN3).
/// </summary>
public class VentaService : IVentaService
{
    private readonly AppDbContext _db;
    private const decimal TasaImpuesto = 0.12m; // 12% IVA

    public VentaService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Venta>> ObtenerTodasAsync(
        DateTime? desde = null, DateTime? hasta = null, string? usuarioId = null)
    {
        var query = _db.Ventas
            .Include(v => v.Usuario)
            .Include(v => v.Detalles).ThenInclude(d => d.Producto)
            .AsQueryable();

        if (desde.HasValue) query = query.Where(v => v.Fecha >= desde.Value);
        if (hasta.HasValue) query = query.Where(v => v.Fecha <= hasta.Value);
        if (!string.IsNullOrEmpty(usuarioId)) query = query.Where(v => v.UsuarioId == usuarioId);

        return await query.OrderByDescending(v => v.Fecha).ToListAsync();
    }

    public async Task<Venta?> ObtenerPorIdAsync(int id)
        => await _db.Ventas
            .Include(v => v.Usuario)
            .Include(v => v.Detalles).ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(v => v.Id == id);

    public async Task<Venta> RegistrarAsync(Venta venta)
    {
        if (venta.Detalles == null || !venta.Detalles.Any())
            throw new InvalidOperationException("La venta debe tener al menos un detalle.");

        using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            // Validar stock y descontar (RN1, RN3)
            foreach (var detalle in venta.Detalles)
            {
                var producto = await _db.Productos.FindAsync(detalle.ProductoId)
                    ?? throw new KeyNotFoundException($"Producto con Id {detalle.ProductoId} no encontrado.");

                if (producto.Stock < detalle.Cantidad)
                    throw new InvalidOperationException(
                        $"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}, Solicitado: {detalle.Cantidad}");

                producto.Stock -= detalle.Cantidad; // RN3: descontar
            }

            // Calcular totales
            venta.Subtotal = venta.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
            venta.Impuesto = venta.Subtotal * TasaImpuesto;
            venta.Total = venta.Subtotal + venta.Impuesto;
            venta.Fecha = DateTime.UtcNow;
            venta.NumeroComprobante = await GenerarNumeroComprobanteAsync(venta.TipoComprobante);

            _db.Ventas.Add(venta);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return venta;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<decimal> ObtenerVentasHoyAsync()
    {
        var hoy = DateTime.UtcNow.Date;
        return await _db.Ventas
            .Where(v => v.Fecha.Date == hoy)
            .SumAsync(v => v.Total);
    }

    public async Task<string> GenerarNumeroComprobanteAsync(string tipo)
    {
        var prefijo = tipo == "Factura" ? "F" : "B";
        var count = await _db.Ventas.CountAsync(v => v.TipoComprobante == tipo) + 1;
        return $"{prefijo}-{count:D8}";
    }
}
