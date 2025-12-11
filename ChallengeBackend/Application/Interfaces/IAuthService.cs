// Services/Interfaces/IAuthService.cs
using ChallengeBackend.Dtos.Auth;
 
namespace ChallengeBackend.Applikation.Interfaces;
 
public interface IAuthService
{
    Task<(bool Success, IEnumerable<object> Errors)> RegisterAsync(RegisterRequestDto request);
    Task<AuthResponseDto?> LoginAsync(LoginRequestDto request);
    Task<object?> GetCurrentUserAsync(string userId);
}