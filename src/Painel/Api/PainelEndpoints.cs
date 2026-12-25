using Painel.Aplicacao;

namespace Painel.Api;

public static class PainelEndpoints
{
    public static void MapPainel(this IEndpointRouteBuilder rotas)
    {
        rotas.MapGet("/pedidos", (QuadroDePedidos quadro) => quadro.Listar());
    }
}