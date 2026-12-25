using Contratos;
using Mensageria.RabbitMq;
using Painel.Api;
using Painel.Aplicacao;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<QuadroDePedidos>();

await builder.Services.AddRabbitMqAsync("localhost");
builder.Services.AddConsumidorRabbitMq<PedidoCriado, AtualizarPainel>("painel-pedido-criado");
builder.Services.AddConsumidorRabbitMq<PizzaPronta, AtualizarPainel>("painel-pizza-pronta");
builder.Services.AddConsumidorRabbitMq<PedidoEntregue, AtualizarPainel>("painel-pedido-entregue");

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapPainel();

app.Run("http://localhost:5200");