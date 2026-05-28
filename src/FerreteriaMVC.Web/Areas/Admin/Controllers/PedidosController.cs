using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FerreteriaMVC.Web.Services.Interfaces;

namespace FerreteriaMVC.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class PedidosController : Controller
{
    private readonly IPedidoService _service;
    public PedidosController(IPedidoService service) => _service = service;

    public async Task<IActionResult> Index(string? estado)
    {
        ViewData["Title"] = "Pedidos";
        ViewBag.EstadoFiltro = estado;
        return View(await _service.ObtenerTodosAsync(estado));
    }

    public async Task<IActionResult> Detalle(int id)
    {
        ViewData["Title"] = "Detalle de Pedido";
        var pedido = await _service.ObtenerPorIdAsync(id);
        return pedido == null ? NotFound() : View(pedido);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, string nuevoEstado)
    {
        try
        {
            await _service.CambiarEstadoAsync(id, nuevoEstado);
            TempData["Success"] = $"Pedido #{id} cambiado a '{nuevoEstado}'.";
        }
        catch (Exception ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
