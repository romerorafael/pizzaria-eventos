using Npgsql;

namespace Mensageria.Postgres;

public sealed class RegistroEmPostgres : IRegistroDeEventos
{
    private readonly NpgsqlDataSource _banco;

    public RegistroEmPostgres(NpgsqlDataSource banco)
    {
        _banco = banco;
    }

    public async Task CriarTabelaAsync()
    {
        await using var comando = _banco.CreateCommand(
            """
            CREATE TABLE IF NOT EXISTS eventos_processados (
                id uuid PRIMARY KEY,
                processado_em timestamptz NOT NULL DEFAULT now()
            )
            """);

        await comando.ExecuteNonQueryAsync();
    }

    public async Task<bool> JaProcessadoAsync(Guid eventoId)
    {
        await using var comando = _banco.CreateCommand(
            "SELECT EXISTS (SELECT 1 FROM eventos_processados WHERE id = $1)");
        comando.Parameters.AddWithValue(eventoId);

        return (bool)(await comando.ExecuteScalarAsync())!;
    }

    public async Task RegistrarAsync(Guid eventoId)
    {
        await using var comando = _banco.CreateCommand(
            "INSERT INTO eventos_processados (id) VALUES ($1) ON CONFLICT DO NOTHING");
        comando.Parameters.AddWithValue(eventoId);

        await comando.ExecuteNonQueryAsync();
    }
}