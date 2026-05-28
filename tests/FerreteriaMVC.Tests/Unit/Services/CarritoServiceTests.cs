using System.Text;
using System.Text.Json;
using FerreteriaMVC.Web.ViewModels.Tienda;
using Microsoft.AspNetCore.Http;
using Moq;

namespace FerreteriaMVC.Tests.Unit.Services;

public class CarritoServiceTests
{
    private (CarritoService svc, Mock<ISession> sessionMock) Setup()
    {
        var sessionMock = new Mock<ISession>();
        var httpCtxMock = new Mock<HttpContext>();
        httpCtxMock.Setup(c => c.Session).Returns(sessionMock.Object);
        var accessorMock = new Mock<IHttpContextAccessor>();
        accessorMock.Setup(a => a.HttpContext).Returns(httpCtxMock.Object);

        // Store session data in memory
        var sessionData = new Dictionary<string, byte[]>();
        sessionMock.Setup(s => s.Set(It.IsAny<string>(), It.IsAny<byte[]>()))
            .Callback<string, byte[]>((key, value) => sessionData[key] = value);
        sessionMock.Setup(s => s.TryGetValue(It.IsAny<string>(), out It.Ref<byte[]?>.IsAny))
            .Returns((string key, out byte[]? value) =>
            {
                var found = sessionData.TryGetValue(key, out var v);
                value = v;
                return found;
            });
        sessionMock.Setup(s => s.Remove(It.IsAny<string>()))
            .Callback<string>(key => sessionData.Remove(key));

        return (new CarritoService(accessorMock.Object), sessionMock);
    }

    [Fact]
    public void AgregarItem_NuevoItem_AgregaAlCarrito()
    {
        var (svc, _) = Setup();
        svc.AgregarItem(1, "Martillo", 25m, 2);
        var carrito = svc.ObtenerCarrito();
        Assert.Single(carrito.Items);
        Assert.Equal("Martillo", carrito.Items.First().NombreProducto);
        Assert.Equal(2, carrito.Items.First().Cantidad);
    }

    [Fact]
    public void AgregarItem_ItemExistente_IncrementaCantidad()
    {
        var (svc, _) = Setup();
        svc.AgregarItem(1, "Martillo", 25m, 2);
        svc.AgregarItem(1, "Martillo", 25m, 3);
        var carrito = svc.ObtenerCarrito();
        Assert.Single(carrito.Items);
        Assert.Equal(5, carrito.Items.First().Cantidad);
    }

    [Fact]
    public void EliminarItem_Existe_LoRemmueve()
    {
        var (svc, _) = Setup();
        svc.AgregarItem(1, "A", 10, 1);
        svc.AgregarItem(2, "B", 20, 1);
        svc.EliminarItem(1);
        var carrito = svc.ObtenerCarrito();
        Assert.Single(carrito.Items);
        Assert.Equal(2, carrito.Items.First().ProductoId);
    }

    [Fact]
    public void ActualizarCantidad_CantidadPositiva_Actualiza()
    {
        var (svc, _) = Setup();
        svc.AgregarItem(1, "A", 10, 1);
        svc.ActualizarCantidad(1, 5);
        Assert.Equal(5, svc.ObtenerCarrito().Items.First().Cantidad);
    }

    [Fact]
    public void ActualizarCantidad_CantidadCero_EliminaItem()
    {
        var (svc, _) = Setup();
        svc.AgregarItem(1, "A", 10, 1);
        svc.ActualizarCantidad(1, 0);
        Assert.Empty(svc.ObtenerCarrito().Items);
    }

    [Fact]
    public void ActualizarCantidad_CantidadNegativa_EliminaItem()
    {
        var (svc, _) = Setup();
        svc.AgregarItem(1, "A", 10, 1);
        svc.ActualizarCantidad(1, -1);
        Assert.Empty(svc.ObtenerCarrito().Items);
    }

    [Fact]
    public void Limpiar_VaciaCarrito()
    {
        var (svc, _) = Setup();
        svc.AgregarItem(1, "A", 10, 1);
        svc.AgregarItem(2, "B", 20, 1);
        svc.Limpiar();
        Assert.Empty(svc.ObtenerCarrito().Items);
    }

    [Fact]
    public void ObtenerCantidadItems_SumaCantidades()
    {
        var (svc, _) = Setup();
        svc.AgregarItem(1, "A", 10, 3);
        svc.AgregarItem(2, "B", 20, 2);
        Assert.Equal(5, svc.ObtenerCantidadItems());
    }

    [Fact]
    public void ObtenerCarrito_Vacio_RetornaVacio()
    {
        var (svc, _) = Setup();
        var carrito = svc.ObtenerCarrito();
        Assert.NotNull(carrito);
        Assert.Empty(carrito.Items);
    }

    [Fact]
    public void ActualizarCantidad_ItemNoExiste_NoLanzaExcepcion()
    {
        var (svc, _) = Setup();
        svc.ActualizarCantidad(999, 5); // Item that doesn't exist
        Assert.Empty(svc.ObtenerCarrito().Items);
    }
}
