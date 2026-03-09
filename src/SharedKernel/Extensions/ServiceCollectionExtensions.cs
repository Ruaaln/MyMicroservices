using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Logging;

namespace SharedKernel.Extensions;

public static class ServiceCollectionExtensions
{

    public static IServiceCollection AddAppLogging(
        this IServiceCollection services,
        string serviceName)
    {
        services.AddSingleton<IAppLogger>(
            new NLogAppLogger(serviceName));

        return services;
    }
}
