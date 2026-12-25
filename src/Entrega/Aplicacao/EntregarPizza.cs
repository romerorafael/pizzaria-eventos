using Contratos;
using Mensageria;

namespace Entrega.Aplicacao;

public sealed class EntregarPizza : IManipuladorDeEvento<PizzaPronta>
{
    private static readonly TimeSpan TempoDeEntrega = TimeSpan.FromSeconds(15);

    private readonly IPublicadorDeEventos _publicador;  
    private readonly ILogger<EntregarPizza> _logger;

    public EntregarPizza(IPublicadorDeEventos publicador, ILogger<EntregarPizza> logger)
    {
        _publicador = publicador;
        _logger = logger;
    }

    public async Task ManipularAsync(Evento<PizzaPronta> evento)
    {
        _logger.LogInformation("Saiu para entrega: {Sabor} para {Cliente}", evento.Dados.Sabor, evento.Dados.Cliente);

        await Task.Delay(TempoDeEntrega);

        var dados = new PedidoEntregue(evento.Dados.Cliente, evento.Dados.Sabor);
        await _publicador.PublicarAsync(new Evento<PedidoEntregue>(evento.PedidoId, dados));

        _logger.LogInformation("Entregue: {Sabor} para {Cliente}", evento.Dados.Sabor, evento.Dados.Cliente);
    }
}