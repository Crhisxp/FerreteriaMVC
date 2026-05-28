using System.ComponentModel.DataAnnotations;

namespace FerreteriaMVC.Web.Models;

public class Producto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El código es obligatorio")]
    [StringLength(50)]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(200)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Descripcion { get; set; }

    [StringLength(500)]
    public string? ImagenUrl { get; set; }

    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "El precio de compra debe ser mayor o igual a 0")]
    public decimal PrecioCompra { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "El precio de venta debe ser mayor a 0")]
    public decimal PrecioVenta { get; set; }

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
    public int Stock { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int StockMinimo { get; set; }

    [Required]
    public int CategoriaId { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navegación
    public Categoria? Categoria { get; set; }
    public ICollection<DetalleCompra> DetallesCompra { get; set; } = new List<DetalleCompra>();
    public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
    public ICollection<DetallePedido> DetallesPedido { get; set; } = new List<DetallePedido>();

    /// <summary>Indica si el stock está por debajo del mínimo.</summary>
    public bool StockBajo => Stock <= StockMinimo;
}
