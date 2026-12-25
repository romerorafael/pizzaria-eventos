using Pedidos.Aplicacao;

namespace Pedidos.Api;

public static class PedidosEndpoints
{
    public static void MapPedidos(this IEndpointRouteBuilder rotas)
    {
        rotas.MapPost("/pedidos", CriarAsync);
    }

    private static async Task<string> CriarAsync(NovoPedidoRequest request, CriarPedido criarPedido)
    {
        var pedido = await criarPedido.ExecutarAsync(request.Cliente, request.Sabor);

        return $"Pedido {pedido.Id} recebido: {pedido.Sabor} para {pedido.Cliente}";
    }
}