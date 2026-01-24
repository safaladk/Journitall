using System.ComponentModel.DataAnnotations;

namespace Journitall.Models;

public class JournalEntry
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [StringLength(200)]
    public string? Title { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;

    public int WordCount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public string? Category { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<EntryMood> EntryMoods { get; set; } = new List<EntryMood>();
    public ICollection<EntryTag> EntryTags { get; set; } = new List<EntryTag>();
}