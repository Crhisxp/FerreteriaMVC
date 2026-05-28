using FerreteriaMVC.Web.Models;

namespace FerreteriaMVC.Web.Services.Interfaces;

public interface IVentaService
{
    Task<IEnumerable<Venta>> ObtenerTodasAsync(DateTime? desde = null, DateTime? hasta = null, string? usuarioId = null);
    Task<Venta?> ObtenerPorIdAsync(int id);
    /// <summary>Registra venta, valida stock y descuenta (transacción atómica).</summary>
    Task<Venta> RegistrarAsync(Venta venta);
    Task<decimal> ObtenerVentasHoyAsync();
    Task<string> GenerarNumeroComprobanteAsync(string tipo);
}
