using System.ComponentModel.DataAnnotations;

namespace Journitall.Models;

public class EntryMood
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int JournalEntryId { get; set; }

    [Required]
    public int MoodId { get; set; }

    public bool IsPrimary { get; set; }

    // Navigation properties
    public JournalEntry JournalEntry { get; set; } = null!;
    public Mood Mood { get; set; } = null!;
}