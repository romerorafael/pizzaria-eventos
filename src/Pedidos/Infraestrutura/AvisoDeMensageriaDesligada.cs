namespace Pedidos.Infraestrutura
{
    public sealed class AvisoDeMensageriaDesligada : IHostedService
    {
        private readonly ILogger<AvisoDeMensageriaDesligada> _logger;

        public AvisoDeMensageriaDesligada(ILogger<AvisoDeMensageriaDesligada> logger)
        {
            _logger = logger;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogWarning("Mensageria desligada: os eventos ficam guardados no banco.");
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
