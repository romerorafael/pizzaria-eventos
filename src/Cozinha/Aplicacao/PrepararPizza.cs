using Contratos;
using Mensageria;

namespace Cozinha.Aplicacao;

public sealed class PrepararPizza : IManipuladorDeEvento<PedidoCriado>
{
    private static readonly TimeSpan TempoDePreparo = TimeSpan.FromSeconds(5);

    private readonly IPublicadorDeEventos _publicador;  
    private readonly ILogger<PrepararPizza> _logger;

    public PrepararPizza(IPublicadorDeEventos publicador, ILogger<PrepararPizza> logger)
    {
        _publicador = publicador;
        _logger = logger;
    }

    public async Task ManipularAsync(Evento<PedidoCriado> evento)
    {
        _logger.LogInformation("Preparando {Sabor} para {Cliente}", evento.Dados.Sabor, evento.Dados.Cliente);

        await Task.Delay(TempoDePreparo);

        var dados = new PizzaPronta(evento.Dados.Cliente, evento.Dados.Sabor);
        await _publicador.PublicarAsync(new Evento<PizzaPronta>(evento.PedidoId, dados));

        _logger.LogInformation("Pizza pronta: {Sabor} para {Cliente}", evento.Dados.Sabor, evento.Dados.Cliente);
    }
}