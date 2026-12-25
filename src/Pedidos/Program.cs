using Mensageria.RabbitMq;
using Pedidos.Api;
using Pedidos.Aplicacao;
using Microsoft.EntityFrameworkCore;
using Pedidos.Infraestrutura;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

builder.Services.AddDbContext<PedidosDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Pedidos")));

await builder.Services.AddRabbitMqAsync("localhost");

builder.Services.AddScoped<IRepositorioDePedidos, RepositorioDePedidos>();
builder.Services.AddScoped<CriarPedido>();

builder.Services.AddHostedService<PublicadorDeEventosPendentes>();

var app = builder.Build();

app.MapPedidos();

app.Run("http://localhost:5100");