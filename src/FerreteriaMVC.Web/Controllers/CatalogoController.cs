using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using FerreteriaMVC.Web.Services.Interfaces;

namespace FerreteriaMVC.Web.Controllers;

public class CatalogoController : Controller
{
    private readonly IProductoService _productoService;
    private readonly ICategoriaService _categoriaService;

    public CatalogoController(IProductoService productoService, ICategoriaService categoriaService)
    {
        _productoService = productoService;
        _categoriaService = categoriaService;
    }

    public async Task<IActionResult> Index(string? busqueda, int? categoriaId, decimal? precioMin, decimal? precioMax)
    {
        ViewData["Title"] = "Catálogo";
        ViewBag.Categorias = await _categoriaService.ObtenerTodasAsync(soloActivas: true);
        ViewBag.Busqueda = busqueda;
        ViewBag.CategoriaId = categoriaId;
        ViewBag.PrecioMin = precioMin;
        ViewBag.PrecioMax = precioMax;
        var productos = await _productoService.ObtenerActivosParaCatalogoAsync(busqueda, categoriaId, precioMin, precioMax);
        return View(productos);
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var producto = await _productoService.ObtenerPorIdAsync(id);
        if (producto == null || !producto.Activo) return NotFound();
        ViewData["Title"] = producto.Nombre;
        return View(producto);
    }
}
