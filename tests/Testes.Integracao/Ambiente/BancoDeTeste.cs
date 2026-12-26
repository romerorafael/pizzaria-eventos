using Testcontainers.PostgreSql;

namespace Testes.Integracao.Ambiente;

public sealed class BancoDeTeste : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public string Endereco => _postgres.GetConnectionString();

    public Task InitializeAsync()
    {
        return _postgres.StartAsync();
    }

    public Task DisposeAsync()
    {
        return _postgres.DisposeAsync().AsTask();
    }
}