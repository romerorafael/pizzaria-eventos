using Pedidos.Api;
using Pedidos.Aplicacao;
using Microsoft.EntityFrameworkCore;
using Pedidos.Infraestrutura;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

await builder.Services.AddPublicacaoDeEventosAsync(endereco: builder.Configuration.GetConnectionString("RabbitMq"));

builder.Services.AddDbContext<PedidosDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Pedidos")));

builder.Services.AddScoped<IRepositorioDePedidos, RepositorioDePedidos>();
builder.Services.AddScoped<CriarPedido>();


var app = builder.Build();

await app.AtualizarBancoAsync();

app.MapPedidos();

app.Run();