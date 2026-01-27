using Microsoft.EntityFrameworkCore;

namespace Journitall.Data;

public class DatabaseService
{
    private readonly AppDbContext _context;

    public DatabaseService(AppDbContext context)
    {
        _context = context;
    }

    public async Task InitializeAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("Starting database initialization...");
            
            // First, I'll make sure the database actually exists
            await _context.Database.EnsureCreatedAsync();
            System.Diagnostics.Debug.WriteLine("Database created/verified");
            
            // Now I'll handle any pending migrations
            var pendingMigrations = await _context.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
            {
                System.Diagnostics.Debug.WriteLine($"Applying {pendingMigrations.Count()} pending migrations...");
                await _context.Database.MigrateAsync();
                System.Diagnostics.Debug.WriteLine("Migrations applied");
            }
            
            // Finally, a bit of seed data to keep things interesting
            System.Diagnostics.Debug.WriteLine("Seeding data...");
            await SeedData.SeedAsync(_context);
            System.Diagnostics.Debug.WriteLine("Data seeding completed");
            
            System.Diagnostics.Debug.WriteLine("Database initialization completed successfully");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            if (ex.InnerException != null)
            {
                System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException.Message}");
            }
            throw;
        }
    }

    public async Task ResetDatabaseAsync()
    {
        await _context.Database.EnsureDeletedAsync();
        await _context.Database.EnsureCreatedAsync();
        await SeedData.SeedAsync(_context);
    }
}