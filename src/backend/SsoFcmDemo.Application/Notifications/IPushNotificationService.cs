namespace SsoFcmDemo.Application.Notifications;

public interface IPushNotificationService
{
    Task<IReadOnlyCollection<string>> SendAsync(
        IReadOnlyCollection<string> deviceTokens,
        string title,
        string body,
        CancellationToken cancellationToken);
}
