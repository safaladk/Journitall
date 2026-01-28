using Microsoft.EntityFrameworkCore;
using Journitall.Data;
using Journitall.Models;
using System.Text.RegularExpressions;

namespace Journitall.Services;

public class JournalService
{
    private readonly AppDbContext _context;
    private const int DEFAULT_USER_ID = 1; // Since it's a single-user app for now

    public JournalService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<JournalEntry?> GetEntryForDateAsync(DateTime date)
    {
        var normalizedDate = date.Date;
        return await _context.JournalEntries
            .Include(e => e.EntryMoods)
                .ThenInclude(em => em.Mood)
            .Include(e => e.EntryTags)
                .ThenInclude(et => et.Tag)
            .FirstOrDefaultAsync(e => e.UserId == DEFAULT_USER_ID && e.Date.Date == normalizedDate);
    }

    public async Task<JournalEntry?> GetEntryByIdAsync(int id)
    {
        return await _context.JournalEntries
            .Include(e => e.EntryMoods)
                .ThenInclude(em => em.Mood)
            .Include(e => e.EntryTags)
                .ThenInclude(et => et.Tag)
            .FirstOrDefaultAsync(e => e.Id == id && e.UserId == DEFAULT_USER_ID);
    }

    public async Task<List<JournalEntry>> GetEntriesAsync(int skip = 0, int take = 10)
    {
        return await _context.JournalEntries
            .Include(e => e.EntryMoods)
                .ThenInclude(em => em.Mood)
            .Include(e => e.EntryTags)
                .ThenInclude(et => et.Tag)
            .Where(e => e.UserId == DEFAULT_USER_ID)
            .OrderByDescending(e => e.Date)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task<int> GetTotalEntriesCountAsync()
    {
        return await _context.JournalEntries.CountAsync(e => e.UserId == DEFAULT_USER_ID);
    }

    public async Task<List<JournalEntry>> SearchEntriesAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return new List<JournalEntry>();

        return await _context.JournalEntries
            .Include(e => e.EntryMoods)
                .ThenInclude(em => em.Mood)
            .Include(e => e.EntryTags)
                .ThenInclude(et => et.Tag)
            .Where(e => e.UserId == DEFAULT_USER_ID &&
                       (e.Title != null && e.Title.Contains(searchTerm) || e.Content.Contains(searchTerm)))
            .OrderByDescending(e => e.Date)
            .ToListAsync();
    }

    public async Task<List<JournalEntry>> FilterEntriesAsync(DateTime? startDate, DateTime? endDate, List<int>? moodIds, List<int>? tagIds, string? searchTerm = null)
    {
        var query = _context.JournalEntries
            .Include(e => e.EntryMoods)
                .ThenInclude(em => em.Mood)
            .Include(e => e.EntryTags)
                .ThenInclude(et => et.Tag)
            .Where(e => e.UserId == DEFAULT_USER_ID);

        if (startDate.HasValue)
            query = query.Where(e => e.Date.Date >= startDate.Value.Date);

        if (endDate.HasValue)
            query = query.Where(e => e.Date.Date <= endDate.Value.Date);

        if (moodIds != null && moodIds.Any())
            query = query.Where(e => e.EntryMoods.Any(em => moodIds.Contains(em.MoodId)));

        if (tagIds != null && tagIds.Any())
            query = query.Where(e => e.EntryTags.Any(et => tagIds.Contains(et.TagId)));

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(e => (e.Title != null && e.Title.Contains(searchTerm)) || e.Content.Contains(searchTerm));
        }

        return await query.OrderByDescending(e => e.Date).ToListAsync();
    }

    public async Task<(bool Success, string Message, JournalEntry? Entry)> CreateOrUpdateEntryAsync(
        DateTime date,
        string title,
        string content,
        string? category,
        int primaryMoodId,
        List<int>? secondaryMoodIds,
        List<int>? tagIds)
    {
        try
        {
            var normalizedDate = date.Date;
            var existingEntry = await GetEntryForDateAsync(normalizedDate);

            if (existingEntry != null)
            {
                // Update the existing entry
                existingEntry.Title = title;
                existingEntry.Content = content;
                existingEntry.Category = category;
                existingEntry.WordCount = CountWords(content);
                existingEntry.UpdatedAt = DateTime.UtcNow;

                // Swap out the old moods and tags
                _context.EntryMoods.RemoveRange(existingEntry.EntryMoods);
                _context.EntryTags.RemoveRange(existingEntry.EntryTags);

                // Add the new mood and tags
                existingEntry.EntryMoods.Add(new EntryMood
                {
                    MoodId = primaryMoodId,
                    IsPrimary = true
                });

                if (secondaryMoodIds != null)
                {
                    foreach (var moodId in secondaryMoodIds.Take(2))
                    {
                        existingEntry.EntryMoods.Add(new EntryMood
                        {
                            MoodId = moodId,
                            IsPrimary = false
                        });
                    }
                }

                // Add tags
                if (tagIds != null)
                {
                    foreach (var tagId in tagIds)
                    {
                        existingEntry.EntryTags.Add(new EntryTag { TagId = tagId });
                    }
                }

                await _context.SaveChangesAsync();
                return (true, "Entry updated successfully", existingEntry);
            }
            else
            {
                // If it doesn't exist, I'll create a brand new entry
                var newEntry = new JournalEntry
                {
                    UserId = DEFAULT_USER_ID,
                    Date = normalizedDate,
                    Title = title,
                    Content = content,
                    Category = category,
                    WordCount = CountWords(content),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                // Add primary mood
                newEntry.EntryMoods.Add(new EntryMood
                {
                    MoodId = primaryMoodId,
                    IsPrimary = true
                });

                // Add secondary moods
                if (secondaryMoodIds != null)
                {
                    foreach (var moodId in secondaryMoodIds.Take(2))
                    {
                        newEntry.EntryMoods.Add(new EntryMood
                        {
                            MoodId = moodId,
                            IsPrimary = false
                        });
                    }
                }

                // Add tags
                if (tagIds != null)
                {
                    foreach (var tagId in tagIds)
                    {
                        newEntry.EntryTags.Add(new EntryTag { TagId = tagId });
                    }
                }

                _context.JournalEntries.Add(newEntry);
                await _context.SaveChangesAsync();

                return (true, "Entry created successfully", newEntry);
            }
        }
        catch (Exception ex)
        {
            return (false, $"Error saving entry: {ex.Message}", null);
        }
    }

    public async Task<bool> DeleteEntryAsync(int id)
    {
        try
        {
            var entry = await _context.JournalEntries
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == DEFAULT_USER_ID);

            if (entry == null) return false;

            _context.JournalEntries.Remove(entry);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private int CountWords(string content)
    {
        if (string.IsNullOrWhiteSpace(content)) return 0;

        // Remove HTML tags
        var text = Regex.Replace(content, "<.*?>", string.Empty);
        // Count words
        return text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }
}