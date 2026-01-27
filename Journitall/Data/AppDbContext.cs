using Microsoft.EntityFrameworkCore;
using Journitall.Models;

namespace Journitall.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<JournalEntry> JournalEntries { get; set; }
    public DbSet<Mood> Moods { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<EntryMood> EntryMoods { get; set; }
    public DbSet<EntryTag> EntryTags { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // I'll set up the user configuration here
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Next up, how journal entries are stored
        modelBuilder.Entity<JournalEntry>()
            .HasOne(j => j.User)
            .WithMany(u => u.JournalEntries)
            .HasForeignKey(j => j.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JournalEntry>()
            .HasIndex(j => new { j.UserId, j.Date })
            .IsUnique();

        // EntryMood configuration
        modelBuilder.Entity<EntryMood>()
            .HasOne(em => em.JournalEntry)
            .WithMany(j => j.EntryMoods)
            .HasForeignKey(em => em.JournalEntryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<EntryMood>()
            .HasOne(em => em.Mood)
            .WithMany(m => m.EntryMoods)
            .HasForeignKey(em => em.MoodId)
            .OnDelete(DeleteBehavior.Cascade);

        // EntryTag configuration
        modelBuilder.Entity<EntryTag>()
            .HasOne(et => et.JournalEntry)
            .WithMany(j => j.EntryTags)
            .HasForeignKey(et => et.JournalEntryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<EntryTag>()
            .HasOne(et => et.Tag)
            .WithMany(t => t.EntryTags)
            .HasForeignKey(et => et.TagId)
            .OnDelete(DeleteBehavior.Cascade);

        // Tag configuration
        modelBuilder.Entity<Tag>()
            .HasOne(t => t.User)
            .WithMany(u => u.CustomTags)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Tag>()
            .HasIndex(t => new { t.Name, t.UserId });
    }
}