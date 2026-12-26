using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;
using Testcontainers.RabbitMq;

namespace Testes.Integracao.Ambiente;

public sealed class CorreioDeTeste : IAsyncLifetime
{
    private static readonly TimeSpan Limite = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan Intervalo = TimeSpan.FromMilliseconds(100);

    private readonly RabbitMqContainer _rabbitMq = new RabbitMqBuilder("rabbitmq:4-management").Build();

    public IConnection Conexao { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _rabbitMq.StartAsync();

        var factory = new ConnectionFactory { Uri = new Uri(_rabbitMq.GetConnectionString()) };
        Conexao = await factory.CreateConnectionAsync();
    }

    public async Task DisposeAsync()
    {
        await Conexao.DisposeAsync();
        await _rabbitMq.DisposeAsync();
    }

    public Task EsperarConsumidorAsync(string fila)
    {
        return EsperarAsync(fila, async canal => await canal.ConsumerCountAsync(fila) > 0);
    }

    public Task EsperarMensagemAsync(string fila)
    {
        return EsperarAsync(fila, async canal => await canal.MessageCountAsync(fila) > 0);
    }

    private async Task EsperarAsync(string fila, Func<IChannel, Task<bool>> condicao)
    {
        using var limite = new CancellationTokenSource(Limite);

        while (!limite.IsCancellationRequested)
        {
            await using var canal = await Conexao.CreateChannelAsync();

            try
            {
                if (await condicao(canal))
                {
                    return;
                }
            }
            catch (OperationInterruptedException)
            {
                // A fila ainda não existe
            }

            await Task.Delay(Intervalo);
        }

        throw new TimeoutException($"A fila {fila} não chegou ao estado esperado.");
    }
}