namespace SsoFcmDemo.Contracts.Devices;

public sealed record RegisterDeviceTokenRequest(
    string DeviceToken,
    string? Platform);
