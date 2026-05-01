using Microsoft.Extensions.DependencyInjection;

namespace SsoFcmDemo.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services;
    }
}
