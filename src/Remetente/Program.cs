using RabbitMQ.Client;
using System.Text;

var factory = new ConnectionFactory { HostName = "localhost" };

await using var connection = await factory.CreateConnectionAsync();

await using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync("ola", durable: true, exclusive: false, autoDelete: false);

var texto = $"Pedido das {DateTime.Now:HH:mm:ss}";
var corpo = Encoding.UTF8.GetBytes(texto);

await channel.BasicPublishAsync(exchange: "", routingKey: "ola", body: corpo);

Console.WriteLine($"Enviada: {texto}");