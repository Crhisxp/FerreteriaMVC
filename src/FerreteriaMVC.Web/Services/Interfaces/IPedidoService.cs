using FerreteriaMVC.Web.Models;

namespace FerreteriaMVC.Web.Services.Interfaces;

public interface IPedidoService
{
    Task<IEnumerable<Pedido>> ObtenerTodosAsync(string? estado = null);
    Task<IEnumerable<Pedido>> ObtenerPorClienteAsync(string clienteId);
    Task<Pedido?> ObtenerPorIdAsync(int id);
    /// <summary>Crea pedido en estado Pendiente.</summary>
    Task<Pedido> CrearAsync(Pedido pedido);
    /// <summary>Cambia estado con validación de transición. Descuenta stock al confirmar, devuelve al cancelar.</summary>
    Task CambiarEstadoAsync(int id, string nuevoEstado);
    Task<int> ContarPendientesAsync();
}
