using System.ComponentModel.DataAnnotations;

namespace Pedidos.Api;

public sealed record NovoPedidoRequest(
    [Required(ErrorMessage = "Informe o cliente.")] string Cliente,
    [Required(ErrorMessage = "Informe o sabor.")] string Sabor);