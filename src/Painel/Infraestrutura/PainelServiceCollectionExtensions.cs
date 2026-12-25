using Npgsql;
using Painel.Aplicacao;

namespace Painel.Infraestrutura;

public static class PainelServiceCollectionExtensions
{
    public static async Task AddQuadroEmPostgresAsync(this IServiceCollection services, string endereco)
    {
        var quadro = new QuadroEmPostgres(NpgsqlDataSource.Create(endereco));
        await quadro.CriarTabelaAsync();

        services.AddSingleton<IQuadroDePedidos>(quadro);
    }
}