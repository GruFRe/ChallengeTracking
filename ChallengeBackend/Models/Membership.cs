using ChallengeBackend.Models.Enums;
using Microsoft.AspNetCore.Components.Routing;

namespace ChallengeBackend.Models;

public class Membership
{
    public Guid MembershipId { get; set; } = Guid.NewGuid();

    // FK
    public Guid UserId { get; set; }
    public Guid ChallengeId { get; set; }


    //Navigation Properties for DB Relationship
    public User? User { get; set; }
    public Challenge? Challenge { get; set; }

    // additional stuff like added, progress, ....
    public DateTime StartedAt {get; set;} = DateTime.Now;
    public int Amount {get; set;}

    public Status Status {get; set;}
    public DateTime JoinedAt {get; set;}
}