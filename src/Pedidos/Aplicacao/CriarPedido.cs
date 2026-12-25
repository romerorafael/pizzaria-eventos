using Contratos;
using Pedidos.Dominio;

namespace Pedidos.Aplicacao;

public sealed class CriarPedido
{
    private readonly IRepositorioDePedidos _repositorio;

    public CriarPedido(IRepositorioDePedidos repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<Pedido> ExecutarAsync(string cliente, string sabor)
    {
        var pedido = new Pedido(cliente, sabor);
        var dados = new PedidoCriado(pedido.Cliente, pedido.Sabor);

        await _repositorio.SalvarAsync(pedido, new Evento<PedidoCriado>(pedido.Id, dados));

        return pedido;
    }
}