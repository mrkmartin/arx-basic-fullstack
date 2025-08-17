using Microsoft.AspNetCore.Identity;

namespace CategoryAssignment.jwt;

public class JwtIdentity : IdentityUser
{
    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpiryTime { get; set; }
}