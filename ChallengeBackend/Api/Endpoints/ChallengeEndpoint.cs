using ChallengeBackend.Models.Enums;

namespace ChallengeBackend.Api.Endpoints;

public static class ChallengeEndpoint
{
    public static void ChallengeEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/challenges").WithTags("Challenges");
        
        group.MapGet("/", (Visibility visibility, Status status) =>
        {
            // Call Challenge Service FN here
        });
        
        // group.MapPost("/", ( <DtoHere>) =>
        // {
            // Call Challenge Service Fn here
        // });
    }
}