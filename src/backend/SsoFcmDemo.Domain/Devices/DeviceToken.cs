namespace SsoFcmDemo.Domain.Devices;

public sealed class DeviceToken
{
    public DeviceToken(string userId, string token, string? platform)
    {
        UserId = userId;
        Token = token;
        Platform = platform;
        RegisteredAtUtc = DateTimeOffset.UtcNow;
    }

    public string UserId { get; }

    public string Token { get; }

    public string? Platform { get; }

    public DateTimeOffset RegisteredAtUtc { get; }
}
