using Journitall.Data;

namespace Journitall;

public partial class App : Application
{
    private readonly DatabaseService _databaseService;

    public App(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;

        MainPage = new MainPage();
        
        // Capture unhandled exceptions
        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        {
            System.Diagnostics.Debug.WriteLine($"===== UNHANDLED EXCEPTION =====");
            System.Diagnostics.Debug.WriteLine($"Exception: {e.ExceptionObject}");
        };
        
        TaskScheduler.UnobservedTaskException += (s, e) =>
        {
            System.Diagnostics.Debug.WriteLine($"===== UNOBSERVED TASK EXCEPTION =====");
            System.Diagnostics.Debug.WriteLine($"Exception: {e.Exception}");
            e.SetObserved();
        };
    }

    protected override async void OnStart()
    {
        base.OnStart();

        // Initialize database asynchronously after the app has started
        try
        {
            await _databaseService.InitializeAsync();
            System.Diagnostics.Debug.WriteLine("Database initialized successfully");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Database initialization failed: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");

            // Show error to user
            if (MainPage != null)
            {
                await MainPage.DisplayAlert("Database Error",
                    $"Failed to initialize database: {ex.Message}",
                    "OK");
            }
        }
    }
}