namespace EventEase.Services;

public class UserSessionService
{
    public string? UserName { get; private set; }
    public string? Email { get; private set; }
    public bool IsLoggedIn => !string.IsNullOrEmpty(Email);

    public event Action? OnChange;

    public void SignIn(string userName, string email)
    {
        UserName = userName;
        Email = email;
        OnChange?.Invoke();
    }

    public void SignOut()
    {
        UserName = null;
        Email = null;
        OnChange?.Invoke();
    }
}
