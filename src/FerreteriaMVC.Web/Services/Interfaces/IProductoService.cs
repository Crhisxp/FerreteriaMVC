using FerreteriaMVC.Web.Models;

namespace FerreteriaMVC.Web.Services.Interfaces;

public interface IProductoService
{
    Task<IEnumerable<Producto>> ObtenerTodosAsync(string? busqueda = null, int? categoriaId = null, bool? soloActivos = null, bool? soloStockBajo = null);
    Task<Producto?> ObtenerPorIdAsync(int id);
    Task<Producto> CrearAsync(Producto producto);
    Task ActualizarAsync(Producto producto);
    Task CambiarEstadoAsync(int id, bool activo);
    Task<bool> CodigoExisteAsync(string codigo, int? exceptoId = null);
    Task<int> ContarProductosAsync();
    Task<int> ContarStockBajoAsync();
    Task<IEnumerable<Producto>> ObtenerActivosParaCatalogoAsync(string? busqueda = null, int? categoriaId = null, decimal? precioMin = null, decimal? precioMax = null);
}
