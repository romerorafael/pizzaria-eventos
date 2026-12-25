using Mensageria.RabbitMq;
using Pedidos.Api;
using Pedidos.Aplicacao;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
await builder.Services.AddRabbitMqAsync("localhost");
builder.Services.AddScoped<CriarPedido>();

var app = builder.Build();

app.MapPedidos();

app.Run("http://localhost:5100");