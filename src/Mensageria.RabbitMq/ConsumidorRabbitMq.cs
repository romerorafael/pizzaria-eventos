using System.Text.Json;
using Contratos;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Mensageria.RabbitMq;

public sealed class ConsumidorRabbitMq<TDados> : BackgroundService
{
    private readonly IConnection _conexao;
    private readonly IManipuladorDeEvento<TDados> _manipulador;
    private readonly ILogger _logger;
    private readonly string _fila;

    public ConsumidorRabbitMq(
        IConnection conexao,
        IManipuladorDeEvento<TDados> manipulador,
        ILogger logger,
        string fila)
    {
        _conexao = conexao;
        _manipulador = manipulador;
        _logger = logger;
        _fila = fila;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var canal = await _conexao.CreateChannelAsync();

        await PrepararFilasAsync(canal);
        await canal.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false);

        var consumer = new AsyncEventingBasicConsumer(canal);
        consumer.ReceivedAsync += (remetente, mensagem) => ProcessarAsync(canal, mensagem);

        await canal.BasicConsumeAsync(_fila, autoAck: false, consumer);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task PrepararFilasAsync(IChannel canal)
    {
        var filaDeErros = $"{_fila}-erros";
        var argumentos = new Dictionary<string, object?>
        {
            ["x-dead-letter-exchange"] = "",
            ["x-dead-letter-routing-key"] = filaDeErros
        };

        await canal.ExchangeDeclareAsync(PublicadorRabbitMq.Exchange, ExchangeType.Topic, durable: true);
        await canal.QueueDeclareAsync(filaDeErros, durable: true, exclusive: false, autoDelete: false);
        await canal.QueueDeclareAsync(_fila, durable: true, exclusive: false, autoDelete: false, arguments: argumentos);
        await canal.QueueBindAsync(_fila, PublicadorRabbitMq.Exchange, routingKey: typeof(TDados).Name);
    }

    private async Task ProcessarAsync(IChannel canal, BasicDeliverEventArgs mensagem)
    {
        try
        {
            var evento = JsonSerializer.Deserialize<Evento<TDados>>(mensagem.Body.Span, JsonSerializerOptions.Web)!;

            await _manipulador.ManipularAsync(evento);
            await canal.BasicAckAsync(mensagem.DeliveryTag, multiple: false);
        }
        catch (Exception erro)
        {
            _logger.LogError("{Erro}. Mensagem enviada para {Fila}-erros", erro.Message, _fila);
            await canal.BasicNackAsync(mensagem.DeliveryTag, multiple: false, requeue: false);
        }
    }
}