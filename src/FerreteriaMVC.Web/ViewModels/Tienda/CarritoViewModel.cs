namespace FerreteriaMVC.Web.ViewModels.Tienda;

public class CarritoViewModel
{
    public List<CarritoItemViewModel> Items { get; set; } = new();
    public decimal Total => Items.Sum(i => i.Subtotal);
    public int CantidadTotal => Items.Sum(i => i.Cantidad);
}

public class CarritoItemViewModel
{
    public int ProductoId { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public decimal Subtotal => PrecioUnitario * Cantidad;
}
