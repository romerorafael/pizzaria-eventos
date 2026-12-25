using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Mensageria.Postgres;

public static class PostgresServiceCollectionExtensions
{
    public static async Task AddRegistroEmPostgresAsync(this IServiceCollection services, string endereco)
    {
        var registro = new RegistroEmPostgres(NpgsqlDataSource.Create(endereco));
        await registro.CriarTabelaAsync();

        services.AddSingleton<IRegistroDeEventos>(registro);
    }
}