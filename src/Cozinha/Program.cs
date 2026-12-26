using Contratos;
using Cozinha.Aplicacao;
using Cozinha.Infraestrutura;
using Mensageria.RabbitMq;
using Mensageria.Postgres;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IForno, FornoSimulado>();

await builder.Services.AddRabbitMqAsync(builder.Configuration.GetConnectionString("RabbitMq")!);
await builder.Services.AddRegistroEmPostgresAsync(builder.Configuration.GetConnectionString("Cozinha")!);

builder.Services.AddConsumidorRabbitMq<PedidoCriado, PrepararPizza>("cozinha");

var host = builder.Build();

host.Run();