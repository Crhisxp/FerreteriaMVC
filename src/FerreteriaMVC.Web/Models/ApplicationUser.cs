using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FerreteriaMVC.Web.Models;

/// <summary>
/// Usuario de la aplicación, extiende IdentityUser con campos adicionales.
/// </summary>
public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(200)]
    public string NombreCompleto { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Telefono { get; set; }

    [StringLength(300)]
    public string? Direccion { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navegación
    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}

/// <summary>Constantes de roles del sistema.</summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string Vendedor = "Vendedor";
    public const string Almacenero = "Almacenero";
    public const string Cliente = "Cliente";

    public static readonly string[] Todos = { Admin, Vendedor, Almacenero, Cliente };
}
