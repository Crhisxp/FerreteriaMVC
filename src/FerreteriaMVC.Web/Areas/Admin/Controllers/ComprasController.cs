using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using FerreteriaMVC.Web.Models;
using FerreteriaMVC.Web.Services.Interfaces;

namespace FerreteriaMVC.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Vendedor")]
public class ComprasController : Controller
{
    private readonly ICompraService _compraService;
    private readonly IProveedorService _proveedorService;
    private readonly IProductoService _productoService;

    public ComprasController(ICompraService compraService, IProveedorService proveedorService, IProductoService productoService)
    {
        _compraService = compraService;
        _proveedorService = proveedorService;
        _productoService = productoService;
    }

    public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta, int? proveedorId)
    {
        ViewData["Title"] = "Compras";
        ViewBag.Proveedores = new SelectList(await _proveedorService.ObtenerTodosAsync(true), "Id", "Nombre", proveedorId);
        ViewBag.Desde = desde;
        ViewBag.Hasta = hasta;
        return View(await _compraService.ObtenerTodasAsync(desde, hasta, proveedorId));
    }

    public async Task<IActionResult> Crear()
    {
        ViewData["Title"] = "Nueva Compra";
        ViewBag.Proveedores = new SelectList(await _proveedorService.ObtenerTodosAsync(true), "Id", "Nombre");
        ViewBag.Productos = await _productoService.ObtenerTodosAsync(soloActivos: true);
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(int proveedorId, string? observaciones, int[] productoIds, int[] cantidades, decimal[] precios)
    {
        try
        {
            var detalles = new List<DetalleCompra>();
            for (int i = 0; i < productoIds.Length; i++)
            {
                if (cantidades[i] > 0)
                    detalles.Add(new DetalleCompra { ProductoId = productoIds[i], Cantidad = cantidades[i], PrecioUnitario = precios[i] });
            }

            var compra = new Compra { ProveedorId = proveedorId, Observaciones = observaciones, Detalles = detalles };
            await _compraService.RegistrarAsync(compra);
            TempData["Success"] = $"Compra registrada. Total: ${compra.Total:N2}. Stock actualizado.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Crear));
        }
    }

    public async Task<IActionResult> Detalle(int id)
    {
        ViewData["Title"] = "Detalle de Compra";
        var compra = await _compraService.ObtenerPorIdAsync(id);
        return compra == null ? NotFound() : View(compra);
    }
}
