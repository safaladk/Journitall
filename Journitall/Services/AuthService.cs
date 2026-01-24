using Journitall.Helpers;

namespace Journitall.Services;

public class AuthService
{
    private const string APP_PIN = "1234"; // Hardcoded PIN
    private bool _isAuthenticated = false;

    public event Action? OnAuthStateChanged;

    public bool IsAuthenticated => _isAuthenticated;

    public bool Login(string pin)
    {
        _isAuthenticated = pin == APP_PIN;
        OnAuthStateChanged?.Invoke();
        return _isAuthenticated;
    }

    public void Logout()
    {
        _isAuthenticated = false;
        OnAuthStateChanged?.Invoke();
    }
}