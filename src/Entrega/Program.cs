using Contratos;
using Entrega.Aplicacao;
using Mensageria.RabbitMq;

var builder = Host.CreateApplicationBuilder(args);

await builder.Services.AddRabbitMqAsync("localhost");
builder.Services.AddConsumidorRabbitMq<PizzaPronta, EntregarPizza>("entrega");

var host = builder.Build();

host.Run();