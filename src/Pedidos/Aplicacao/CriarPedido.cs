using Contratos;
using Mensageria;
using Pedidos.Dominio;

namespace Pedidos.Aplicacao;

public sealed class CriarPedido
{
    private readonly IPublicadorDeEventos _publicador;

    public CriarPedido(IPublicadorDeEventos publicador)
    {
        _publicador = publicador;
    }

    public async Task<Pedido> ExecutarAsync(string cliente, string sabor)
    {
        var pedido = new Pedido(cliente, sabor);

        var dados = new PedidoCriado(pedido.Cliente, pedido.Sabor);
        await _publicador.PublicarAsync(new Evento<PedidoCriado>(pedido.Id, dados));

        return pedido;
    }
}