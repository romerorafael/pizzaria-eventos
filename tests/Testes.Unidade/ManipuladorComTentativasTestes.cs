using Contratos;
using Mensageria;
using Microsoft.Extensions.Logging.Abstractions;
using Testes.Unidade.Falsos;

namespace Testes.Unidade;

public sealed class ManipuladorComTentativasTestes
{
    private readonly Evento<PedidoCriado> _evento = new(Guid.NewGuid(), new PedidoCriado("Tito", "Teimosa"));

    [Fact]
    public async Task Insiste_depois_de_uma_falha()
    {
        var forno = new ManipuladorFalso(falhas: 1);
        var comTentativas = new ManipuladorComTentativas<PedidoCriado>(forno, NullLogger.Instance);

        await comTentativas.ManipularAsync(_evento);

        Assert.Equal(2, forno.Chamadas);
    }

    [Fact]
    public async Task Desiste_depois_de_quatro_tentativas()
    {
        var forno = new ManipuladorFalso(falhas: 10);
        var comTentativas = new ManipuladorComTentativas<PedidoCriado>(forno, NullLogger.Instance);

        await Assert.ThrowsAsync<InvalidOperationException>(() => comTentativas.ManipularAsync(_evento));

        Assert.Equal(4, forno.Chamadas);
    }
}