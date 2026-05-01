namespace SsoFcmDemo.Contracts.Notifications;

public sealed record SendNotificationResponse(
    int RequestedDeviceCount,
    int SentCount,
    IReadOnlyCollection<string> MessageIds);
