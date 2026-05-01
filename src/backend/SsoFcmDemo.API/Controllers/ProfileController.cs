using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SsoFcmDemo.Contracts.Profile;

namespace SsoFcmDemo.API.Controllers;

[Authorize]
[ApiController]
[Route("api/profile")]
public sealed class ProfileController : ControllerBase
{
    [HttpGet("me")]
    public ActionResult<UserProfileResponse> Me()
    {
        var roles = User.Claims
            .Where(claim => claim.Type is ClaimTypes.Role or "role" or "roles")
            .Select(claim => claim.Value)
            .Distinct()
            .ToArray();

        return Ok(new UserProfileResponse(
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub"),
            User.Identity?.Name,
            User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue("email"),
            roles));
    }
}
