using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FerreteriaMVC.Web.Services.Interfaces;
using FerreteriaMVC.Web.ViewModels.Admin;

namespace FerreteriaMVC.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Vendedor,Almacenero")]
public class DashboardController : Controller
{
    private readonly IProductoService _productoService;
    private readonly IVentaService _ventaService;
    private readonly IPedidoService _pedidoService;
    private readonly IReporteService _reporteService;

    public DashboardController(
        IProductoService productoService, IVentaService ventaService,
        IPedidoService pedidoService, IReporteService reporteService)
    {
        _productoService = productoService;
        _ventaService = ventaService;
        _pedidoService = pedidoService;
        _reporteService = reporteService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Dashboard";
        var model = new DashboardViewModel
        {
            TotalProductos = await _productoService.ContarProductosAsync(),
            ProductosStockBajo = await _productoService.ContarStockBajoAsync(),
            VentasHoy = await _ventaService.ObtenerVentasHoyAsync(),
            PedidosPendientes = await _pedidoService.ContarPendientesAsync(),
            ValorInventario = await _reporteService.ObtenerValorInventarioAsync(),
            VentasMensuales = await _reporteService.ObtenerVentasMensualesAsync(DateTime.UtcNow.Year),
            MasVendidos = await _reporteService.ObtenerMasVendidosAsync(5)
        };
        return View(model);
    }
}
