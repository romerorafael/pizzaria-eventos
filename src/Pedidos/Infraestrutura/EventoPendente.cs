namespace Pedidos.Infraestrutura;

public sealed class EventoPendente
{
    public EventoPendente(Guid id, string conteudo)
    {
        Id = id;
        Conteudo = conteudo;
        CriadoEm = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private init; }
    public string Conteudo { get; private init; }
    public DateTimeOffset CriadoEm { get; private init; }
    public DateTimeOffset? PublicadoEm { get; private set; }

    public void MarcarComoPublicado()
    {
        PublicadoEm = DateTimeOffset.UtcNow;
    }
}