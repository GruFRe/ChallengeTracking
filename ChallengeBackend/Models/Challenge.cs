using System.Runtime.CompilerServices;

namespace ChallengeBackend.Models;

public class Challenge
{
    public Guid ChallengeId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    
    // Property for Public availability
    public bool open = false;

    // Navigation Property for Membership and ProgressEntry once finished
    public ICollection<Membership> Memberships = new List<Membership>();

}