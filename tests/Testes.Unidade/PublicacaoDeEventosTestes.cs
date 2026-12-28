using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Pedidos.Infraestrutura;

namespace Testes.Unidade;

public sealed class PublicacaoDeEventosTestes
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task Sem_endereco_liga_so_o_aviso(string? endereco)
    {
        var services = new ServiceCollection();
        await services.AddPublicacaoDeEventosAsync(endereco);
        var servico = Assert.Single(services, s => s.ServiceType == typeof(IHostedService));
        Assert.Equal(typeof(AvisoDeMensageriaDesligada), servico.ImplementationType);
    }
}