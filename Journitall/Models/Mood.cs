using System.ComponentModel.DataAnnotations;

namespace Journitall.Models;

public class Mood
{
    [Key]
    public int Id { get; set; }

    [Required]
    public MoodType Type { get; set; }

    [Required]
    public MoodCategory Category { get; set; }

    [StringLength(50)]
    public string DisplayName { get; set; } = string.Empty;

    public string? Icon { get; set; }

    public string? Color { get; set; }

    // Navigation properties
    public ICollection<EntryMood> EntryMoods { get; set; } = new List<EntryMood>();
}