using Microsoft.AspNetCore.Identity;

namespace ChallengeBackend.Models;

// Inherits from Identity User Model
public class User: IdentityUser<Guid>
{
    // public Guid UserId { get; set; } = Guid.NewGuid();
    // public string EMail { get; set; } = String.Empty;
    // public string Password { get; set; } = String.Empty;
    public string Name { get; set; } = String.Empty;
    public DateTimeOffset CreatedAt {get; set;} = DateTimeOffset.UtcNow;

    // Connection from User to Membership
    // List of Memberships
    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    public ICollection<ProgressEntry> ProgressEntries {get; set;} = new List<ProgressEntry>();
}