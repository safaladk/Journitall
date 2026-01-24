using MudBlazor;

namespace Journitall.Services;

public class ThemeService
{
    public bool IsDarkMode { get; set; } = false;

    public MudTheme Theme => new();

    public event Action? OnThemeChanged;

    public void ToggleTheme()
    {
        IsDarkMode = !IsDarkMode;
        OnThemeChanged?.Invoke();
    }
}