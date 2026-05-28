using System.Text.Json;
using FerreteriaMVC.Web.Services.Interfaces;
using FerreteriaMVC.Web.ViewModels.Tienda;

namespace FerreteriaMVC.Web.Services;

public class CarritoService : ICarritoService
{
    private const string CarritoKey = "Carrito";
    private readonly IHttpContextAccessor _http;
    public CarritoService(IHttpContextAccessor http) => _http = http;
    private ISession Session => _http.HttpContext!.Session;

    private List<CarritoItemViewModel> GetItems()
    {
        var json = Session.GetString(CarritoKey);
        return string.IsNullOrEmpty(json) ? new() : JsonSerializer.Deserialize<List<CarritoItemViewModel>>(json) ?? new();
    }
    private void Save(List<CarritoItemViewModel> items) => Session.SetString(CarritoKey, JsonSerializer.Serialize(items));

    public void AgregarItem(int productoId, string nombre, decimal precio, int cantidad)
    {
        var items = GetItems();
        var ex = items.FirstOrDefault(i => i.ProductoId == productoId);
        if (ex != null) ex.Cantidad += cantidad;
        else items.Add(new() { ProductoId = productoId, NombreProducto = nombre, PrecioUnitario = precio, Cantidad = cantidad });
        Save(items);
    }
    public void EliminarItem(int productoId) { var items = GetItems(); items.RemoveAll(i => i.ProductoId == productoId); Save(items); }
    public void ActualizarCantidad(int productoId, int cantidad) { if (cantidad <= 0) { EliminarItem(productoId); return; } var items = GetItems(); var item = items.FirstOrDefault(i => i.ProductoId == productoId); if (item != null) { item.Cantidad = cantidad; Save(items); } }
    public void Limpiar() => Session.Remove(CarritoKey);
    public CarritoViewModel ObtenerCarrito() => new() { Items = GetItems() };
    public int ObtenerCantidadItems() => GetItems().Sum(i => i.Cantidad);
}
