using System.Text.Json.Serialization;

namespace Painel.Dominio;

[JsonConverter(typeof(JsonStringEnumConverter<SituacaoDoPedido>))]
public enum SituacaoDoPedido
{
    NaCozinha = 1,
    SaiuParaEntrega = 2,
    Entregue = 3
}