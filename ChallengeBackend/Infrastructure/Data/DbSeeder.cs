using ChallengeBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace ChallengeBackend.Infrastructure.Data;

public class DbSeeder
{
    // VAriabel dor DB
    private readonly ApplicationDbContext _db;
    
    // COnstructor wich assigns passed in DB to internal _DB
    public DbSeeder(ApplicationDbContext db) => _db = db;

    // Actual Seeder FN
    public async Task SeedAsync(CancellationToken ct = default)
    {
        // Check if DB is there
        await _db.Database.MigrateAsync(ct);

        if(!await _db.Users.AnyAsync(ct))
        {
            // // DO WOTH USERMANAGER BECAUSE OF IDENTITY AUTH STUFF
            // // Create TEst user
            // var testUser = new User {Name = "Test"};
            // // store in DB and wait for changes to get saved
            // _db.Add(testUser);
            // await _db.SaveChangesAsync(ct);
        }
        
    }
}