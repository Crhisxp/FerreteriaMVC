using System.ComponentModel.DataAnnotations;

namespace FerreteriaMVC.Web.Models;

public class Proveedor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(200)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(20)]
    public string? RUC { get; set; }

    [StringLength(300)]
    public string? Direccion { get; set; }

    [StringLength(20)]
    public string? Telefono { get; set; }

    [StringLength(100)]
    [EmailAddress(ErrorMessage = "Email no válido")]
    public string? Email { get; set; }

    public bool Activo { get; set; } = true;

    // Navegación
    public ICollection<Compra> Compras { get; set; } = new List<Compra>();
}
