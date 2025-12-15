using Microsoft.AspNetCore.Mvc;

using ChallengeBackend.Models.Enums;
using ChallengeBackend.Applikation.Interfaces;
using ChallengeBackend.Dtos.Challenge;
using ChallengeBackend.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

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

        // Create an Endpoint for each Action (:start) seperatedly
        group.MapPost("/{id:guid}:start", [Authorize] async (
            Guid id,                                                // Route Parameter
            ClaimsPrincipal user,                                   // User object from Token
            [FromServices] IChallengeService challengeService       // own Services for Challenge Management
            ) =>
        {
            // Check for ID in Token
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);


            // early return
            if(userId == null) return Results.Unauthorized();

            if(Guid.TryParse(userId, out var parsedId)) return Results.BadRequest();
            
            // create new DTO with id and new status
            ChallengeUpdateDto updatedStatusDto = new(id, null, null,null, null, null, Status.Running, null);

            // Call updated Update FN
            var updateResult = await challengeService.UpdateAsync(
                id, 
                parsedId,
                updatedStatusDto
            );

            // Handle error return values accordingly
            if(updateResult.Status == ChallengeUpdateStatus.NotFound) return Results.NotFound(404);
            if(updateResult.Status == ChallengeUpdateStatus.Forbid) return Results.Forbid();

            // satisfy compiler while coding, pass in updated challenge
            return Results.Ok(updateResult.Data);
        });
    }
}