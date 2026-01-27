using Microsoft.EntityFrameworkCore;
using Journitall.Models;

namespace Journitall.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext context)
    {
        try
        {
            // I'll seed a default user for our single-user setup
            User? defaultUser = await context.Users.FirstOrDefaultAsync();
            
            if (defaultUser == null)
            {
                defaultUser = new User
                {
                    Name = "Journaler",
                    Email = "user@journitall.local",
                    PasswordHash = "", // Not used in PIN-based auth
                    CreatedAt = DateTime.UtcNow
                };
                
                await context.Users.AddAsync(defaultUser);
                await context.SaveChangesAsync();
            }

            // I'll set up some initial moods to get started
            if (!await context.Moods.AnyAsync())
            {
                var moods = new List<Mood>
                {
                    // Positive vibes
                    new Mood { Type = MoodType.Happy, Category = MoodCategory.Positive, DisplayName = "Happy", Icon = "😊", Color = "#FFD700" },
                    new Mood { Type = MoodType.Excited, Category = MoodCategory.Positive, DisplayName = "Excited", Icon = "🤩", Color = "#FF6347" },
                    new Mood { Type = MoodType.Relaxed, Category = MoodCategory.Positive, DisplayName = "Relaxed", Icon = "😌", Color = "#87CEEB" },
                    new Mood { Type = MoodType.Grateful, Category = MoodCategory.Positive, DisplayName = "Grateful", Icon = "🙏", Color = "#FFB6C1" },
                    new Mood { Type = MoodType.Confident, Category = MoodCategory.Positive, DisplayName = "Confident", Icon = "💪", Color = "#FFA500" },
                    
                    // Neutral feelings
                    new Mood { Type = MoodType.Calm, Category = MoodCategory.Neutral, DisplayName = "Calm", Icon = "😐", Color = "#B0C4DE" },
                    new Mood { Type = MoodType.Thoughtful, Category = MoodCategory.Neutral, DisplayName = "Thoughtful", Icon = "🤔", Color = "#D3D3D3" },
                    new Mood { Type = MoodType.Curious, Category = MoodCategory.Neutral, DisplayName = "Curious", Icon = "🧐", Color = "#ADD8E6" },
                    new Mood { Type = MoodType.Nostalgic, Category = MoodCategory.Neutral, DisplayName = "Nostalgic", Icon = "🌅", Color = "#F0E68C" },
                    new Mood { Type = MoodType.Bored, Category = MoodCategory.Neutral, DisplayName = "Bored", Icon = "😑", Color = "#C0C0C0" },
                    
                    // Tougher days
                    new Mood { Type = MoodType.Sad, Category = MoodCategory.Negative, DisplayName = "Sad", Icon = "😢", Color = "#4682B4" },
                    new Mood { Type = MoodType.Angry, Category = MoodCategory.Negative, DisplayName = "Angry", Icon = "😠", Color = "#DC143C" },
                    new Mood { Type = MoodType.Stressed, Category = MoodCategory.Negative, DisplayName = "Stressed", Icon = "😰", Color = "#FF4500" },
                    new Mood { Type = MoodType.Lonely, Category = MoodCategory.Negative, DisplayName = "Lonely", Icon = "😔", Color = "#708090" },
                    new Mood { Type = MoodType.Anxious, Category = MoodCategory.Negative, DisplayName = "Anxious", Icon = "😟", Color = "#B22222" }
                };

                await context.Moods.AddRangeAsync(moods);
                await context.SaveChangesAsync();
            }

            // I'll also add some pre-defined tags to make it easier for the user
            if (!await context.Tags.AnyAsync(t => t.IsPreDefined))
            {
                var tags = new List<Tag>
                {
                    new Tag { Name = "Work", IsPreDefined = true, Color = "#FF5722", UserId = defaultUser.Id },
                    new Tag { Name = "Career", IsPreDefined = true, Color = "#FF9800", UserId = defaultUser.Id },
                    new Tag { Name = "Studies", IsPreDefined = true, Color = "#FFC107", UserId = defaultUser.Id },
                    new Tag { Name = "Family", IsPreDefined = true, Color = "#FFEB3B", UserId = defaultUser.Id },
                    new Tag { Name = "Friends", IsPreDefined = true, Color = "#CDDC39", UserId = defaultUser.Id },
                    new Tag { Name = "Relationships", IsPreDefined = true, Color = "#8BC34A", UserId = defaultUser.Id },
                    new Tag { Name = "Health", IsPreDefined = true, Color = "#4CAF50", UserId = defaultUser.Id },
                    new Tag { Name = "Fitness", IsPreDefined = true, Color = "#009688", UserId = defaultUser.Id },
                    new Tag { Name = "Personal Growth", IsPreDefined = true, Color = "#00BCD4", UserId = defaultUser.Id },
                    new Tag { Name = "Self-care", IsPreDefined = true, Color = "#03A9F4", UserId = defaultUser.Id },
                    new Tag { Name = "Hobbies", IsPreDefined = true, Color = "#2196F3", UserId = defaultUser.Id },
                    new Tag { Name = "Travel", IsPreDefined = true, Color = "#3F51B5", UserId = defaultUser.Id },
                    new Tag { Name = "Nature", IsPreDefined = true, Color = "#673AB7", UserId = defaultUser.Id },
                    new Tag { Name = "Finance", IsPreDefined = true, Color = "#9C27B0", UserId = defaultUser.Id },
                    new Tag { Name = "Spirituality", IsPreDefined = true, Color = "#E91E63", UserId = defaultUser.Id },
                    new Tag { Name = "Birthday", IsPreDefined = true, Color = "#F44336", UserId = defaultUser.Id },
                    new Tag { Name = "Holiday", IsPreDefined = true, Color = "#FF5722", UserId = defaultUser.Id },
                    new Tag { Name = "Vacation", IsPreDefined = true, Color = "#FF9800", UserId = defaultUser.Id },
                    new Tag { Name = "Celebration", IsPreDefined = true, Color = "#FFC107", UserId = defaultUser.Id },
                    new Tag { Name = "Exercise", IsPreDefined = true, Color = "#FFEB3B", UserId = defaultUser.Id },
                    new Tag { Name = "Reading", IsPreDefined = true, Color = "#CDDC39", UserId = defaultUser.Id },
                    new Tag { Name = "Writing", IsPreDefined = true, Color = "#8BC34A", UserId = defaultUser.Id },
                    new Tag { Name = "Cooking", IsPreDefined = true, Color = "#4CAF50", UserId = defaultUser.Id },
                    new Tag { Name = "Meditation", IsPreDefined = true, Color = "#009688", UserId = defaultUser.Id },
                    new Tag { Name = "Yoga", IsPreDefined = true, Color = "#00BCD4", UserId = defaultUser.Id },
                    new Tag { Name = "Music", IsPreDefined = true, Color = "#03A9F4", UserId = defaultUser.Id },
                    new Tag { Name = "Shopping", IsPreDefined = true, Color = "#2196F3", UserId = defaultUser.Id },
                    new Tag { Name = "Parenting", IsPreDefined = true, Color = "#3F51B5", UserId = defaultUser.Id },
                    new Tag { Name = "Projects", IsPreDefined = true, Color = "#673AB7", UserId = defaultUser.Id },
                    new Tag { Name = "Planning", IsPreDefined = true, Color = "#9C27B0", UserId = defaultUser.Id },
                    new Tag { Name = "Reflection", IsPreDefined = true, Color = "#E91E63", UserId = defaultUser.Id }
                };

                await context.Tags.AddRangeAsync(tags);
                await context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Database seeding error: {ex}");
            throw;
        }
    }
}