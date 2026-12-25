using Contratos;
using RabbitMQ.Client;
using System.Text.Json;

namespace Mensageria.RabbitMq;

public sealed class PublicadorRabbitMq : IPublicadorDeEventos
{
    internal const string Exchange = "pizzaria";

    private static readonly CreateChannelOptions ComConfirmacao = new(
        publisherConfirmationsEnabled: true,
        publisherConfirmationTrackingEnabled: true);

    private readonly IConnection _conexao;

    public PublicadorRabbitMq(IConnection conexao)
    {
        _conexao = conexao;
    }

    public async Task PublicarAsync<TDados>(Evento<TDados> evento)
    {
        await using var canal = await _conexao.CreateChannelAsync(ComConfirmacao);
        await canal.ExchangeDeclareAsync(Exchange, ExchangeType.Topic, durable: true);

        var corpo = JsonSerializer.SerializeToUtf8Bytes(evento, JsonSerializerOptions.Web);
        var propriedades = new BasicProperties { Persistent = true };

        await canal.BasicPublishAsync(
            exchange: Exchange,
            routingKey: evento.Tipo,
            mandatory: false,
            basicProperties: propriedades,
            body: corpo);
    }

}
