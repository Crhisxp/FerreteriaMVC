namespace FerreteriaMVC.Web.ViewModels.Admin;

public class DashboardViewModel
{
    public int TotalProductos { get; set; }
    public int ProductosStockBajo { get; set; }
    public decimal VentasHoy { get; set; }
    public int PedidosPendientes { get; set; }
    public decimal ValorInventario { get; set; }
    public IEnumerable<(string Mes, decimal Total)> VentasMensuales { get; set; } = Enumerable.Empty<(string, decimal)>();
    public IEnumerable<(string Producto, int Cantidad)> MasVendidos { get; set; } = Enumerable.Empty<(string, int)>();
}
