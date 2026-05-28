using Microsoft.EntityFrameworkCore;
using FerreteriaMVC.Web.Data;
using FerreteriaMVC.Web.Services.Interfaces;

namespace FerreteriaMVC.Web.Services;

public class ReporteService : IReporteService
{
    private readonly AppDbContext _db;
    public ReporteService(AppDbContext db) => _db = db;

    public async Task<decimal> ObtenerVentasPorRangoAsync(DateTime desde, DateTime hasta)
        => await _db.Ventas.Where(v => v.Fecha >= desde && v.Fecha <= hasta).SumAsync(v => v.Total);

    public async Task<IEnumerable<(string Producto, int Cantidad)>> ObtenerMasVendidosAsync(int top = 10)
    {
        var result = await _db.DetallesVenta
            .Include(d => d.Producto)
            .GroupBy(d => d.Producto!.Nombre)
            .Select(g => new { Producto = g.Key, Cantidad = g.Sum(d => d.Cantidad) })
            .OrderByDescending(x => x.Cantidad)
            .Take(top)
            .ToListAsync();
        return result.Select(r => (r.Producto, r.Cantidad));
    }

    public async Task<decimal> ObtenerValorInventarioAsync()
        => await _db.Productos.Where(p => p.Activo).SumAsync(p => p.Stock * p.PrecioVenta);

    public async Task<IEnumerable<(string Mes, decimal Total)>> ObtenerVentasMensualesAsync(int year)
    {
        var result = await _db.Ventas
            .Where(v => v.Fecha.Year == year)
            .GroupBy(v => v.Fecha.Month)
            .Select(g => new { Mes = g.Key, Total = g.Sum(v => v.Total) })
            .OrderBy(x => x.Mes)
            .ToListAsync();

        var meses = new[] { "", "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
        return result.Select(r => (meses[r.Mes], r.Total));
    }

    public async Task<decimal> ObtenerGastoComprasMensualAsync(int year, int month)
        => await _db.Compras.Where(c => c.Fecha.Year == year && c.Fecha.Month == month).SumAsync(c => c.Total);
}
