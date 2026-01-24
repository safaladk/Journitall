using Microsoft.EntityFrameworkCore;
using Journitall.Data;
using Journitall.Models;

namespace Journitall.Services;

public class AnalyticsService
{
    private readonly AppDbContext _context;
    private const int DEFAULT_USER_ID = 1; // Single user app

    public AnalyticsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> GetCurrentStreakAsync()
    {
        var entries = await _context.JournalEntries
            .Where(e => e.UserId == DEFAULT_USER_ID)
            .OrderByDescending(e => e.Date)
            .Select(e => e.Date.Date)
            .ToListAsync();

        if (!entries.Any()) return 0;

        var streak = 0;
        var currentDate = DateTime.Today;

        foreach (var date in entries)
        {
            if (date == currentDate || date == currentDate.AddDays(-1))
            {
                streak++;
                currentDate = date.AddDays(-1);
            }
            else
            {
                break;
            }
        }

        return streak;
    }

    public async Task<int> GetLongestStreakAsync()
    {
        var entries = await _context.JournalEntries
            .Where(e => e.UserId == DEFAULT_USER_ID)
            .OrderBy(e => e.Date)
            .Select(e => e.Date.Date)
            .ToListAsync();

        if (!entries.Any()) return 0;

        int maxStreak = 1;
        int currentStreak = 1;

        for (int i = 1; i < entries.Count; i++)
        {
            if (entries[i] == entries[i - 1].AddDays(1))
            {
                currentStreak++;
                maxStreak = Math.Max(maxStreak, currentStreak);
            }
            else if (entries[i] != entries[i - 1])
            {
                currentStreak = 1;
            }
        }

        return maxStreak;
    }

    public async Task<List<DateTime>> GetMissedDaysAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var start = startDate ?? DateTime.Today.AddMonths(-1);
        var end = endDate ?? DateTime.Today;

        var entries = await _context.JournalEntries
            .Where(e => e.UserId == DEFAULT_USER_ID && e.Date.Date >= start && e.Date.Date <= end)
            .Select(e => e.Date.Date)
            .ToListAsync();

        var missedDays = new List<DateTime>();
        for (var date = start; date <= end; date = date.AddDays(1))
        {
            if (!entries.Contains(date))
            {
                missedDays.Add(date);
            }
        }

        return missedDays;
    }

    public async Task<Dictionary<MoodCategory, int>> GetMoodDistributionAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.EntryMoods
            .Include(em => em.Mood)
            .Include(em => em.JournalEntry)
            .Where(em => em.JournalEntry.UserId == DEFAULT_USER_ID && em.IsPrimary);

        if (startDate.HasValue)
            query = query.Where(em => em.JournalEntry.Date >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(em => em.JournalEntry.Date <= endDate.Value);

        var moodCategories = await query
            .GroupBy(em => em.Mood.Category)
            .Select(g => new { Category = g.Key, Count = g.Count() })
            .ToListAsync();

        return moodCategories.ToDictionary(m => m.Category, m => m.Count);
    }

    public async Task<(string MoodName, int Count)?> GetMostFrequentMoodAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.EntryMoods
            .Include(em => em.Mood)
            .Include(em => em.JournalEntry)
            .Where(em => em.JournalEntry.UserId == DEFAULT_USER_ID && em.IsPrimary);

        if (startDate.HasValue)
            query = query.Where(em => em.JournalEntry.Date >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(em => em.JournalEntry.Date <= endDate.Value);

        var mostFrequent = await query
            .GroupBy(em => em.Mood.DisplayName)
            .Select(g => new { MoodName = g.Key, Count = g.Count() })
            .OrderByDescending(m => m.Count)
            .FirstOrDefaultAsync();

        return mostFrequent != null ? (mostFrequent.MoodName, mostFrequent.Count) : null;
    }

    public async Task<List<(string TagName, int Count)>> GetMostUsedTagsAsync(int top = 10, DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.EntryTags
            .Include(et => et.Tag)
            .Include(et => et.JournalEntry)
            .Where(et => et.JournalEntry.UserId == DEFAULT_USER_ID);

        if (startDate.HasValue)
            query = query.Where(et => et.JournalEntry.Date >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(et => et.JournalEntry.Date <= endDate.Value);

        return await query
            .GroupBy(et => et.Tag.Name)
            .Select(g => new { TagName = g.Key, Count = g.Count() })
            .OrderByDescending(t => t.Count)
            .Take(top)
            .Select(t => ValueTuple.Create(t.TagName, t.Count))
            .ToListAsync();
    }

    public async Task<Dictionary<string, double>> GetTagBreakdownAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.EntryTags
            .Include(et => et.Tag)
            .Include(et => et.JournalEntry)
            .Where(et => et.JournalEntry.UserId == DEFAULT_USER_ID);

        if (startDate.HasValue)
            query = query.Where(et => et.JournalEntry.Date >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(et => et.JournalEntry.Date <= endDate.Value);

        var tagCounts = await query
            .GroupBy(et => et.Tag.Name)
            .Select(g => new { TagName = g.Key, Count = g.Count() })
            .ToListAsync();

        var total = tagCounts.Sum(t => t.Count);
        if (total == 0) return new Dictionary<string, double>();

        return tagCounts.ToDictionary(t => t.TagName, t => (double)t.Count / total * 100);
    }

    public async Task<List<(DateTime Date, double AverageWordCount)>> GetWordCountTrendsAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var start = startDate ?? DateTime.Today.AddMonths(-3);
        var end = endDate ?? DateTime.Today;

        var entries = await _context.JournalEntries
            .Where(e => e.UserId == DEFAULT_USER_ID && e.Date >= start && e.Date <= end)
            .GroupBy(e => new { e.Date.Year, e.Date.Month })
            .Select(g => new
            {
                Date = new DateTime(g.Key.Year, g.Key.Month, 1, 0, 0, 0, DateTimeKind.Unspecified),
                AverageWordCount = g.Average(e => e.WordCount)
            })
            .OrderBy(x => x.Date)
            .ToListAsync();

        return entries.Select(e => (e.Date, e.AverageWordCount)).ToList();
    }

    public async Task<double> GetAverageWordCountAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.JournalEntries
            .Where(e => e.UserId == DEFAULT_USER_ID);

        if (startDate.HasValue)
            query = query.Where(e => e.Date >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(e => e.Date <= endDate.Value);

        var count = await query.CountAsync();
        if (count == 0) return 0;

        return await query.AverageAsync(e => (double)e.WordCount);
    }
}