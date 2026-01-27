using Journitall.Data;

namespace Journitall;

public partial class App : Application
{
    private readonly DatabaseService _databaseService;

    public App(DatabaseService databaseService)
    {
        InitializeComponent();
        System.Diagnostics.Debug.WriteLine("===== APP CONSTRUCTOR START =====");
        _databaseService = databaseService;

        MainPage = new MainPage(); 
        System.Diagnostics.Debug.WriteLine("===== MAINPAGE ASSIGNED =====");
        
        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        {
            System.Diagnostics.Debug.WriteLine($"!!!!! CRITICAL UNHANDLED EXCEPTION: {e.ExceptionObject}");
        };
    }

    protected override async void OnStart()
    {
        base.OnStart();
        System.Diagnostics.Debug.WriteLine("===== ONSTART EVENT =====");

        try
        {
            await _databaseService.InitializeAsync();
            System.Diagnostics.Debug.WriteLine("===== DATABASE INIT SUCCESS =====");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"!!!!! DATABASE INIT FAILED: {ex.Message}");
            System.Diagnostics.Debug.WriteLine(ex.StackTrace);

            if (MainPage != null)
            {
                await MainPage.DisplayAlert("Startup Error",
                    $"Database failed to initialize: {ex.Message}",
                    "OK");
            }
        }
    }
}