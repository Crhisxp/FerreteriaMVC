using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using FerreteriaMVC.Web.Models;
using FerreteriaMVC.Web.Services.Interfaces;
using FerreteriaMVC.Web.Validators;

namespace FerreteriaMVC.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Vendedor,Almacenero")]
public class ProductosController : Controller
{
    private readonly IProductoService _service;
    private readonly ICategoriaService _categoriaService;
    private readonly IWebHostEnvironment _env;

    public ProductosController(IProductoService service, ICategoriaService categoriaService, IWebHostEnvironment env)
    {
        _service = service;
        _categoriaService = categoriaService;
        _env = env;
    }

    public async Task<IActionResult> Index(string? busqueda, int? categoriaId, bool? soloActivos, bool? soloStockBajo)
    {
        ViewData["Title"] = "Productos";
        ViewBag.Categorias = new SelectList(await _categoriaService.ObtenerTodasAsync(true), "Id", "Nombre", categoriaId);
        ViewBag.Busqueda = busqueda;
        ViewBag.CategoriaId = categoriaId;
        ViewBag.SoloActivos = soloActivos;
        ViewBag.SoloStockBajo = soloStockBajo;
        return View(await _service.ObtenerTodosAsync(busqueda, categoriaId, soloActivos, soloStockBajo));
    }

    public async Task<IActionResult> Crear()
    {
        ViewData["Title"] = "Nuevo Producto";
        ViewBag.Categorias = new SelectList(await _categoriaService.ObtenerTodasAsync(true), "Id", "Nombre");
        return View(new Producto());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Producto producto, IFormFile? imagen)
    {
        if (!ImageValidator.IsValid(imagen, out var imgError))
            ModelState.AddModelError("imagen", imgError);

        if (!ModelState.IsValid)
        {
            ViewBag.Categorias = new SelectList(await _categoriaService.ObtenerTodasAsync(true), "Id", "Nombre");
            return View(producto);
        }

        try
        {
            if (imagen != null) producto.ImagenUrl = await ImageValidator.SaveAsync(imagen, _env);
            await _service.CrearAsync(producto);
            TempData["Success"] = "Producto creado exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            ViewBag.Categorias = new SelectList(await _categoriaService.ObtenerTodasAsync(true), "Id", "Nombre");
            return View(producto);
        }
    }

    public async Task<IActionResult> Editar(int id)
    {
        ViewData["Title"] = "Editar Producto";
        var producto = await _service.ObtenerPorIdAsync(id);
        if (producto == null) return NotFound();
        ViewBag.Categorias = new SelectList(await _categoriaService.ObtenerTodasAsync(true), "Id", "Nombre", producto.CategoriaId);
        return View(producto);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Producto producto, IFormFile? imagen)
    {
        if (!ImageValidator.IsValid(imagen, out var imgError))
            ModelState.AddModelError("imagen", imgError);

        if (!ModelState.IsValid)
        {
            ViewBag.Categorias = new SelectList(await _categoriaService.ObtenerTodasAsync(true), "Id", "Nombre");
            return View(producto);
        }

        try
        {
            if (imagen != null)
            {
                ImageValidator.Delete(producto.ImagenUrl, _env);
                producto.ImagenUrl = await ImageValidator.SaveAsync(imagen, _env);
            }
            await _service.ActualizarAsync(producto);
            TempData["Success"] = "Producto actualizado.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            ViewBag.Categorias = new SelectList(await _categoriaService.ObtenerTodasAsync(true), "Id", "Nombre");
            return View(producto);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, bool activo)
    {
        await _service.CambiarEstadoAsync(id, activo);
        TempData["Success"] = activo ? "Producto activado." : "Producto desactivado.";
        return RedirectToAction(nameof(Index));
    }
}
