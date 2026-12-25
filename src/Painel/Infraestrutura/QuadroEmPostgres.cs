using Npgsql;
using Painel.Aplicacao;
using Painel.Dominio;

namespace Painel.Infraestrutura;

public sealed class QuadroEmPostgres : IQuadroDePedidos
{
    private readonly NpgsqlDataSource _banco;

    public QuadroEmPostgres(NpgsqlDataSource banco)
    {
        _banco = banco;
    }

    public async Task CriarTabelaAsync()
    {
        await using var comando = _banco.CreateCommand(
            """
            CREATE TABLE IF NOT EXISTS quadro (
                pedido_id uuid PRIMARY KEY,
                cliente text NOT NULL,
                sabor text NOT NULL,
                situacao integer NOT NULL,
                criado_em timestamptz NOT NULL DEFAULT now()
            )
            """);

        await comando.ExecuteNonQueryAsync();
    }

    public async Task AtualizarAsync(PedidoNoPainel novo)
    {
        await using var comando = _banco.CreateCommand(
            """
            INSERT INTO quadro (pedido_id, cliente, sabor, situacao)
            VALUES ($1, $2, $3, $4)
            ON CONFLICT (pedido_id) DO UPDATE
            SET situacao = EXCLUDED.situacao
            WHERE quadro.situacao < EXCLUDED.situacao
            """);
        comando.Parameters.AddWithValue(novo.PedidoId);
        comando.Parameters.AddWithValue(novo.Cliente);
        comando.Parameters.AddWithValue(novo.Sabor);
        comando.Parameters.AddWithValue((int)novo.Situacao);

        await comando.ExecuteNonQueryAsync();
    }

    public async Task<IReadOnlyCollection<PedidoNoPainel>> ListarAsync()
    {
        await using var comando = _banco.CreateCommand(
            "SELECT pedido_id, cliente, sabor, situacao FROM quadro ORDER BY criado_em");
        await using var linhas = await comando.ExecuteReaderAsync();

        var pedidos = new List<PedidoNoPainel>();
        while (await linhas.ReadAsync())
        {
            pedidos.Add(new PedidoNoPainel(
                linhas.GetGuid(0),
                linhas.GetString(1),
                linhas.GetString(2),
                (SituacaoDoPedido)linhas.GetInt32(3)));
        }

        return pedidos;
    }
}