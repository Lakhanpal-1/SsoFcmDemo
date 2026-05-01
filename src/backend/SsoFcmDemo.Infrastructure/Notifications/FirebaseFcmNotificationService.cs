using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SsoFcmDemo.Application.Notifications;

namespace SsoFcmDemo.Infrastructure.Notifications;

public sealed class FirebaseFcmNotificationService : IPushNotificationService
{
    private readonly ILogger<FirebaseFcmNotificationService> _logger;
    private readonly string? _serviceAccountPath;

    public FirebaseFcmNotificationService(
        IConfiguration configuration,
        ILogger<FirebaseFcmNotificationService> logger)
    {
        _logger = logger;
        _serviceAccountPath = configuration["Firebase:ServiceAccountPath"];
    }

    public async Task<IReadOnlyCollection<string>> SendAsync(
        IReadOnlyCollection<string> deviceTokens,
        string title,
        string body,
        CancellationToken cancellationToken)
    {
        if (deviceTokens.Count == 0)
        {
            return Array.Empty<string>();
        }

        if (!EnsureFirebaseApp())
        {
            var demoIds = deviceTokens
                .Select((_, index) => $"demo-message-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}-{index + 1}")
                .ToArray();

            _logger.LogWarning("Firebase service account is not configured. Returning demo message ids.");
            return demoIds;
        }

        var message = new MulticastMessage
        {
            Tokens = deviceTokens.ToArray(),
            Notification = new Notification
            {
                Title = title,
                Body = body
            }
        };

        var response = await FirebaseMessaging.DefaultInstance
            .SendEachForMulticastAsync(message, cancellationToken);

        return response.Responses
            .Where(result => result.IsSuccess && result.MessageId is not null)
            .Select(result => result.MessageId!)
            .ToArray();
    }

    private bool EnsureFirebaseApp()
    {
        if (FirebaseApp.DefaultInstance is not null)
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(_serviceAccountPath) || !File.Exists(_serviceAccountPath))
        {
            return false;
        }

        FirebaseApp.Create(new AppOptions
        {
            Credential = GoogleCredential.FromFile(_serviceAccountPath)
        });

        return true;
    }
}
