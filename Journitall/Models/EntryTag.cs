using System.ComponentModel.DataAnnotations;

namespace Journitall.Models;

public class EntryTag
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int JournalEntryId { get; set; }

    [Required]
    public int TagId { get; set; }

    // Navigation properties
    public JournalEntry JournalEntry { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}