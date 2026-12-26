using Contratos;
using Mensageria;

namespace Testes.Integracao.Falsos;

public sealed class ManipuladorQueGuarda : IManipuladorDeEvento<PedidoCriado>
{
    private readonly TaskCompletionSource<Evento<PedidoCriado>> _recebido = new();

    public Task<Evento<PedidoCriado>> Recebido => _recebido.Task;

    public Task ManipularAsync(Evento<PedidoCriado> evento)
    {
        _recebido.TrySetResult(evento);

        return Task.CompletedTask;
    }
}