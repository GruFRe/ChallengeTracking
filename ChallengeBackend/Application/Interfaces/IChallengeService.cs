using ChallengeBackend.Dtos.Challenge;
using ChallengeBackend.Models;

namespace ChallengeBackend.Applikation.Interfaces;

public interface IChallengeService
{
    // Define Methods here, add Implementation in real service for easier maintainability/swappability
    // use DTO's as arguments or return values
    Task<IEnumerable<ChallengeResponseDto>> ListAsync();
    Task<ChallengeResponseDto?> GetAsync(Guid id);
    Task<ChallengeResponseDto> CreateAsync(ChallengeCreateDto dto);
    Task<ChallengeResponseDto?> UpdateAsync(Guid id, ChallengeUpdateDto dto);
    Task<bool?> DeleteAsync( Guid id);
}