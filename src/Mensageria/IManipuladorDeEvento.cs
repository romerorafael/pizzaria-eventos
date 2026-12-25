using Contratos;

namespace Mensageria;

public interface IManipuladorDeEvento<TDados>
{
    Task ManipularAsync(Evento<TDados> evento);
}