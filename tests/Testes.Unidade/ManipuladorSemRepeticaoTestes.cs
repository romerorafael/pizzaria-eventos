using Contratos;
using Mensageria;
using Microsoft.Extensions.Logging.Abstractions;
using Testes.Unidade.Falsos;

namespace Testes.Unidade;

public sealed class ManipuladorSemRepeticaoTestes
{
    private readonly Evento<PedidoCriado> _evento = new(Guid.NewGuid(), new PedidoCriado("Eco", "Calabresa"));

    [Fact]
    public async Task Ignora_o_evento_repetido()
    {
        var cozinha = new ManipuladorFalso();
        var semRepeticao = Criar(cozinha);

        await semRepeticao.ManipularAsync(_evento);
        await semRepeticao.ManipularAsync(_evento);

        Assert.Equal(1, cozinha.Chamadas);
    }

    [Fact]
    public async Task Tenta_de_novo_o_evento_que_falhou()
    {
        var cozinha = new ManipuladorFalso(falhas: 1);
        var semRepeticao = Criar(cozinha);

        await Assert.ThrowsAsync<InvalidOperationException>(() => semRepeticao.ManipularAsync(_evento));
        await semRepeticao.ManipularAsync(_evento);

        Assert.Equal(2, cozinha.Chamadas);
    }

    private static ManipuladorSemRepeticao<PedidoCriado> Criar(ManipuladorFalso cozinha)
    {
        return new ManipuladorSemRepeticao<PedidoCriado>(cozinha, new RegistroFalso(), NullLogger.Instance);
    }
}