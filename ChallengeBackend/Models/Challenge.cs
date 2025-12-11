using System.Runtime.CompilerServices;

namespace ChallengeBackend.Models;

public class Challenge
{
    public Guid ChallengeId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public int Amount {get; set;}
    
    // Properties FR006
    public bool Status {get; set; }= false;
    public bool Visibility {get; set; }= false;

    // Navigation Property for Membership and ProgressEntry
    public ICollection<Membership> Memberships {get; set;} = new List<Membership>();
    public ICollection<ProgressEntry> ProgressEntries {get; set;} = new List<ProgressEntry>();
}