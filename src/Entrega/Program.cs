using Contratos;
using Entrega.Aplicacao;
using Mensageria.RabbitMq;
using Mensageria.Postgres;

var builder = Host.CreateApplicationBuilder(args);

await builder.Services.AddRabbitMqAsync("localhost");
await builder.Services.AddRegistroEmPostgresAsync(builder.Configuration.GetConnectionString("Entrega")!);
builder.Services.AddConsumidorRabbitMq<PizzaPronta, EntregarPizza>("entrega");

var host = builder.Build();

host.Run();