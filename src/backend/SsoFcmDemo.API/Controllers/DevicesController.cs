using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SsoFcmDemo.Application.Devices;
using SsoFcmDemo.Contracts.Devices;
using SsoFcmDemo.Domain.Devices;

namespace SsoFcmDemo.API.Controllers;

[Authorize]
[ApiController]
[Route("api/devices")]
public sealed class DevicesController : ControllerBase
{
    private readonly IDeviceTokenStore _deviceTokenStore;

    public DevicesController(IDeviceTokenStore deviceTokenStore)
    {
        _deviceTokenStore = deviceTokenStore;
    }

    [HttpPost("register-token")]
    public async Task<IActionResult> RegisterToken(
        RegisterDeviceTokenRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.DeviceToken))
        {
            return BadRequest("Device token is required.");
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new InvalidOperationException("Authenticated user has no subject claim.");

        await _deviceTokenStore.RegisterAsync(
            new DeviceToken(userId, request.DeviceToken.Trim(), request.Platform),
            cancellationToken);

        return NoContent();
    }
}
