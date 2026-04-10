using MassTransit;
using Notificacoes.Dominio.Contratos.Eventos;

namespace Notificacoes.Worker
{
    public class Worker : BackgroundService
    {
        public Worker()
        {
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}
