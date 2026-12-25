using System.Collections.Concurrent;
using Painel.Dominio;

namespace Painel.Aplicacao;

public sealed class QuadroDePedidos
{
    private readonly ConcurrentDictionary<Guid, PedidoNoPainel> _pedidos = new();

    public void Atualizar(PedidoNoPainel novo)
    {
        _pedidos.AddOrUpdate(
            novo.PedidoId,
            novo,
            (id, atual) => novo.Situacao > atual.Situacao ? novo : atual);
    }

    public IReadOnlyCollection<PedidoNoPainel> Listar()
    {
        return [.. _pedidos.Values];
    }
}