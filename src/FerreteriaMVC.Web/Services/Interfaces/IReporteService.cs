namespace FerreteriaMVC.Web.Services.Interfaces;

public interface IReporteService
{
    Task<decimal> ObtenerVentasPorRangoAsync(DateTime desde, DateTime hasta);
    Task<IEnumerable<(string Producto, int Cantidad)>> ObtenerMasVendidosAsync(int top = 10);
    Task<decimal> ObtenerValorInventarioAsync();
    Task<IEnumerable<(string Mes, decimal Total)>> ObtenerVentasMensualesAsync(int year);
    Task<decimal> ObtenerGastoComprasMensualAsync(int year, int month);
}
