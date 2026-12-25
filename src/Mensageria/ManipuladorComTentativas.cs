using Contratos;
using Microsoft.Extensions.Logging;

namespace Mensageria;

public sealed class ManipuladorComTentativas<TDados> : IManipuladorDeEvento<TDados>
{
    private static readonly TimeSpan[] Esperas =
    [
        TimeSpan.FromSeconds(1),
        TimeSpan.FromSeconds(2),
        TimeSpan.FromSeconds(4)
    ];

    private readonly IManipuladorDeEvento<TDados> _manipulador;
    private readonly ILogger _logger;

    public ManipuladorComTentativas(IManipuladorDeEvento<TDados> manipulador, ILogger logger)
    {
        _manipulador = manipulador;
        _logger = logger;
    }

    public async Task ManipularAsync(Evento<TDados> evento)
    {
        foreach (var espera in Esperas)
        {
            try
            {
                await _manipulador.ManipularAsync(evento);
                return;
            }
            catch (Exception erro)
            {
                _logger.LogWarning("{Erro}. Nova tentativa em {Segundos}s", erro.Message, espera.TotalSeconds);
                await Task.Delay(espera);
            }
        }

        await _manipulador.ManipularAsync(evento);
    }
}