using FerreteriaMVC.Web.Models;

namespace FerreteriaMVC.Web.Services.Interfaces;

public interface ICompraService
{
    Task<IEnumerable<Compra>> ObtenerTodasAsync(DateTime? desde = null, DateTime? hasta = null, int? proveedorId = null);
    Task<Compra?> ObtenerPorIdAsync(int id);
    /// <summary>Registra compra y actualiza stock de productos (transacción atómica).</summary>
    Task<Compra> RegistrarAsync(Compra compra);
}
