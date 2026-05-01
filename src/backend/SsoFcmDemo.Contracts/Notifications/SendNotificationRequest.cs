namespace SsoFcmDemo.Contracts.Notifications;

public sealed record SendNotificationRequest(
    string Title,
    string Body,
    string? UserId);
