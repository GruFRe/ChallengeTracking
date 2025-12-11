namespace ChallengeBackend.Models;

public class ProgressEntry
{
    public Guid ProgressEntryId { get; set; } = Guid.NewGuid();

    // FK's
    public Guid UserId { get; set; }
    public Guid ChallengeId { get; set; }

    // Navigation Properties
    public User? User { get; set; }
    public Challenge? Challenge { get; set; }
}