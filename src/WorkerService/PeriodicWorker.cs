using SharedKernel.Logging;
using WorkerService.Config;
using WorkerService.Jobs;
namespace WorkerService;
public class PeriodicWorker : BackgroundService
{
    private readonly IAppLogger _logger;
    private readonly WorkerSettings _settings;
    private readonly OrderSyncJob _job;
    public PeriodicWorker(IAppLogger logger, WorkerSettings settings, OrderSyncJob job)
    {
        _logger = logger;
        _settings = settings;
        _job = job;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.Info($"PeriodicWorker başladı. Interval: {_settings.IntervalSeconds} saniyə.");
        while (!stoppingToken.IsCancellationRequested)
        {
            await _job.ExecuteAsync(stoppingToken);
            _logger.Debug($"Növbəti işə salınma {_settings.IntervalSeconds} saniyə sonra...");
            await Task.Delay(
                TimeSpan.FromSeconds(_settings.IntervalSeconds),
                stoppingToken);
        }
        _logger.Info("PeriodicWorker dayandırıldı.");
    }
    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.Warning("PeriodicWorker bağlanır...");
        await base.StopAsync(cancellationToken);
    }
}