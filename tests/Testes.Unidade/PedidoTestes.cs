using Pedidos.Dominio;

namespace Testes.Unidade;

public sealed class PedidoTestes
{
    [Fact]
    public void Guarda_o_cliente_e_o_sabor()
    {
        var pedido = new Pedido("Ana", "Calabresa");

        Assert.Equal("Ana", pedido.Cliente);
        Assert.Equal("Calabresa", pedido.Sabor);
        Assert.NotEqual(Guid.Empty, pedido.Id);
    }

    [Theory]
    [InlineData("", "Calabresa")]
    [InlineData("   ", "Calabresa")]
    [InlineData("Ana", "")]
    public void Recusa_pedido_incompleto(string cliente, string sabor)
    {
        Assert.Throws<ArgumentException>(() => new Pedido(cliente, sabor));
    }
}