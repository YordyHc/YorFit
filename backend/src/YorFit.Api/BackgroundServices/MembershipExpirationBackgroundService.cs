using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using YorFit.Application.Contracts;

namespace YorFit.Api.BackgroundServices;

public sealed class MembershipExpirationBackgroundService(
    IServiceScopeFactory serviceScopeFactory,
    IHostEnvironment hostEnvironment,
    ILogger<MembershipExpirationBackgroundService> logger) : BackgroundService
{
    private static readonly TimeSpan IntervaloRevision = TimeSpan.FromMinutes(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (hostEnvironment.IsEnvironment("Testing"))
            return;

        using var timer = new PeriodicTimer(IntervaloRevision);

        do
        {
            try
            {
                await using var scope = serviceScopeFactory.CreateAsyncScope();
                var repository = scope.ServiceProvider.GetRequiredService<IMembershipRepository>();
                var cantidadVencida = await repository.VencerMembresiasVencidas(
                    DateTimeOffset.UtcNow,
                    stoppingToken);

                if (cantidadVencida > 0)
                {
                    logger.LogInformation(
                        "El proceso automático venció {Cantidad} membresías.",
                        cantidadVencida);
                }
            }
            catch (Exception exception) when (exception is DbException or DbUpdateException)
            {
                logger.LogError(
                    exception,
                    "No se pudieron actualizar las membresías vencidas. Se volverá a intentar en el siguiente ciclo.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
