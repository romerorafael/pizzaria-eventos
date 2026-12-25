namespace Painel.Dominio;

public sealed record PedidoNoPainel(Guid PedidoId, string Cliente, string Sabor, SituacaoDoPedido Situacao);