using System.ComponentModel.DataAnnotations;
using ChallengeBackend.Models.Enums;

namespace ChallengeBackend.Dtos.Challenge;

// Annoteated Response with Best Practices = everything optional except ID for referencing single Challenge
public record ChallengeUpdateDto(

    [property: Required]
    Guid ChallengeId,

    string? Name,
    string? Description,
    int? Amount,
    DateTime? StartDate,
    DateTime? EndDate,
    Status? Status,
    Visibility? Visibility
);