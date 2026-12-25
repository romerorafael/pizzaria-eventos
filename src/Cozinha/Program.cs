using Contratos;
using Cozinha.Aplicacao;
using Cozinha.Infraestrutura;
using Mensageria.RabbitMq;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IForno, FornoSimulado>();

await builder.Services.AddRabbitMqAsync("localhost");
builder.Services.AddConsumidorRabbitMq<PedidoCriado, PrepararPizza>("cozinha");

var host = builder.Build();

host.Run();