using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;

namespace Mensageria.RabbitMq;

public static class RabbitMqServiceCollectionExtensions
{
    public static async Task AddRabbitMqAsync(this IServiceCollection services, string endereco)
    {
        var factory = new ConnectionFactory { HostName = endereco };
        var conexao = await factory.CreateConnectionAsync();

        services.AddSingleton<IConnection>(_ => conexao);
        services.AddSingleton<IPublicadorDeEventos, PublicadorRabbitMq>();
    }

    public static void AddConsumidorRabbitMq<TDados, TManipulador>(this IServiceCollection services, string fila)
    where TManipulador : class, IManipuladorDeEvento<TDados>
    {
        services.AddSingleton<IManipuladorDeEvento<TDados>, TManipulador>();
        services.AddHostedService(provider => new ConsumidorRabbitMq<TDados>(
            provider.GetRequiredService<IConnection>(),
            provider.GetRequiredService<IManipuladorDeEvento<TDados>>(),
            fila));
    }
}
