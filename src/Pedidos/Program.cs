using Mensageria.RabbitMq;
using Pedidos.Api;
using Pedidos.Aplicacao;
using Microsoft.EntityFrameworkCore;
using Pedidos.Infraestrutura;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

builder.Services.AddDbContext<PedidosDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Pedidos")));

await builder.Services.AddRabbitMqAsync(builder.Configuration.GetConnectionString("RabbitMq")!);

builder.Services.AddScoped<IRepositorioDePedidos, RepositorioDePedidos>();
builder.Services.AddScoped<CriarPedido>();

builder.Services.AddHostedService<PublicadorDeEventosPendentes>();

var app = builder.Build();

await app.AtualizarBancoAsync();

app.MapPedidos();

app.Run();