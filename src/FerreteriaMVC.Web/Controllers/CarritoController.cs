using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FerreteriaMVC.Web.Services.Interfaces;

namespace FerreteriaMVC.Web.Controllers;

[Authorize]
public class CarritoController : Controller
{
    private readonly ICarritoService _carritoService;
    private readonly IProductoService _productoService;

    public CarritoController(ICarritoService carritoService, IProductoService productoService)
    {
        _carritoService = carritoService;
        _productoService = productoService;
    }

    public IActionResult Index()
    {
        ViewData["Title"] = "Mi Carrito";
        return View(_carritoService.ObtenerCarrito());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Agregar(int productoId, int cantidad = 1)
    {
        var producto = await _productoService.ObtenerPorIdAsync(productoId);
        if (producto == null || !producto.Activo)
        {
            TempData["Error"] = "Producto no disponible.";
            return RedirectToAction("Index", "Catalogo");
        }
        if (producto.Stock < cantidad)
        {
            TempData["Error"] = $"Stock insuficiente. Disponible: {producto.Stock}";
            return RedirectToAction("Detalle", "Catalogo", new { id = productoId });
        }
        _carritoService.AgregarItem(productoId, producto.Nombre, producto.PrecioVenta, cantidad);
        TempData["Success"] = $"'{producto.Nombre}' agregado al carrito.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Eliminar(int productoId)
    {
        _carritoService.EliminarItem(productoId);
        TempData["Success"] = "Producto eliminado del carrito.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Actualizar(int productoId, int cantidad)
    {
        _carritoService.ActualizarCantidad(productoId, cantidad);
        return RedirectToAction(nameof(Index));
    }
}
