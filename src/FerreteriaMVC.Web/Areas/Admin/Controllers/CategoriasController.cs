using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FerreteriaMVC.Web.Models;
using FerreteriaMVC.Web.Services.Interfaces;

namespace FerreteriaMVC.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Vendedor,Almacenero")]
public class CategoriasController : Controller
{
    private readonly ICategoriaService _service;
    public CategoriasController(ICategoriaService service) => _service = service;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Categorías";
        return View(await _service.ObtenerTodasAsync());
    }

    public IActionResult Crear()
    {
        ViewData["Title"] = "Nueva Categoría";
        return View(new Categoria());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Categoria categoria)
    {
        if (!ModelState.IsValid) return View(categoria);
        try
        {
            await _service.CrearAsync(categoria);
            TempData["Success"] = "Categoría creada exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(categoria);
        }
    }

    public async Task<IActionResult> Editar(int id)
    {
        ViewData["Title"] = "Editar Categoría";
        var cat = await _service.ObtenerPorIdAsync(id);
        if (cat == null) return NotFound();
        return View(cat);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Categoria categoria)
    {
        if (!ModelState.IsValid) return View(categoria);
        try
        {
            await _service.ActualizarAsync(categoria);
            TempData["Success"] = "Categoría actualizada.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(categoria);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, bool activo)
    {
        await _service.CambiarEstadoAsync(id, activo);
        TempData["Success"] = activo ? "Categoría activada." : "Categoría desactivada.";
        return RedirectToAction(nameof(Index));
    }
}
