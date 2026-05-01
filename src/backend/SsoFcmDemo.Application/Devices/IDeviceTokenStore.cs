using SsoFcmDemo.Domain.Devices;

namespace SsoFcmDemo.Application.Devices;

public interface IDeviceTokenStore
{
    Task RegisterAsync(DeviceToken deviceToken, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<DeviceToken>> GetByUserAsync(string userId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<DeviceToken>> GetAllAsync(CancellationToken cancellationToken);
}
