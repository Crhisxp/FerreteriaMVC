using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FerreteriaMVC.Web.Services.Interfaces;

namespace FerreteriaMVC.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ReportesController : Controller
{
    private readonly IReporteService _service;
    public ReportesController(IReporteService service) => _service = service;

    public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta)
    {
        ViewData["Title"] = "Reportes";
        desde ??= new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        hasta ??= DateTime.UtcNow;
        ViewBag.Desde = desde;
        ViewBag.Hasta = hasta;
        ViewBag.VentasRango = await _service.ObtenerVentasPorRangoAsync(desde.Value, hasta.Value);
        ViewBag.MasVendidos = await _service.ObtenerMasVendidosAsync(10);
        ViewBag.ValorInventario = await _service.ObtenerValorInventarioAsync();
        ViewBag.GastoMensual = await _service.ObtenerGastoComprasMensualAsync(DateTime.UtcNow.Year, DateTime.UtcNow.Month);
        return View();
    }
}
