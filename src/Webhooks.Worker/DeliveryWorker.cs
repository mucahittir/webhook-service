namespace Webhooks.Worker;

/// <summary>
/// Polls the database for deliveries that are due and sends them to subscriber endpoints.
/// </summary>
public sealed class DeliveryWorker(ILogger<DeliveryWorker> logger) : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Delivery worker started, polling every {Interval}", PollInterval);

        using var timer = new PeriodicTimer(PollInterval);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                // Next step: claim due deliveries with FOR UPDATE SKIP LOCKED,
                // send them, and record the attempt result.
            }
        }
        catch (OperationCanceledException)
        {
            // Normal shutdown.
        }

        logger.LogInformation("Delivery worker stopped");
    }
}
