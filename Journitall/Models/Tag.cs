using System.ComponentModel.DataAnnotations;

namespace Journitall.Models;

public class Tag
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    public bool IsPreDefined { get; set; }

    public int? UserId { get; set; }

    public string? Color { get; set; }

    // Navigation properties
    public User? User { get; set; }
    public ICollection<EntryTag> EntryTags { get; set; } = new List<EntryTag>();
}