using System.Text.Json;
using Contratos;
using Pedidos.Aplicacao;
using Pedidos.Dominio;

namespace Pedidos.Infraestrutura;

public sealed class RepositorioDePedidos : IRepositorioDePedidos
{
    private readonly PedidosDbContext _contexto;

    public RepositorioDePedidos(PedidosDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task SalvarAsync(Pedido pedido, Evento<PedidoCriado> evento)
    {
        var conteudo = JsonSerializer.Serialize(evento, JsonSerializerOptions.Web);

        _contexto.Pedidos.Add(pedido);
        _contexto.EventosPendentes.Add(new EventoPendente(evento.Id, conteudo));
        await _contexto.SaveChangesAsync();
    }
}