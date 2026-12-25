using Contratos;
using Mensageria;
using Painel.Dominio;

namespace Painel.Aplicacao;

public sealed class AtualizarPainel :
    IManipuladorDeEvento<PedidoCriado>,
    IManipuladorDeEvento<PizzaPronta>,
    IManipuladorDeEvento<PedidoEntregue>
{
    private readonly QuadroDePedidos _quadro;

    public AtualizarPainel(QuadroDePedidos quadro)
    {
        _quadro = quadro;
    }

    public Task ManipularAsync(Evento<PedidoCriado> evento)
    {
        return AtualizarAsync(evento.PedidoId, evento.Dados.Cliente, evento.Dados.Sabor, SituacaoDoPedido.NaCozinha);
    }

    public Task ManipularAsync(Evento<PizzaPronta> evento)
    {
        return AtualizarAsync(evento.PedidoId, evento.Dados.Cliente, evento.Dados.Sabor, SituacaoDoPedido.SaiuParaEntrega);
    }

    public Task ManipularAsync(Evento<PedidoEntregue> evento)
    {
        return AtualizarAsync(evento.PedidoId, evento.Dados.Cliente, evento.Dados.Sabor, SituacaoDoPedido.Entregue);
    }

    private Task AtualizarAsync(Guid pedidoId, string cliente, string sabor, SituacaoDoPedido situacao)
    {
        _quadro.Atualizar(new PedidoNoPainel(pedidoId, cliente, sabor, situacao));

        return Task.CompletedTask;
    }
}