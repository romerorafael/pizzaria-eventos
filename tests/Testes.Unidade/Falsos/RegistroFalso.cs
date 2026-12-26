using Mensageria;

namespace Testes.Unidade.Falsos;

public sealed class RegistroFalso : IRegistroDeEventos
{
    private readonly HashSet<Guid> _processados = [];

    public Task<bool> JaProcessadoAsync(Guid eventoId)
    {
        return Task.FromResult(_processados.Contains(eventoId));
    }

    public Task RegistrarAsync(Guid eventoId)
    {
        _processados.Add(eventoId);

        return Task.CompletedTask;
    }
}