using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FerreteriaMVC.Web.Models;
using FerreteriaMVC.Web.Services.Interfaces;

namespace FerreteriaMVC.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Vendedor,Almacenero")]
public class ProveedoresController : Controller
{
    private readonly IProveedorService _service;
    public ProveedoresController(IProveedorService service) => _service = service;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Proveedores";
        return View(await _service.ObtenerTodosAsync());
    }

    public IActionResult Crear()
    {
        ViewData["Title"] = "Nuevo Proveedor";
        return View(new Proveedor());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Proveedor proveedor)
    {
        if (!ModelState.IsValid) return View(proveedor);
        try
        {
            await _service.CrearAsync(proveedor);
            TempData["Success"] = "Proveedor registrado.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); return View(proveedor); }
    }

    public async Task<IActionResult> Editar(int id)
    {
        ViewData["Title"] = "Editar Proveedor";
        var p = await _service.ObtenerPorIdAsync(id);
        return p == null ? NotFound() : View(p);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Proveedor proveedor)
    {
        if (!ModelState.IsValid) return View(proveedor);
        try
        {
            await _service.ActualizarAsync(proveedor);
            TempData["Success"] = "Proveedor actualizado.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); return View(proveedor); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, bool activo)
    {
        await _service.CambiarEstadoAsync(id, activo);
        TempData["Success"] = activo ? "Proveedor activado." : "Proveedor desactivado.";
        return RedirectToAction(nameof(Index));
    }
}
