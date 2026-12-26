using Contratos;
using Mensageria;

namespace Testes.Integracao.Falsos;

public sealed class ManipuladorQueFalha : IManipuladorDeEvento<PedidoCriado>
{
    public Task ManipularAsync(Evento<PedidoCriado> evento)
    {
        throw new InvalidOperationException("Falha de teste");
    }
}