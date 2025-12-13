using Microsoft.AspNetCore.Mvc;

using ChallengeBackend.Models.Enums;
using ChallengeBackend.Applikation.Interfaces;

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
            if(results == null) return Results.BadRequest(401);

            if(visibility.HasValue) results = results.Where(r => r.Visibility == visibility );
            if(status.HasValue) results = results.Where(r => r.Status == status);
            return Results.Ok(results);
        });
        
        // group.MapPost("/", ( <DtoHere>) =>
        // {
            // Call Challenge Service Fn here
        // });
    }
}