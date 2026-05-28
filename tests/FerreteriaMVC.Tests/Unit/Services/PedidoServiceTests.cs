using Microsoft.EntityFrameworkCore;

namespace FerreteriaMVC.Tests.Unit.Services;

public class PedidoServiceTests
{
    private (FerreteriaMVC.Web.Data.AppDbContext db, PedidoService service, Producto producto) Setup()
    {
        var db = TestDbHelper.CreateInMemoryContext();
        TestDbHelper.SeedTestUser(db, "cliente-1");
        var service = new PedidoService(db);
        var producto = new Producto
        {
            Codigo = "PED-001", Nombre = "Sierra", PrecioCompra = 30, PrecioVenta = 50,
            Stock = 20, StockMinimo = 3, CategoriaId = 1, Activo = true
        };
        db.Productos.Add(producto);
        db.SaveChanges();
        return (db, service, producto);
    }

    private Pedido CrearPedidoBase(Producto p, int cantidad = 2) => new()
    {
        ClienteId = "cliente-1",
        Detalles = new List<DetallePedido>
        {
            new() { ProductoId = p.Id, Cantidad = cantidad, PrecioUnitario = 50 }
        }
    };

    // --- CrearAsync ---
    [Fact]
    public async Task CrearAsync_PedidoValido_EstadoPendiente()
    {
        var (_, svc, p) = Setup();
        var pedido = CrearPedidoBase(p);
        var result = await svc.CrearAsync(pedido);
        Assert.Equal(EstadoPedido.Pendiente, result.Estado);
        Assert.Equal(100m, result.Total);
    }

    [Fact]
    public async Task CrearAsync_SinDetalles_LanzaExcepcion()
    {
        var (_, svc, _) = Setup();
        var pedido = new Pedido { ClienteId = "c1", Detalles = new List<DetallePedido>() };
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.CrearAsync(pedido));
    }

    [Fact]
    public async Task CrearAsync_DetallesNull_LanzaExcepcion()
    {
        var (_, svc, _) = Setup();
        var pedido = new Pedido { ClienteId = "c1", Detalles = null! };
        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.CrearAsync(pedido));
    }

    [Fact]
    public async Task CrearAsync_MarcaFecha()
    {
        var (_, svc, p) = Setup();
        var pedido = CrearPedidoBase(p);
        await svc.CrearAsync(pedido);
        Assert.True(pedido.Fecha <= DateTime.UtcNow);
    }

    [Fact]
    public async Task CrearAsync_CalculaTotalConMultiplesDetalles()
    {
        var (db, svc, p) = Setup();
        var p2 = new Producto { Codigo = "PED-002", Nombre = "Taladro", PrecioCompra = 20, PrecioVenta = 40, Stock = 10, StockMinimo = 2, CategoriaId = 1, Activo = true };
        db.Productos.Add(p2);
        await db.SaveChangesAsync();

        var pedido = new Pedido
        {
            ClienteId = "c1",
            Detalles = new List<DetallePedido>
            {
                new() { ProductoId = p.Id, Cantidad = 2, PrecioUnitario = 50 },
                new() { ProductoId = p2.Id, Cantidad = 3, PrecioUnitario = 40 }
            }
        };
        await svc.CrearAsync(pedido);
        Assert.Equal(220m, pedido.Total); // 2*50 + 3*40
    }

    // --- CambiarEstadoAsync: Confirmar ---
    [Fact]
    public async Task CambiarEstadoAsync_Confirmar_DescuentaStock()
    {
        var (db, svc, p) = Setup();
        var pedido = CrearPedidoBase(p, 5);
        await svc.CrearAsync(pedido);
        await svc.CambiarEstadoAsync(pedido.Id, EstadoPedido.Confirmado);
        Assert.Equal(15, db.Productos.Find(p.Id)!.Stock);
        var updated = await db.Pedidos.FindAsync(pedido.Id);
        Assert.Equal(EstadoPedido.Confirmado, updated!.Estado);
    }

    [Fact]
    public async Task CambiarEstadoAsync_Confirmar_StockInsuficiente_Lanza()
    {
        var (_, svc, p) = Setup();
        var pedido = CrearPedidoBase(p, 999); // More than available stock
        await svc.CrearAsync(pedido);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            svc.CambiarEstadoAsync(pedido.Id, EstadoPedido.Confirmado));
    }

    // --- CambiarEstadoAsync: Cancelar ---
    [Fact]
    public async Task CambiarEstadoAsync_CancelarPendiente_NoDevuelveStock()
    {
        var (db, svc, p) = Setup();
        var pedido = CrearPedidoBase(p, 5);
        await svc.CrearAsync(pedido);
        await svc.CambiarEstadoAsync(pedido.Id, EstadoPedido.Cancelado);
        Assert.Equal(20, db.Productos.Find(p.Id)!.Stock); // No stock change
    }

    [Fact]
    public async Task CambiarEstadoAsync_CancelarConfirmado_DevuelveStock()
    {
        var (db, svc, p) = Setup();
        var pedido = CrearPedidoBase(p, 3);
        await svc.CrearAsync(pedido);
        await svc.CambiarEstadoAsync(pedido.Id, EstadoPedido.Confirmado); // 20 - 3 = 17
        await svc.CambiarEstadoAsync(pedido.Id, EstadoPedido.Cancelado);
        Assert.Equal(20, db.Productos.Find(p.Id)!.Stock); // Restored
    }

    // --- CambiarEstadoAsync: Preparar ---
    [Fact]
    public async Task CambiarEstadoAsync_Preparar_CambiaEstado()
    {
        var (db, svc, p) = Setup();
        var pedido = CrearPedidoBase(p, 1);
        await svc.CrearAsync(pedido);
        await svc.CambiarEstadoAsync(pedido.Id, EstadoPedido.Confirmado);
        await svc.CambiarEstadoAsync(pedido.Id, EstadoPedido.Preparado);
        var updated = await db.Pedidos.FindAsync(pedido.Id);
        Assert.Equal(EstadoPedido.Preparado, updated!.Estado);
    }

    // --- CambiarEstadoAsync: Entregar ---
    [Fact]
    public async Task CambiarEstadoAsync_Entregar_MarcaFechaEntrega()
    {
        var (db, svc, p) = Setup();
        var pedido = CrearPedidoBase(p, 1);
        await svc.CrearAsync(pedido);
        await svc.CambiarEstadoAsync(pedido.Id, EstadoPedido.Confirmado);
        await svc.CambiarEstadoAsync(pedido.Id, EstadoPedido.Preparado);
        await svc.CambiarEstadoAsync(pedido.Id, EstadoPedido.Entregado);
        var updated = await db.Pedidos.FindAsync(pedido.Id);
        Assert.NotNull(updated!.FechaEntrega);
    }

    // --- Transiciones inválidas ---
    [Fact]
    public async Task CambiarEstadoAsync_PendienteAEntregado_Lanza()
    {
        var (_, svc, p) = Setup();
        var pedido = CrearPedidoBase(p, 1);
        await svc.CrearAsync(pedido);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            svc.CambiarEstadoAsync(pedido.Id, EstadoPedido.Entregado));
    }

    [Fact]
    public async Task CambiarEstadoAsync_PendienteAPreparado_Lanza()
    {
        var (_, svc, p) = Setup();
        var pedido = CrearPedidoBase(p, 1);
        await svc.CrearAsync(pedido);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            svc.CambiarEstadoAsync(pedido.Id, EstadoPedido.Preparado));
    }

    [Fact]
    public async Task CambiarEstadoAsync_IdInexistente_Lanza()
    {
        var (_, svc, _) = Setup();
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            svc.CambiarEstadoAsync(9999, EstadoPedido.Confirmado));
    }

    // --- ObtenerTodosAsync ---
    [Fact]
    public async Task ObtenerTodosAsync_SinFiltro_Retorna()
    {
        var (_, svc, p) = Setup();
        await svc.CrearAsync(CrearPedidoBase(p));
        var result = await svc.ObtenerTodosAsync();
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task ObtenerTodosAsync_FiltroEstado_Filtra()
    {
        var (_, svc, p) = Setup();
        await svc.CrearAsync(CrearPedidoBase(p));
        var pendientes = await svc.ObtenerTodosAsync(EstadoPedido.Pendiente);
        Assert.NotEmpty(pendientes);
        var confirmados = await svc.ObtenerTodosAsync(EstadoPedido.Confirmado);
        Assert.Empty(confirmados);
    }

    // --- ObtenerPorClienteAsync ---
    [Fact]
    public async Task ObtenerPorClienteAsync_Retorna()
    {
        var (_, svc, p) = Setup();
        await svc.CrearAsync(CrearPedidoBase(p));
        var result = await svc.ObtenerPorClienteAsync("cliente-1");
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task ObtenerPorClienteAsync_ClienteInexistente_Vacio()
    {
        var (_, svc, _) = Setup();
        var result = await svc.ObtenerPorClienteAsync("no-existe");
        Assert.Empty(result);
    }

    // --- ObtenerPorIdAsync ---
    [Fact]
    public async Task ObtenerPorIdAsync_Existe()
    {
        var (_, svc, p) = Setup();
        var pedido = CrearPedidoBase(p);
        await svc.CrearAsync(pedido);
        var result = await svc.ObtenerPorIdAsync(pedido.Id);
        Assert.NotNull(result);
    }

    [Fact]
    public async Task ObtenerPorIdAsync_NoExiste_RetornaNull()
    {
        var (_, svc, _) = Setup();
        Assert.Null(await svc.ObtenerPorIdAsync(9999));
    }

    // --- ContarPendientesAsync ---
    [Fact]
    public async Task ContarPendientesAsync_RetornaCantidad()
    {
        var (_, svc, p) = Setup();
        for (int i = 0; i < 3; i++)
            await svc.CrearAsync(new Pedido
            {
                ClienteId = "c1",
                Detalles = new List<DetallePedido> { new() { ProductoId = p.Id, Cantidad = 1, PrecioUnitario = 50 } }
            });
        Assert.Equal(3, await svc.ContarPendientesAsync());
    }

    [Fact]
    public async Task ContarPendientesAsync_NoContaConfirmados()
    {
        var (_, svc, p) = Setup();
        var pedido = CrearPedidoBase(p, 1);
        await svc.CrearAsync(pedido);
        await svc.CambiarEstadoAsync(pedido.Id, EstadoPedido.Confirmado);
        Assert.Equal(0, await svc.ContarPendientesAsync());
    }
}
