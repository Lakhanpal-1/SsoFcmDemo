using System.Collections.Concurrent;
using SsoFcmDemo.Application.Devices;
using SsoFcmDemo.Domain.Devices;

namespace SsoFcmDemo.Infrastructure.Devices;

public sealed class InMemoryDeviceTokenStore : IDeviceTokenStore
{
    private readonly ConcurrentDictionary<string, DeviceToken> _tokens = new();

    public Task RegisterAsync(DeviceToken deviceToken, CancellationToken cancellationToken)
    {
        _tokens.AddOrUpdate(deviceToken.Token, deviceToken, (_, _) => deviceToken);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyCollection<DeviceToken>> GetByUserAsync(string userId, CancellationToken cancellationToken)
    {
        IReadOnlyCollection<DeviceToken> tokens = _tokens.Values
            .Where(token => token.UserId == userId)
            .ToArray();

        return Task.FromResult(tokens);
    }

    public Task<IReadOnlyCollection<DeviceToken>> GetAllAsync(CancellationToken cancellationToken)
    {
        IReadOnlyCollection<DeviceToken> tokens = _tokens.Values.ToArray();
        return Task.FromResult(tokens);
    }
}
