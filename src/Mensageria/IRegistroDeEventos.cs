namespace Mensageria;

public interface IRegistroDeEventos
{
    Task<bool> JaProcessadoAsync(Guid eventoId);

    Task RegistrarAsync(Guid eventoId);
}