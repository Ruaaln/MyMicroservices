namespace WorkerService.Config;

public class WorkerSettings
{
    public const string SectionName = "WorkerSettings";

    public int IntervalSeconds { get; set; } = 30;

    public string OrderServiceBaseUrl { get; set; } = "http://localhost:5000";
}
