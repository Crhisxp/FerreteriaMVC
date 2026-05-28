using System.ComponentModel.DataAnnotations;

namespace FerreteriaMVC.Web.Models;

public class Compra
{
    public int Id { get; set; }

    [Required]
    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    [Required]
    public int ProveedorId { get; set; }

    public decimal Total { get; set; }

    [StringLength(500)]
    public string? Observaciones { get; set; }

    // Navegación
    public Proveedor? Proveedor { get; set; }
    public ICollection<DetalleCompra> Detalles { get; set; } = new List<DetalleCompra>();
}
