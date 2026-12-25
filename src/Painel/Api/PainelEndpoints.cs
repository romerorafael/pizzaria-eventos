using Painel.Aplicacao;

namespace Painel.Api;

public static class PainelEndpoints
{
    public static void MapPainel(this IEndpointRouteBuilder rotas)
    {
        rotas.MapGet("/pedidos", (IQuadroDePedidos quadro) => quadro.ListarAsync());
    }
}