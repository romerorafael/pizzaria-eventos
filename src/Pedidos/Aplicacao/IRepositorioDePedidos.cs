using Contratos;
using Pedidos.Dominio;

namespace Pedidos.Aplicacao;

public interface IRepositorioDePedidos
{
    Task SalvarAsync(Pedido pedido, Evento<PedidoCriado> evento);
}