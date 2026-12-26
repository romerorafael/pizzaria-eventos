using Contratos;
using Mensageria;

namespace Testes.Unidade.Falsos;

public sealed class ManipuladorFalso : IManipuladorDeEvento<PedidoCriado>
{
    private int _falhasRestantes;

    public ManipuladorFalso(int falhas = 0)
    {
        _falhasRestantes = falhas;
    }

    public int Chamadas { get; private set; }

    public Task ManipularAsync(Evento<PedidoCriado> evento)
    {
        Chamadas++;

        if (_falhasRestantes > 0)
        {
            _falhasRestantes--;
            throw new InvalidOperationException("Falha de teste");
        }

        return Task.CompletedTask;
    }
}