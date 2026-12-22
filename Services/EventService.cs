using EventEase.Models;

namespace EventEase.Services;

public class EventService
{
    private readonly List<Event> _events =
    [
        new() { Id = 1, Name = "Tech Leaders Summit", Date = DateTime.Today.AddDays(10), Location = "Jakarta Convention Center", Description = "A one-day summit on leadership in technology teams.", Capacity = 200 },
        new() { Id = 2, Name = "Startup Networking Night", Date = DateTime.Today.AddDays(18), Location = "Bandung Creative Hub", Description = "Meet founders, investors and mentors over an evening of networking.", Capacity = 80 },
        new() { Id = 3, Name = "Blazor Workshop", Date = DateTime.Today.AddDays(25), Location = "Online", Description = "Hands-on workshop building web apps with Blazor and C#.", Capacity = 40 },
        new() { Id = 4, Name = "Annual Company Gala", Date = DateTime.Today.AddDays(40), Location = "Bali Beach Resort", Description = "Celebrate the year with dinner, awards and live music.", Capacity = 300 }
    ];

    public IReadOnlyList<Event> GetAll() => _events.OrderBy(e => e.Date).ToList();

    public Event? GetById(int id) => _events.FirstOrDefault(e => e.Id == id);

    public void Add(Event newEvent)
    {
        newEvent.Id = _events.Count == 0 ? 1 : _events.Max(e => e.Id) + 1;
        _events.Add(newEvent);
    }
}
