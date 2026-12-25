using Contratos;
using Cozinha.Aplicacao;
using Mensageria.RabbitMq;

var builder = Host.CreateApplicationBuilder(args);

await builder.Services.AddRabbitMqAsync("localhost");
builder.Services.AddConsumidorRabbitMq<PedidoCriado, PrepararPizza>("cozinha");

var host = builder.Build();

host.Run();