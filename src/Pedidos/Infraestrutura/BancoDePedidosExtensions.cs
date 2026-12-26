using Microsoft.EntityFrameworkCore;

namespace Pedidos.Infraestrutura;

public static class BancoDePedidosExtensions
{
    public static async Task AtualizarBancoAsync(this IHost app)
    {
        using var escopo = app.Services.CreateScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<PedidosDbContext>();

        await contexto.Database.MigrateAsync();
    }
}