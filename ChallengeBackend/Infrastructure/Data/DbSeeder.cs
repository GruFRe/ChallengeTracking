using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using ChallengeBackend.Models;
using ChallengeBackend.Models.Enums;

namespace ChallengeBackend.Infrastructure.Data;

public class DbSeeder
{
    // VAriabel dor DB
    private readonly ApplicationDbContext _db;
    private readonly UserManager<User> _userManager;
    
    // COnstructor wich assigns passed in DB to internal _DB
    public DbSeeder(ApplicationDbContext db, UserManager<User> userManager)
    {
        _db = db;
        _userManager = userManager;
    }
    // Actual Seeder FN
    public async Task SeedAsync(CancellationToken ct = default)
    {
        // Check if DB is there
        await _db.Database.MigrateAsync(ct);

        // IF EMPTY Seed Users with Usermanager because  of Identity Authentication
        if(!await _db.Users.AnyAsync(ct))
        {
            // DO WOTH USERMANAGER BECAUSE OF IDENTITY AUTH STUFF
            var userOne = new User {UserName = "test@test.test", Email = "test@test.test", Name = "TestUserTwo"};
            await _userManager.CreateAsync(userOne, "Testpass123!");

            var userTwo = new User {UserName = "testy@test.test", Email = "testy@test.test", Name = "TestUserTwo"};
            await _userManager.CreateAsync(userTwo, "Testpass123?");
        }

        // If empty seed challenges
        if(!await _db.Challenges.AnyAsync(ct))
        {
            // Get UserID from newly created Users to assign them
            var users = _db.Users.ToArray();
            if (users.Length < 2) return; // Sicherstellen, dass genug User existieren

            // Challenge anlegen
            var challengeOne = new Challenge 
            {
                Name = "Test Challenge", 
                Description = "Testing the seeding", 
                Amount = 3, 
                OwnerId = users[0].Id, // Assign first User as Owner of Challenge
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(3),
                Status = Status.Open,
                Visibility = Visibility.Public
            };

            // Memberships hinzufügen
            var membershipOwner = new Membership
            {
                UserId = users[0].Id,
                Challenge = challengeOne,
                Amount = 3,
                Status = Status.Open,
                JoinedAt = DateTime.Now,
                StartedAt = DateTime.Now
            };
            var membershipMember = new Membership
            {
                UserId = users[1].Id,
                Challenge = challengeOne,
                Amount = 1,
                Status = Status.Open,
                JoinedAt = DateTime.Now,
                StartedAt = DateTime.Now
            };
            challengeOne.Memberships.Add(membershipOwner);
            challengeOne.Memberships.Add(membershipMember);

            // ProgressEntry Beispiel
            var progressEntry = new ProgressEntry
            {
                UserId = users[1].Id,
                Challenge = challengeOne
            };
            challengeOne.ProgressEntries.Add(progressEntry);

            // Challenge speichern
            _db.Challenges.Add(challengeOne);
            await _db.SaveChangesAsync(ct);
        }
    }
}