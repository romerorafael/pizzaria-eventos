using Contratos;
using Microsoft.Extensions.Logging;

namespace Mensageria;

public sealed class ManipuladorSemRepeticao<TDados> : IManipuladorDeEvento<TDados>
{
    private readonly IManipuladorDeEvento<TDados> _manipulador;
    private readonly IRegistroDeEventos _registro;
    private readonly ILogger _logger;

    public ManipuladorSemRepeticao(
        IManipuladorDeEvento<TDados> manipulador,
        IRegistroDeEventos registro,
        ILogger logger)
    {
        _manipulador = manipulador;
        _registro = registro;
        _logger = logger;
    }

    public async Task ManipularAsync(Evento<TDados> evento)
    {
        if (await _registro.JaProcessadoAsync(evento.Id))
        {
            _logger.LogWarning("Evento repetido ignorado: {Tipo} {Id}", evento.Tipo, evento.Id);
            return;
        }

        await _manipulador.ManipularAsync(evento);
        await _registro.RegistrarAsync(evento.Id);
    }
}