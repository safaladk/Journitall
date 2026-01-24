using Microsoft.EntityFrameworkCore;
using Journitall.Data;
using Journitall.Models;

namespace Journitall.Services;

public class MoodService
{
    private readonly AppDbContext _context;

    public MoodService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Mood>> GetAllMoodsAsync()
    {
        return await _context.Moods.ToListAsync();
    }

    public async Task<List<Mood>> GetMoodsByCategoryAsync(MoodCategory category)
    {
        return await _context.Moods.Where(m => m.Category == category).ToListAsync();
    }

    public async Task<Mood?> GetMoodByIdAsync(int id)
    {
        return await _context.Moods.FindAsync(id);
    }

    public async Task<Dictionary<MoodCategory, List<Mood>>> GetMoodsGroupedByCategoryAsync()
    {
        var moods = await GetAllMoodsAsync();
        return moods.GroupBy(m => m.Category)
                    .ToDictionary(g => g.Key, g => g.ToList());
    }
}