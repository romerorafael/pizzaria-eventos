using Cozinha.Aplicacao;

namespace Cozinha.Infraestrutura;

public sealed class FornoSimulado : IForno
{
    private const string SaborQueQuebra = "Impossivel";
    private const string SaborTeimoso = "Teimosa";
    private const int FalhasDoTeimoso = 2;

    private static readonly TimeSpan TempoDePreparo = TimeSpan.FromSeconds(5);

    private int _falhas;

    public async Task AssarAsync(string sabor)
    {
        await Task.Delay(TempoDePreparo);

        if (sabor == SaborQueQuebra)
        {
            throw new InvalidOperationException($"O forno não conseguiu assar: {sabor}");
        }

        if (sabor == SaborTeimoso && _falhas < FalhasDoTeimoso)
        {
            _falhas++;
            throw new InvalidOperationException($"O forno apagou assando: {sabor}");
        }
    }
}