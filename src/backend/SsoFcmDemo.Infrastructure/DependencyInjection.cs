using Microsoft.Extensions.DependencyInjection;
using SsoFcmDemo.Application.Devices;
using SsoFcmDemo.Application.Notifications;
using SsoFcmDemo.Infrastructure.Devices;
using SsoFcmDemo.Infrastructure.Notifications;

namespace SsoFcmDemo.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IDeviceTokenStore, InMemoryDeviceTokenStore>();
        services.AddSingleton<IPushNotificationService, FirebaseFcmNotificationService>();

        return services;
    }
}
