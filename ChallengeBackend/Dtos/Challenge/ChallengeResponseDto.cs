using System.ComponentModel.DataAnnotations;
using ChallengeBackend.Models.Enums;

namespace ChallengeBackend.Dtos.Challenge;

// Annoteated Response with Best Practices = everything required
public record ChallengeResponseDto(

    [property: Required]
    Guid ChallengeId,

    [property: Required]
    Guid OwnerId,

    [property: Required, StringLength(100, MinimumLength = 3)]
    string Name,

    [property: Required, StringLength(10_000, MinimumLength = 5)]
    string Description,

    [property: Required, Range(1, 500)]
    int Amount,

    [property: Required]
    DateTime StartDate,

    [property: Required]
    DateTime EndDate,

    [property: Required]
    Status Status,

    [property: Required]
    Visibility Visibility
);