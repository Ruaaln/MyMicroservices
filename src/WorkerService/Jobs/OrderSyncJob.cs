using SharedKernel.Logging;
using WorkerService.Config;

namespace WorkerService.Jobs;


public class OrderSyncJob
{
    private readonly IAppLogger _logger;
    private readonly WorkerSettings _settings;
    private readonly HttpClient _httpClient;

    public OrderSyncJob(IAppLogger logger, WorkerSettings settings, HttpClient httpClient)
    {
        _logger = logger;
        _settings = settings;
        _httpClient = httpClient;
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        _logger.Info("OrderSyncJob baslatıldı.");

        try
        {
            var url = $"{_settings.OrderServiceBaseUrl}/api/orders";
            _logger.Debug($"OrderService isteg gonderilir → {url}");

            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.Info($"OrderService geri donus: {content.Length} simvol.");
            }
            else
            {
                _logger.Warning($"ugursuz emelyat: {(int)response.StatusCode} {response.ReasonPhrase}");
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.Error("OrderService elcatan deyil.", ex);
        }
        catch (TaskCanceledException)
        {
            _logger.Warning("OrderSyncJob legv edildi(CancellationToken).");
        }

        _logger.Info("OrderSyncJob tamamlandı.");
    }
}
