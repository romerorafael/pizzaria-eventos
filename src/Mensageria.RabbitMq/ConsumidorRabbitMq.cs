using System.Text.Json;
using Contratos;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Mensageria.RabbitMq;

public sealed class ConsumidorRabbitMq<TDados> : BackgroundService
{
    private readonly IConnection _conexao;
    private readonly IManipuladorDeEvento<TDados> _manipulador;
    private readonly string _fila;

    public ConsumidorRabbitMq(IConnection conexao, IManipuladorDeEvento<TDados> manipulador, string fila)
    {
        _conexao = conexao;
        _manipulador = manipulador;
        _fila = fila;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var canal = await _conexao.CreateChannelAsync();

        await canal.ExchangeDeclareAsync(PublicadorRabbitMq.Exchange, ExchangeType.Topic, durable: true);
        await canal.QueueDeclareAsync(_fila, durable: true, exclusive: false, autoDelete: false);
        await canal.QueueBindAsync(_fila, PublicadorRabbitMq.Exchange, routingKey: typeof(TDados).Name);

        await canal.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);

        var consumer = new AsyncEventingBasicConsumer(canal);

        consumer.ReceivedAsync += async (remetente, mensagem) =>
        {
            var evento = JsonSerializer.Deserialize<Evento<TDados>>(mensagem.Body.Span, JsonSerializerOptions.Web)!;

            await _manipulador.ManipularAsync(evento);
            await canal.BasicAckAsync(mensagem.DeliveryTag, multiple: false);
        };

        await canal.BasicConsumeAsync(_fila, autoAck: false, consumer);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}