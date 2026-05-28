using Microsoft.EntityFrameworkCore;
using FerreteriaMVC.Web.Data;
using FerreteriaMVC.Web.Models;
using FerreteriaMVC.Web.Services.Interfaces;

namespace FerreteriaMVC.Web.Services;

/// <summary>
/// Servicio de pedidos. Maneja transiciones de estado y stock (RN4, RN5).
/// </summary>
public class PedidoService : IPedidoService
{
    private readonly AppDbContext _db;

    public PedidoService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Pedido>> ObtenerTodosAsync(string? estado = null)
    {
        var query = _db.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Detalles).ThenInclude(d => d.Producto)
            .AsQueryable();

        if (!string.IsNullOrEmpty(estado))
            query = query.Where(p => p.Estado == estado);

        return await query.OrderByDescending(p => p.Fecha).ToListAsync();
    }

    public async Task<IEnumerable<Pedido>> ObtenerPorClienteAsync(string clienteId)
        => await _db.Pedidos
            .Include(p => p.Detalles).ThenInclude(d => d.Producto)
            .Where(p => p.ClienteId == clienteId)
            .OrderByDescending(p => p.Fecha)
            .ToListAsync();

    public async Task<Pedido?> ObtenerPorIdAsync(int id)
        => await _db.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Detalles).ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Pedido> CrearAsync(Pedido pedido)
    {
        if (pedido.Detalles == null || !pedido.Detalles.Any())
            throw new InvalidOperationException("El pedido debe tener al menos un producto.");

        pedido.Estado = EstadoPedido.Pendiente;
        pedido.Fecha = DateTime.UtcNow;
        pedido.Total = pedido.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);

        _db.Pedidos.Add(pedido);
        await _db.SaveChangesAsync();
        return pedido;
    }

    public async Task CambiarEstadoAsync(int id, string nuevoEstado)
    {
        var pedido = await _db.Pedidos
            .Include(p => p.Detalles)
            .FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new KeyNotFoundException($"Pedido con Id {id} no encontrado.");

        if (!EstadoPedido.TransicionValida(pedido.Estado, nuevoEstado))
            throw new InvalidOperationException(
                $"No se puede cambiar de '{pedido.Estado}' a '{nuevoEstado}'.");

        using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            // RN4: Confirmar pedido → descontar stock
            if (nuevoEstado == EstadoPedido.Confirmado)
            {
                foreach (var detalle in pedido.Detalles)
                {
                    var producto = await _db.Productos.FindAsync(detalle.ProductoId)
                        ?? throw new KeyNotFoundException($"Producto con Id {detalle.ProductoId} no encontrado.");

                    if (producto.Stock < detalle.Cantidad)
                        throw new InvalidOperationException(
                            $"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}");

                    producto.Stock -= detalle.Cantidad;
                }
            }

            // RN5: Cancelar pedido confirmado → devolver stock
            if (nuevoEstado == EstadoPedido.Cancelado && pedido.Estado == EstadoPedido.Confirmado)
            {
                foreach (var detalle in pedido.Detalles)
                {
                    var producto = await _db.Productos.FindAsync(detalle.ProductoId)
                        ?? throw new KeyNotFoundException($"Producto con Id {detalle.ProductoId} no encontrado.");

                    producto.Stock += detalle.Cantidad;
                }
            }

            // Marcar fecha de entrega si se entrega
            if (nuevoEstado == EstadoPedido.Entregado)
                pedido.FechaEntrega = DateTime.UtcNow;

            pedido.Estado = nuevoEstado;
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<int> ContarPendientesAsync()
        => await _db.Pedidos.CountAsync(p => p.Estado == EstadoPedido.Pendiente);
}
