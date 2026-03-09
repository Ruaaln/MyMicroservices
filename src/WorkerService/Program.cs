using WorkerService;
using WorkerService.Jobs;
using WorkerService.Config;
using SharedKernel.Extensions;

var builder = Host.CreateApplicationBuilder(args);

var workerSettings = builder.Configuration
    .GetSection(WorkerSettings.SectionName)
    .Get<WorkerSettings>() ?? new WorkerSettings();

builder.Services.AddAppLogging("WorkerService");
builder.Services.AddSingleton(workerSettings);
builder.Services.AddHttpClient<OrderSyncJob>();
builder.Services.AddTransient<OrderSyncJob>();

builder.Services.AddHostedService<PeriodicWorker>();

var host = builder.Build();
host.Run();
