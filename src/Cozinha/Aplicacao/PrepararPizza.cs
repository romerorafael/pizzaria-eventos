using Contratos;
using Mensageria;

namespace Cozinha.Aplicacao;

public sealed class PrepararPizza : IManipuladorDeEvento<PedidoCriado>
{
    private static readonly TimeSpan TempoDePreparo = TimeSpan.FromSeconds(5);

    private readonly ILogger<PrepararPizza> _logger;

    public PrepararPizza(ILogger<PrepararPizza> logger)
    {
        _logger = logger;
    }

    public async Task ManipularAsync(Evento<PedidoCriado> evento)
    {
        _logger.LogInformation("Preparando {Sabor} para {Cliente}", evento.Dados.Sabor, evento.Dados.Cliente);

        await Task.Delay(TempoDePreparo);

        _logger.LogInformation("Pizza pronta: {Sabor} para {Cliente}", evento.Dados.Sabor, evento.Dados.Cliente);
    }
}