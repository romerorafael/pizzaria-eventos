using Contratos;

namespace Mensageria;

public interface IPublicadorDeEventos
{
    Task PublicarAsync<TDados>(Evento<TDados> evento);
}