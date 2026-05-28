using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FerreteriaMVC.Web.Models;
using FerreteriaMVC.Web.Services.Interfaces;
using System.Security.Claims;

namespace FerreteriaMVC.Web.Controllers;

[Authorize]
public class PedidoController : Controller
{
    private readonly IPedidoService _pedidoService;
    private readonly ICarritoService _carritoService;
    private readonly IProductoService _productoService;

    public PedidoController(IPedidoService pedidoService, ICarritoService carritoService, IProductoService productoService)
    {
        _pedidoService = pedidoService;
        _carritoService = carritoService;
        _productoService = productoService;
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear()
    {
        var carrito = _carritoService.ObtenerCarrito();
        if (!carrito.Items.Any())
        {
            TempData["Error"] = "El carrito está vacío.";
            return RedirectToAction("Index", "Carrito");
        }

        try
        {
            var detalles = new List<DetallePedido>();
            foreach (var item in carrito.Items)
            {
                var producto = await _productoService.ObtenerPorIdAsync(item.ProductoId);
                if (producto == null || producto.Stock < item.Cantidad)
                {
                    TempData["Error"] = $"Stock insuficiente para '{item.NombreProducto}'.";
                    return RedirectToAction("Index", "Carrito");
                }
                detalles.Add(new DetallePedido
                {
                    ProductoId = item.ProductoId,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = item.PrecioUnitario
                });
            }

            var pedido = new Pedido
            {
                ClienteId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
                Detalles = detalles
            };

            await _pedidoService.CrearAsync(pedido);
            _carritoService.Limpiar();
            TempData["Success"] = $"Pedido #{pedido.Id} creado exitosamente.";
            return RedirectToAction(nameof(MisPedidos));
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Index", "Carrito");
        }
    }

    public async Task<IActionResult> MisPedidos()
    {
        ViewData["Title"] = "Mis Pedidos";
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        return View(await _pedidoService.ObtenerPorClienteAsync(userId));
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var pedido = await _pedidoService.ObtenerPorIdAsync(id);
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (pedido == null || (pedido.ClienteId != userId && !User.IsInRole("Admin")))
            return NotFound();
        ViewData["Title"] = $"Pedido #{pedido.Id}";
        return View(pedido);
    }
}
