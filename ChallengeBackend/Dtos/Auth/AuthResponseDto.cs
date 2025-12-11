// Dtos/Auth/AuthResponseDto.cs
namespace ChallengeBackend.Dtos.Auth;
 
public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
}