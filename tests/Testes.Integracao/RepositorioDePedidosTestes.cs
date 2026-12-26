using Contratos;
using Microsoft.EntityFrameworkCore;
using Pedidos.Dominio;
using Pedidos.Infraestrutura;
using Testes.Integracao.Ambiente;

namespace Testes.Integracao;

public sealed class RepositorioDePedidosTestes : IClassFixture<BancoDeTeste>
{
    private readonly BancoDeTeste _banco;

    public RepositorioDePedidosTestes(BancoDeTeste banco)
    {
        _banco = banco;
    }

    [Fact]
    public async Task Salva_o_pedido_junto_com_o_evento()
    {
        await using var contexto = CriarContexto();
        await contexto.Database.MigrateAsync();
        var pedido = new Pedido("Rui", "Portuguesa");
        var evento = new Evento<PedidoCriado>(pedido.Id, new PedidoCriado("Rui", "Portuguesa"));

        await new RepositorioDePedidos(contexto).SalvarAsync(pedido, evento);

        await using var conferencia = CriarContexto();
        var pendente = await conferencia.EventosPendentes.SingleAsync();
        Assert.Equal(pedido.Id, (await conferencia.Pedidos.SingleAsync()).Id);
        Assert.Equal(evento.Id, pendente.Id);
        Assert.Null(pendente.PublicadoEm);
    }

    private PedidosDbContext CriarContexto()
    {
        return new PedidosDbContext(
            new DbContextOptionsBuilder<PedidosDbContext>().UseNpgsql(_banco.Endereco).Options);
    }
}