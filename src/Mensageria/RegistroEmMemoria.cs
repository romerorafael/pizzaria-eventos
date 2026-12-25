using System.Collections.Concurrent;

namespace Mensageria;

public sealed class RegistroEmMemoria : IRegistroDeEventos
{
    private readonly ConcurrentDictionary<Guid, DateTimeOffset> _processados = new();

    public Task<bool> JaProcessadoAsync(Guid eventoId)
    {
        return Task.FromResult(_processados.ContainsKey(eventoId));
    }

    public Task RegistrarAsync(Guid eventoId)
    {
        _processados[eventoId] = DateTimeOffset.UtcNow;

        return Task.CompletedTask;
    }
}