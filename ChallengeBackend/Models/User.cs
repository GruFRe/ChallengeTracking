namespace ChallengeBackend.Models;

public class User
{
    public Guid UserId { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = String.Empty;
    public string EMail { get; set; } = String.Empty;
    public string Password { get; set; } = String.Empty;

    // Connection from User to Membership
    // List of Memberships
    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    public ICollection<ProgressEntry> ProgressEntries {get; set;} = new List<ProgressEntry>();
}