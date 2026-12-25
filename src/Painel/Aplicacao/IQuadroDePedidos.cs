using Painel.Dominio;

namespace Painel.Aplicacao;

public interface IQuadroDePedidos
{
    Task AtualizarAsync(PedidoNoPainel novo);

    Task<IReadOnlyCollection<PedidoNoPainel>> ListarAsync();
}