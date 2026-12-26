using Contratos;
using Mensageria.Postgres;
using Mensageria.RabbitMq;
using Painel.Api;
using Painel.Aplicacao;
using Painel.Infraestrutura;

var builder = WebApplication.CreateBuilder(args);

var banco = builder.Configuration.GetConnectionString("Painel")!;
await builder.Services.AddQuadroEmPostgresAsync(banco);

await builder.Services.AddRabbitMqAsync(builder.Configuration.GetConnectionString("RabbitMq")!);
await builder.Services.AddRegistroEmPostgresAsync(banco);
builder.Services.AddConsumidorRabbitMq<PedidoCriado, AtualizarPainel>("painel-pedido-criado");
builder.Services.AddConsumidorRabbitMq<PizzaPronta, AtualizarPainel>("painel-pizza-pronta");
builder.Services.AddConsumidorRabbitMq<PedidoEntregue, AtualizarPainel>("painel-pedido-entregue");

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapPainel();

app.Run();