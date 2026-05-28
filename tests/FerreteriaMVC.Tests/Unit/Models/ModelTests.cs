using FerreteriaMVC.Web.ViewModels.Tienda;

namespace FerreteriaMVC.Tests.Unit.Models;

public class ProductoModelTests
{
    [Fact]
    public void StockBajo_CuandoStockMenorQueMinimo_EsTrue()
    {
        var p = new Producto { Stock = 2, StockMinimo = 5 };
        Assert.True(p.StockBajo);
    }

    [Fact]
    public void StockBajo_CuandoStockIgualQueMinimo_EsTrue()
    {
        var p = new Producto { Stock = 5, StockMinimo = 5 };
        Assert.True(p.StockBajo);
    }

    [Fact]
    public void StockBajo_CuandoStockMayorQueMinimo_EsFalse()
    {
        var p = new Producto { Stock = 10, StockMinimo = 5 };
        Assert.False(p.StockBajo);
    }

    [Fact]
    public void Producto_DefaultValues()
    {
        var p = new Producto();
        Assert.True(p.Activo);
        Assert.Equal(0, p.Stock);
        Assert.Equal(0, p.StockMinimo); // Default is 0
    }

    [Fact]
    public void Producto_CreatedAt_SetsDefault()
    {
        var p = new Producto();
        Assert.True(p.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public void Producto_Colecciones_Iniciadas()
    {
        var p = new Producto();
        Assert.NotNull(p.DetallesCompra);
        Assert.NotNull(p.DetallesVenta);
        Assert.NotNull(p.DetallesPedido);
    }

    [Fact]
    public void Producto_StringProperties_Default()
    {
        var p = new Producto();
        Assert.Equal(string.Empty, p.Codigo);
        Assert.Equal(string.Empty, p.Nombre);
        Assert.Null(p.Descripcion);
        Assert.Null(p.ImagenUrl);
        Assert.Null(p.Categoria);
    }
}

public class CategoriaModelTests
{
    [Fact]
    public void Categoria_DefaultActivo_EsTrue()
    {
        var c = new Categoria();
        Assert.True(c.Activo);
    }

    [Fact]
    public void Categoria_ProductosIniciados()
    {
        var c = new Categoria();
        Assert.NotNull(c.Productos);
        Assert.Empty(c.Productos);
    }

    [Fact]
    public void Categoria_NombreDefault()
    {
        var c = new Categoria();
        Assert.Equal(string.Empty, c.Nombre);
    }
}

public class ProveedorModelTests
{
    [Fact]
    public void Proveedor_DefaultActivo_EsTrue()
    {
        var p = new Proveedor();
        Assert.True(p.Activo);
    }

    [Fact]
    public void Proveedor_Colecciones_Iniciadas()
    {
        var p = new Proveedor();
        Assert.NotNull(p.Compras);
    }

    [Fact]
    public void Proveedor_NullableFields()
    {
        var p = new Proveedor();
        Assert.Null(p.RUC);
        Assert.Null(p.Direccion);
        Assert.Null(p.Telefono);
        Assert.Null(p.Email);
    }

    [Fact]
    public void Proveedor_SetProperties()
    {
        var p = new Proveedor
        {
            Nombre = "Test", RUC = "12345678901",
            Direccion = "Dir", Telefono = "999", Email = "a@b.com"
        };
        Assert.Equal("Test", p.Nombre);
        Assert.Equal("12345678901", p.RUC);
    }
}

public class VentaModelTests
{
    [Fact]
    public void Venta_FechaDefault_EsUtcNow()
    {
        var v = new Venta();
        Assert.True(v.Fecha <= DateTime.UtcNow);
    }

    [Fact]
    public void Venta_DetallesIniciados()
    {
        var v = new Venta();
        Assert.NotNull(v.Detalles);
    }

    [Fact]
    public void Venta_Properties_SetGet()
    {
        var v = new Venta { Subtotal = 100, Impuesto = 12, Total = 112, TipoComprobante = "Boleta" };
        Assert.Equal(100, v.Subtotal);
        Assert.Equal(12, v.Impuesto);
        Assert.Equal("Boleta", v.TipoComprobante);
    }

    [Fact]
    public void Venta_NavUsuario_Default()
    {
        var v = new Venta();
        Assert.Null(v.Usuario);
        Assert.Null(v.NumeroComprobante);
        Assert.Equal(string.Empty, v.UsuarioId);
        Assert.Equal("Boleta", v.TipoComprobante); // default
    }
}

public class CompraModelTests
{
    [Fact]
    public void Compra_FechaDefault_EsUtcNow()
    {
        var c = new Compra();
        Assert.True(c.Fecha <= DateTime.UtcNow);
    }

    [Fact]
    public void Compra_DetallesIniciados()
    {
        var c = new Compra();
        Assert.NotNull(c.Detalles);
    }

    [Fact]
    public void Compra_Properties_SetGet()
    {
        var c = new Compra { ProveedorId = 1, Total = 500, Observaciones = "Test" };
        Assert.Equal(1, c.ProveedorId);
        Assert.Equal(500, c.Total);
        Assert.Equal("Test", c.Observaciones);
    }

    [Fact]
    public void Compra_NavProveedor_Default()
    {
        var c = new Compra();
        Assert.Null(c.Proveedor);
        Assert.Null(c.Observaciones);
    }
}

public class DetalleTests
{
    [Fact]
    public void DetalleVenta_Subtotal_CalculaCorrecto()
    {
        var d = new DetalleVenta { Cantidad = 3, PrecioUnitario = 25.50m };
        Assert.Equal(76.50m, d.Subtotal);
    }

    [Fact]
    public void DetalleCompra_Subtotal_CalculaCorrecto()
    {
        var d = new DetalleCompra { Cantidad = 10, PrecioUnitario = 5.00m };
        Assert.Equal(50.00m, d.Subtotal);
    }

    [Fact]
    public void DetallePedido_Subtotal_CalculaCorrecto()
    {
        var d = new DetallePedido { Cantidad = 2, PrecioUnitario = 100m };
        Assert.Equal(200m, d.Subtotal);
    }

    [Fact]
    public void DetalleVenta_SubtotalCero_CuandoCantidadCero()
    {
        var d = new DetalleVenta { Cantidad = 0, PrecioUnitario = 25m };
        Assert.Equal(0m, d.Subtotal);
    }

    [Fact]
    public void DetalleCompra_Properties()
    {
        var d = new DetalleCompra { ProductoId = 1, CompraId = 2 };
        Assert.Equal(1, d.ProductoId);
        Assert.Equal(2, d.CompraId);
    }

    [Fact]
    public void DetalleVenta_Properties()
    {
        var d = new DetalleVenta { ProductoId = 1, VentaId = 2 };
        Assert.Equal(1, d.ProductoId);
        Assert.Equal(2, d.VentaId);
    }

    [Fact]
    public void DetallePedido_Properties()
    {
        var d = new DetallePedido { ProductoId = 1, PedidoId = 2 };
        Assert.Equal(1, d.ProductoId);
        Assert.Equal(2, d.PedidoId);
    }

    [Fact]
    public void DetalleCompra_NavProperties_Default()
    {
        var d = new DetalleCompra();
        Assert.Null(d.Compra);
        Assert.Null(d.Producto);
        Assert.Equal(0, d.Id);
        Assert.Equal(0, d.Cantidad);
        Assert.Equal(0m, d.PrecioUnitario);
    }

    [Fact]
    public void DetalleVenta_NavProperties_Default()
    {
        var d = new DetalleVenta();
        Assert.Null(d.Venta);
        Assert.Null(d.Producto);
        Assert.Equal(0, d.Id);
    }

    [Fact]
    public void DetallePedido_NavProperties_Default()
    {
        var d = new DetallePedido();
        Assert.Null(d.Pedido);
        Assert.Null(d.Producto);
        Assert.Equal(0, d.Id);
    }
}

public class PedidoModelTests
{
    [Fact]
    public void Pedido_EstadoDefault_EsPendiente()
    {
        var p = new Pedido();
        Assert.Equal(EstadoPedido.Pendiente, p.Estado);
    }

    [Fact]
    public void Pedido_FechaEntrega_EsNullPorDefault()
    {
        var p = new Pedido();
        Assert.Null(p.FechaEntrega);
    }

    [Fact]
    public void Pedido_DetallesIniciados()
    {
        var p = new Pedido();
        Assert.NotNull(p.Detalles);
    }

    [Fact]
    public void Pedido_Properties_SetGet()
    {
        var p = new Pedido { ClienteId = "c1", Total = 500 };
        Assert.Equal("c1", p.ClienteId);
        Assert.Equal(500, p.Total);
    }

    [Fact]
    public void Pedido_NavCliente_Default()
    {
        var p = new Pedido();
        Assert.Null(p.Cliente);
        Assert.Equal(string.Empty, p.ClienteId);
    }

    [Fact]
    public void Pedido_FechaDefault()
    {
        var p = new Pedido();
        Assert.True(p.Fecha <= DateTime.UtcNow);
    }

    [Fact]
    public void Pedido_TodosLosEstados_Definidos()
    {
        Assert.Equal(5, EstadoPedido.TodosLosEstados.Length);
    }
}

public class EstadoPedidoTests
{
    [Theory]
    [InlineData("Pendiente", "Confirmado", true)]
    [InlineData("Pendiente", "Cancelado", true)]
    [InlineData("Confirmado", "Preparado", true)]
    [InlineData("Confirmado", "Cancelado", true)]
    [InlineData("Preparado", "Entregado", true)]
    [InlineData("Pendiente", "Entregado", false)]
    [InlineData("Pendiente", "Preparado", false)]
    [InlineData("Entregado", "Cancelado", false)]
    [InlineData("Cancelado", "Pendiente", false)]
    [InlineData("Entregado", "Pendiente", false)]
    public void TransicionValida_VerificaTodosLosCasos(string desde, string hacia, bool esperado)
    {
        Assert.Equal(esperado, EstadoPedido.TransicionValida(desde, hacia));
    }

    [Fact]
    public void EstadoPedido_Constantes_SonCorrectas()
    {
        Assert.Equal("Pendiente", EstadoPedido.Pendiente);
        Assert.Equal("Confirmado", EstadoPedido.Confirmado);
        Assert.Equal("Preparado", EstadoPedido.Preparado);
        Assert.Equal("Entregado", EstadoPedido.Entregado);
        Assert.Equal("Cancelado", EstadoPedido.Cancelado);
    }

    [Fact]
    public void TransicionValida_EstadoDesconocido_RetornaFalse()
    {
        Assert.False(EstadoPedido.TransicionValida("Desconocido", "Pendiente"));
    }

    [Fact]
    public void TransicionValida_MismoEstado_RetornaFalse()
    {
        Assert.False(EstadoPedido.TransicionValida("Pendiente", "Pendiente"));
    }
}

public class ApplicationUserTests
{
    [Fact]
    public void ApplicationUser_NombreCompleto_SetGet()
    {
        var u = new ApplicationUser { NombreCompleto = "Juan Pérez" };
        Assert.Equal("Juan Pérez", u.NombreCompleto);
    }

    [Fact]
    public void ApplicationUser_DefaultActivo_EsTrue()
    {
        var u = new ApplicationUser();
        Assert.True(u.Activo);
    }

    [Fact]
    public void ApplicationUser_DefaultCreatedAt()
    {
        var u = new ApplicationUser();
        Assert.True(u.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public void ApplicationUser_Colecciones_Iniciadas()
    {
        var u = new ApplicationUser();
        Assert.NotNull(u.Ventas);
        Assert.NotNull(u.Pedidos);
    }

    [Fact]
    public void ApplicationUser_NullableFields()
    {
        var u = new ApplicationUser();
        Assert.Null(u.Telefono);
        Assert.Null(u.Direccion);
    }

    [Fact]
    public void Roles_Todos_Contiene4Roles()
    {
        Assert.Equal(4, Roles.Todos.Length);
        Assert.Contains("Admin", Roles.Todos);
        Assert.Contains("Vendedor", Roles.Todos);
        Assert.Contains("Almacenero", Roles.Todos);
        Assert.Contains("Cliente", Roles.Todos);
    }
}

public class CarritoViewModelTests
{
    [Fact]
    public void CarritoViewModel_Total_SumaSubtotales()
    {
        var vm = new CarritoViewModel
        {
            Items = new List<CarritoItemViewModel>
            {
                new() { ProductoId = 1, NombreProducto = "A", PrecioUnitario = 10, Cantidad = 2 },
                new() { ProductoId = 2, NombreProducto = "B", PrecioUnitario = 5, Cantidad = 3 }
            }
        };
        Assert.Equal(35m, vm.Total);
        Assert.Equal(5, vm.CantidadTotal);
    }

    [Fact]
    public void CarritoItemViewModel_Subtotal()
    {
        var item = new CarritoItemViewModel { ProductoId = 1, NombreProducto = "X", PrecioUnitario = 15.50m, Cantidad = 4 };
        Assert.Equal(62m, item.Subtotal);
    }

    [Fact]
    public void CarritoViewModel_Vacio_TotalCero()
    {
        var vm = new CarritoViewModel();
        Assert.Equal(0m, vm.Total);
        Assert.Equal(0, vm.CantidadTotal);
    }
}

public class DashboardViewModelTests
{
    [Fact]
    public void DashboardViewModel_Properties_SetCorrectly()
    {
        var vm = new FerreteriaMVC.Web.ViewModels.Admin.DashboardViewModel
        {
            TotalProductos = 100,
            ProductosStockBajo = 5,
            VentasHoy = 5000m,
            PedidosPendientes = 3,
            ValorInventario = 50000m
        };
        Assert.Equal(100, vm.TotalProductos);
        Assert.Equal(5, vm.ProductosStockBajo);
        Assert.Equal(5000m, vm.VentasHoy);
        Assert.Equal(3, vm.PedidosPendientes);
        Assert.Equal(50000m, vm.ValorInventario);
    }

    [Fact]
    public void DashboardViewModel_Colecciones_Default()
    {
        var vm = new FerreteriaMVC.Web.ViewModels.Admin.DashboardViewModel();
        Assert.NotNull(vm.VentasMensuales);
        Assert.NotNull(vm.MasVendidos);
    }
}
