using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SsoFcmDemo.Application.Devices;
using SsoFcmDemo.Application.Notifications;
using SsoFcmDemo.Contracts.Notifications;

namespace SsoFcmDemo.API.Controllers;

[Authorize]
[ApiController]
[Route("api/notifications")]
public sealed class NotificationsController : ControllerBase
{
    private readonly IDeviceTokenStore _deviceTokenStore;
    private readonly IPushNotificationService _pushNotificationService;

    public NotificationsController(
        IDeviceTokenStore deviceTokenStore,
        IPushNotificationService pushNotificationService)
    {
        _deviceTokenStore = deviceTokenStore;
        _pushNotificationService = pushNotificationService;
    }

    [HttpPost("send")]
    public async Task<ActionResult<SendNotificationResponse>> Send(
        SendNotificationRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Body))
        {
            return BadRequest("Title and body are required.");
        }

        var devices = string.IsNullOrWhiteSpace(request.UserId)
            ? await _deviceTokenStore.GetAllAsync(cancellationToken)
            : await _deviceTokenStore.GetByUserAsync(request.UserId, cancellationToken);

        var deviceTokens = devices
            .Select(device => device.Token)
            .Distinct()
            .ToArray();

        var messageIds = await _pushNotificationService.SendAsync(
            deviceTokens,
            request.Title,
            request.Body,
            cancellationToken);

        return Ok(new SendNotificationResponse(
            deviceTokens.Length,
            messageIds.Count,
            messageIds));
    }
}
