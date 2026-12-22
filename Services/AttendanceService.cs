using EventEase.Models;

namespace EventEase.Services;

public class AttendanceService
{
    private readonly List<Registration> _registrations = [];

    public event Action? OnChange;

    public bool IsRegistered(int eventId, string email) =>
        _registrations.Any(r => r.EventId == eventId && r.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

    public int CountFor(int eventId) => _registrations.Count(r => r.EventId == eventId);

    public int CheckedInCountFor(int eventId) => _registrations.Count(r => r.EventId == eventId && r.CheckedIn);

    public IReadOnlyList<Registration> GetFor(int eventId) =>
        _registrations.Where(r => r.EventId == eventId).OrderBy(r => r.FullName).ToList();

    public bool Register(Registration registration, int capacity)
    {
        if (CountFor(registration.EventId) >= capacity || IsRegistered(registration.EventId, registration.Email))
        {
            return false;
        }

        registration.RegisteredAt = DateTime.Now;
        _registrations.Add(registration);
        OnChange?.Invoke();
        return true;
    }

    public void ToggleCheckIn(Registration registration)
    {
        registration.CheckedIn = !registration.CheckedIn;
        OnChange?.Invoke();
    }
}
