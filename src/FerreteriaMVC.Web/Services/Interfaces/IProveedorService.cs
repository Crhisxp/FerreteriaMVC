using FerreteriaMVC.Web.Models;

namespace FerreteriaMVC.Web.Services.Interfaces;

public interface IProveedorService
{
    Task<IEnumerable<Proveedor>> ObtenerTodosAsync(bool soloActivos = false);
    Task<Proveedor?> ObtenerPorIdAsync(int id);
    Task<Proveedor> CrearAsync(Proveedor proveedor);
    Task ActualizarAsync(Proveedor proveedor);
    Task CambiarEstadoAsync(int id, bool activo);
    Task<bool> RucExisteAsync(string ruc, int? exceptoId = null);
}
