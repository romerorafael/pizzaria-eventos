using Mensageria.RabbitMq;

namespace Pedidos.Infraestrutura;

public static class PublicacaoDeEventosExtensions
{
    public static async Task AddPublicacaoDeEventosAsync(this IServiceCollection services, string? endereco)
    {
        if (string.IsNullOrWhiteSpace(endereco))
        {
            services.AddHostedService<AvisoDeMensageriaDesligada>();
            return;
        }

        await services.AddRabbitMqAsync(endereco);
        services.AddHostedService<PublicadorDeEventosPendentes>();
    }
}