using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using Microsoft.Extensions.Logging;

namespace Mensageria.RabbitMq;

public static class RabbitMqServiceCollectionExtensions
{
    public static async Task AddRabbitMqAsync(this IServiceCollection services, string endereco)
    {
        var factory = new ConnectionFactory { HostName = endereco };
        var conexao = await factory.CreateConnectionAsync();

        services.AddSingleton<IConnection>(_ => conexao);
        services.AddSingleton<IPublicadorDeEventos, PublicadorRabbitMq>();
        services.AddSingleton<IRegistroDeEventos, RegistroEmMemoria>();
    }

    public static void AddConsumidorRabbitMq<TDados, TManipulador>(this IServiceCollection services, string fila)
    where TManipulador : class, IManipuladorDeEvento<TDados>
    {
        services.AddSingleton<TManipulador>();
        services.AddHostedService(provider =>
        {
            var logger = provider.GetRequiredService<ILogger<TManipulador>>();
            var registro = provider.GetRequiredService<IRegistroDeEventos>();

            var comTentativas = new ManipuladorComTentativas<TDados>(provider.GetRequiredService<TManipulador>(), logger);
            var semRepeticao = new ManipuladorSemRepeticao<TDados>(comTentativas, registro, logger);

            return new ConsumidorRabbitMq<TDados>(provider.GetRequiredService<IConnection>(), semRepeticao, logger, fila);
        });
    }
}
