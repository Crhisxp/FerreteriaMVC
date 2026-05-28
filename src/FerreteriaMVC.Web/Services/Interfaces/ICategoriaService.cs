using FerreteriaMVC.Web.Models;

namespace FerreteriaMVC.Web.Services.Interfaces;

public interface ICategoriaService
{
    Task<IEnumerable<Categoria>> ObtenerTodasAsync(bool soloActivas = false);
    Task<Categoria?> ObtenerPorIdAsync(int id);
    Task<Categoria> CrearAsync(Categoria categoria);
    Task ActualizarAsync(Categoria categoria);
    Task CambiarEstadoAsync(int id, bool activo);
    Task<bool> NombreExisteAsync(string nombre, int? exceptoId = null);
}
