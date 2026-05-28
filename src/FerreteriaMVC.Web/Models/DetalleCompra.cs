using System.ComponentModel.DataAnnotations;

namespace FerreteriaMVC.Web.Models;

public class DetalleCompra
{
    public int Id { get; set; }

    [Required]
    public int CompraId { get; set; }

    [Required]
    public int ProductoId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
    public int Cantidad { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal => Cantidad * PrecioUnitario;

    // Navegación
    public Compra? Compra { get; set; }
    public Producto? Producto { get; set; }
}
