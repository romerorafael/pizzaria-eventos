using System.Text.Json;
using Contratos;
using Mensageria;
using Microsoft.EntityFrameworkCore;

namespace Pedidos.Infraestrutura;

public sealed class PublicadorDeEventosPendentes : BackgroundService
{
    private static readonly TimeSpan Intervalo = TimeSpan.FromSeconds(1);

    private readonly IServiceScopeFactory _escopos;
    private readonly IPublicadorDeEventos _publicador;
    private readonly ILogger<PublicadorDeEventosPendentes> _logger;

    public PublicadorDeEventosPendentes(
        IServiceScopeFactory escopos,
        IPublicadorDeEventos publicador,
        ILogger<PublicadorDeEventosPendentes> logger)
    {
        _escopos = escopos;
        _publicador = publicador;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PublicarPendentesAsync();
            }
            catch (Exception erro)
            {
                _logger.LogWarning("Não consegui publicar: {Erro}. Tento de novo em instantes", erro.Message);
            }

            await Task.Delay(Intervalo, stoppingToken);
        }
    }

    private async Task PublicarPendentesAsync()
    {
        using var escopo = _escopos.CreateScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<PedidosDbContext>();

        var pendentes = await contexto.EventosPendentes
            .Where(pendente => pendente.PublicadoEm == null)
            .OrderBy(pendente => pendente.CriadoEm)
            .ToListAsync();

        foreach (var pendente in pendentes)
        {
            var evento = JsonSerializer.Deserialize<Evento<PedidoCriado>>(pendente.Conteudo, JsonSerializerOptions.Web)!;

            await _publicador.PublicarAsync(evento);

            pendente.MarcarComoPublicado();
            await contexto.SaveChangesAsync();
            _logger.LogInformation("Evento publicado: {Tipo} {Id}", evento.Tipo, evento.Id);
        }
    }
}