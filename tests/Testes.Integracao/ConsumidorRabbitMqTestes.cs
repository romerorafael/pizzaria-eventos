using Contratos;
using Mensageria;
using Mensageria.RabbitMq;
using Microsoft.Extensions.Logging.Abstractions;
using Testes.Integracao.Ambiente;
using Testes.Integracao.Falsos;

namespace Testes.Integracao;

public sealed class ConsumidorRabbitMqTestes : IClassFixture<CorreioDeTeste>
{
    private readonly CorreioDeTeste _correio;
    private readonly Evento<PedidoCriado> _evento = new(Guid.NewGuid(), new PedidoCriado("Nino", "Impossivel"));

    public ConsumidorRabbitMqTestes(CorreioDeTeste correio)
    {
        _correio = correio;
    }

    [Fact]
    public async Task Entrega_o_evento_publicado()
    {
        var cozinha = new ManipuladorQueGuarda();
        using var consumidor = await LigarAsync(cozinha, "chegada");

        await new PublicadorRabbitMq(_correio.Conexao).PublicarAsync(_evento);

        var recebido = await cozinha.Recebido.WaitAsync(TimeSpan.FromSeconds(20));
        Assert.Equal(_evento, recebido);
        await consumidor.StopAsync(CancellationToken.None);
    }

    [Fact]
    public async Task Envia_para_a_fila_de_erros_quando_falha()
    {
        using var consumidor = await LigarAsync(new ManipuladorQueFalha(), "falha");

        await new PublicadorRabbitMq(_correio.Conexao).PublicarAsync(_evento);

        await _correio.EsperarMensagemAsync("falha-erros");
        await consumidor.StopAsync(CancellationToken.None);
    }

    private async Task<ConsumidorRabbitMq<PedidoCriado>> LigarAsync(
        IManipuladorDeEvento<PedidoCriado> manipulador,
        string fila)
    {
        var consumidor = new ConsumidorRabbitMq<PedidoCriado>(
            _correio.Conexao, manipulador, NullLogger.Instance, fila);

        await consumidor.StartAsync(CancellationToken.None);
        await _correio.EsperarConsumidorAsync(fila);

        return consumidor;
    }
}