using System.ComponentModel.DataAnnotations;

namespace FerreteriaMVC.Web.Models;

public class Venta
{
    public int Id { get; set; }

    [Required]
    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    [Required]
    public string UsuarioId { get; set; } = string.Empty;

    public decimal Subtotal { get; set; }

    public decimal Impuesto { get; set; }

    public decimal Total { get; set; }

    [StringLength(20)]
    public string TipoComprobante { get; set; } = "Boleta";

    [StringLength(30)]
    public string? NumeroComprobante { get; set; }

    // Navegación
    public ApplicationUser? Usuario { get; set; }
    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
}
