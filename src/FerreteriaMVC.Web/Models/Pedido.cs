using System.ComponentModel.DataAnnotations;

namespace FerreteriaMVC.Web.Models;

public class Pedido
{
    public int Id { get; set; }

    [Required]
    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    [Required]
    public string ClienteId { get; set; } = string.Empty;

    public decimal Total { get; set; }

    [Required]
    [StringLength(20)]
    public string Estado { get; set; } = EstadoPedido.Pendiente;

    public DateTime? FechaEntrega { get; set; }

    // Navegación
    public ApplicationUser? Cliente { get; set; }
    public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
}

/// <summary>Constantes para los estados válidos de un pedido.</summary>
public static class EstadoPedido
{
    public const string Pendiente = "Pendiente";
    public const string Confirmado = "Confirmado";
    public const string Preparado = "Preparado";
    public const string Entregado = "Entregado";
    public const string Cancelado = "Cancelado";

    public static readonly string[] TodosLosEstados = 
    {
        Pendiente, Confirmado, Preparado, Entregado, Cancelado
    };

    /// <summary>Valida si la transición de estado es permitida.</summary>
    public static bool TransicionValida(string estadoActual, string nuevoEstado)
    {
        return (estadoActual, nuevoEstado) switch
        {
            (Pendiente, Confirmado) => true,
            (Pendiente, Cancelado) => true,
            (Confirmado, Preparado) => true,
            (Confirmado, Cancelado) => true,
            (Preparado, Entregado) => true,
            _ => false
        };
    }
}
