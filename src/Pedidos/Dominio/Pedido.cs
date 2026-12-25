namespace Pedidos.Dominio;

public sealed class Pedido
{
    public Pedido(string cliente, string sabor)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cliente);
        ArgumentException.ThrowIfNullOrWhiteSpace(sabor);

        Id = Guid.NewGuid();
        Cliente = cliente;
        Sabor = sabor;
    }

    public Guid Id { get; private init; }
    public string Cliente { get; private init; }
    public string Sabor { get; private init; }
}