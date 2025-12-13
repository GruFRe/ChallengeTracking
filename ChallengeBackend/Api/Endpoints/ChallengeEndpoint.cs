using Microsoft.AspNetCore.Mvc;

using ChallengeBackend.Models.Enums;
using ChallengeBackend.Applikation.Interfaces;
using ChallengeBackend.Dtos.Challenge;
using ChallengeBackend.Models;

namespace ChallengeBackend.Api.Endpoints;

public static class ChallengeEndpoint
{
    public static void ChallengeEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/challenges").WithTags("Challenges");
        
        group.MapGet("/", async (Visibility? visibility, Status? status, [FromServices] IChallengeService challengeService) =>
        {
            // Call Challenge Service FN here
            var results = await challengeService.ListAsync();

            // early return
            if(results == null) return Results.BadRequest(400);

            if(visibility.HasValue) results = results.Where(r => r.Visibility == visibility );
            if(status.HasValue) results = results.Where(r => r.Status == status);
            return Results.Ok(results);
        })
        .Produces<IEnumerable<ChallengeResponseDto>>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest);      // RFC7807 -> FR012
        
        group.MapPost("/", async ( ChallengeCreateDto dto, [FromServices] IChallengeService challengeService) =>
        {
           // Call Challenge Service Fn here to add Item
           var result = await challengeService.CreateAsync(dto);

           if(result == null) return Results.BadRequest(400);
           // return
           return Results.Ok(result);
        })
        .WithValidation<ChallengeCreateDto>()
        .Produces<ChallengeResponseDto>()
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}