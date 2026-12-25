namespace Contratos;

public sealed record Evento<TDados>(Guid PedidoId, TDados Dados)
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Tipo { get; init; } = typeof(TDados).Name;
    public int Versao { get; init; } = 1;
    public DateTimeOffset OcorridoEm { get; init; } = DateTimeOffset.UtcNow;
}