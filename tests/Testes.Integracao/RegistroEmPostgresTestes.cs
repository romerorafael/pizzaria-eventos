using Mensageria.Postgres;
using Npgsql;
using Testes.Integracao.Ambiente;

namespace Testes.Integracao;

public sealed class RegistroEmPostgresTestes : IClassFixture<BancoDeTeste>
{
    private readonly BancoDeTeste _banco;

    public RegistroEmPostgresTestes(BancoDeTeste banco)
    {
        _banco = banco;
    }

    [Fact]
    public async Task Lembra_do_evento_depois_de_reiniciar()
    {
        var eventoId = Guid.NewGuid();
        var antes = await LigarAsync();
        await antes.RegistrarAsync(eventoId);

        var depois = await LigarAsync();

        Assert.True(await depois.JaProcessadoAsync(eventoId));
        Assert.False(await depois.JaProcessadoAsync(Guid.NewGuid()));
    }

    private async Task<RegistroEmPostgres> LigarAsync()
    {
        var registro = new RegistroEmPostgres(NpgsqlDataSource.Create(_banco.Endereco));
        await registro.CriarTabelaAsync();

        return registro;
    }
}