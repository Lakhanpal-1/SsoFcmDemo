namespace SsoFcmDemo.Contracts.Profile;

public sealed record UserProfileResponse(
    string? UserId,
    string? UserName,
    string? Email,
    IReadOnlyCollection<string> Roles);
