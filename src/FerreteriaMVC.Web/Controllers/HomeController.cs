using Microsoft.AspNetCore.Mvc;
using FerreteriaMVC.Web.Services.Interfaces;

namespace FerreteriaMVC.Web.Controllers;

public class HomeController : Controller
{
    private readonly IProductoService _productoService;
    private readonly ICategoriaService _categoriaService;

    public HomeController(IProductoService productoService, ICategoriaService categoriaService)
    {
        _productoService = productoService;
        _categoriaService = categoriaService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Inicio";
        var productos = await _productoService.ObtenerActivosParaCatalogoAsync();
        ViewBag.Categorias = await _categoriaService.ObtenerTodasAsync(soloActivas: true);
        return View(productos.Take(8)); // Top 8 para la landing
    }

    public IActionResult Error()
    {
        ViewData["Title"] = "Error";
        return View();
    }
}
