using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using FerreteriaMVC.Web.Models;
using FerreteriaMVC.Web.Services.Interfaces;
using System.Security.Claims;

namespace FerreteriaMVC.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Vendedor")]
public class VentasController : Controller
{
    private readonly IVentaService _ventaService;
    private readonly IProductoService _productoService;

    public VentasController(IVentaService ventaService, IProductoService productoService)
    {
        _ventaService = ventaService;
        _productoService = productoService;
    }

    public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta)
    {
        ViewData["Title"] = "Ventas";
        ViewBag.Desde = desde;
        ViewBag.Hasta = hasta;
        return View(await _ventaService.ObtenerTodasAsync(desde, hasta));
    }

    public async Task<IActionResult> Crear()
    {
        ViewData["Title"] = "Nueva Venta";
        ViewBag.Productos = await _productoService.ObtenerTodosAsync(soloActivos: true);
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(string tipoComprobante, int[] productoIds, int[] cantidades, decimal[] precios)
    {
        try
        {
            var detalles = new List<DetalleVenta>();
            for (int i = 0; i < productoIds.Length; i++)
            {
                if (cantidades[i] > 0)
                    detalles.Add(new DetalleVenta { ProductoId = productoIds[i], Cantidad = cantidades[i], PrecioUnitario = precios[i] });
            }

            var venta = new Venta
            {
                UsuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
                TipoComprobante = tipoComprobante ?? "Boleta",
                Detalles = detalles
            };
            await _ventaService.RegistrarAsync(venta);
            TempData["Success"] = $"Venta registrada. {venta.NumeroComprobante} - Total: ${venta.Total:N2}";
            return RedirectToAction(nameof(Detalle), new { id = venta.Id });
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Crear));
        }
    }

    public async Task<IActionResult> Detalle(int id)
    {
        ViewData["Title"] = "Detalle de Venta";
        var venta = await _ventaService.ObtenerPorIdAsync(id);
        return venta == null ? NotFound() : View(venta);
    }
}
