using Microsoft.EntityFrameworkCore;
using Journitall.Data;
using Journitall.Models;

namespace Journitall.Services;

public class TagService
{
    private readonly AppDbContext _context;
    private const int DEFAULT_USER_ID = 1; // Single user app

    public TagService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Tag>> GetAllTagsAsync()
    {
        return await _context.Tags
            .Where(t => t.IsPreDefined || t.UserId == DEFAULT_USER_ID)
            .OrderBy(t => t.IsPreDefined ? 0 : 1)
            .ThenBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<List<Tag>> GetCustomTagsAsync()
    {
        return await _context.Tags
            .Where(t => !t.IsPreDefined && t.UserId == DEFAULT_USER_ID)
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<Tag?> CreateCustomTagAsync(string name)
    {
        try
        {
            var existingTag = await _context.Tags
                .FirstOrDefaultAsync(t => t.Name.ToLower() == name.ToLower() &&
                                         (t.IsPreDefined || t.UserId == DEFAULT_USER_ID));

            if (existingTag != null)
                return existingTag;

            var newTag = new Tag
            {
                UserId = DEFAULT_USER_ID,
                Name = name,
                IsPreDefined = false,
                Color = GenerateRandomColor()
            };

            _context.Tags.Add(newTag);
            await _context.SaveChangesAsync();
            return newTag;
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> DeleteTagAsync(int tagId)
    {
        try
        {
            var tag = await _context.Tags
                .FirstOrDefaultAsync(t => t.Id == tagId && !t.IsPreDefined && t.UserId == DEFAULT_USER_ID);

            if (tag == null) return false;

            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private string GenerateRandomColor()
    {
        var random = new Random();
        return $"#{random.Next(0x1000000):X6}";
    }
}