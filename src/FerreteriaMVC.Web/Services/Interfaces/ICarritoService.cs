using FerreteriaMVC.Web.ViewModels.Tienda;

namespace FerreteriaMVC.Web.Services.Interfaces;

public interface ICarritoService
{
    void AgregarItem(int productoId, string nombre, decimal precio, int cantidad);
    void EliminarItem(int productoId);
    void ActualizarCantidad(int productoId, int cantidad);
    void Limpiar();
    CarritoViewModel ObtenerCarrito();
    int ObtenerCantidadItems();
}
