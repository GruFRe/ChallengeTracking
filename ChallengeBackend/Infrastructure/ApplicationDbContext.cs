using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using ChallengeBackend.Models;

namespace ChallengeBackend.Infrastructure;

// Now Inherits from IdentityDbCOntext
public class ApplicationDbContext: IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}

    public DbSet<Challenge> Challenges => Set<Challenge>();
    public DbSet<Membership> Membserships => Set<Membership>();
    public DbSet<ProgressEntry> ProgressEntries => Set<ProgressEntry>();
}