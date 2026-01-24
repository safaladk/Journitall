using Microsoft.AspNetCore.Components.WebView.Maui;
using Journitall.Data;
using Journitall.Services;
using MudBlazor.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Maui.Storage;

namespace Journitall;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif

        // Database
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "journitall.db");
        builder.Services.AddSingleton<AppDbContext>(provider =>
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite($"Data Source={dbPath}")
                .Options;
            return new AppDbContext(options);
        });
        builder.Services.AddSingleton<DatabaseService>();

        // Services
        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<JournalService>();
        builder.Services.AddSingleton<MoodService>();
        builder.Services.AddSingleton<TagService>();
        builder.Services.AddSingleton<AnalyticsService>();
        builder.Services.AddSingleton<ExportService>();
        builder.Services.AddSingleton<ThemeService>();

        // MudBlazor
        builder.Services.AddMudServices();

        return builder.Build();
    }
}