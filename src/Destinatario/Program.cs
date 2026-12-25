using RabbitMQ.Client;
using System.Text;
using RabbitMQ.Client.Events;


var factory = new ConnectionFactory { HostName = "localhost" };

await using var connection = await factory.CreateConnectionAsync();

await using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync("ola", durable: true, exclusive: false, autoDelete: false);

var consumer = new AsyncEventingBasicConsumer(channel);

consumer.ReceivedAsync += (remetente, mensagem) =>
{
    var texto = Encoding.UTF8.GetString(mensagem.Body.Span);
    Console.WriteLine($"Recebida: {texto}");
    return Task.CompletedTask;
};

await channel.BasicConsumeAsync("ola", autoAck: true, consumer);

Console.WriteLine("Esperando mensagens. Aperte Enter para sair.");
Console.ReadLine();