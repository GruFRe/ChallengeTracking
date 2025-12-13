using System.Runtime.CompilerServices;
using ChallengeBackend.Models.Enums;

namespace ChallengeBackend.Models;

public class Challenge
{
    public Guid ChallengeId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public int Amount {get; set;}

    public Guid OwnerId {get; set;}
    public DateTime StartDate {get; set;}
    public DateTime EndDate {get; set;}
    
    // Properties FR006
    public Status Status {get; set; }
    public Visibility Visibility {get; set; }

    // Navigation Property for Membership and ProgressEntry
    public ICollection<Membership> Memberships {get; set;} = new List<Membership>();
    public ICollection<ProgressEntry> ProgressEntries {get; set;} = new List<ProgressEntry>();
}