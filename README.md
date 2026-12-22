# EventEase

EventEase is a Blazor WebAssembly app for browsing, registering for and tracking attendance at corporate and social events. It was built with the help of Microsoft Copilot as part of the Coursera course *Blazor for Front-End Development*.

## Features

- **Event Card component** (`Components/EventCard.razor`) shows the event name, date, location and seats. Its edit mode uses two-way data binding (`@bind` with `@bind:event="oninput"`) so a live preview updates as you type, and `EventCallback<Event>` passes changes back to the parent.
- **Routing**: `/` and `/events` (event list), `/events/{Id:int}` (details), `/events/{Id:int}/register` (registration) and `/attendance`. Route constraints reject invalid IDs, unknown event IDs show a friendly "Event not found" message, and unknown URLs show a custom 404 page.
- **Registration Form** (`Pages/Register.razor`) uses `EditForm`, `DataAnnotationsValidator`, `ValidationSummary` and per-field messages. It requires a name and email, checks the email and phone formats, requires the terms checkbox, and blocks duplicate registrations and full events.
- **User session state** (`Services/UserSessionService.cs`) remembers the signed-in attendee across pages. The layout shows "Signed in as ..." with a sign-out button, and the registration form is pre-filled for returning users.
- **Attendance Tracker** (`Pages/Attendance.razor`) lists registrations per event with counts for registered, checked in, capacity and seats left, plus a check-in toggle.

## Performance and reliability

- Events and registrations live in singleton services registered with dependency injection, so data is shared across pages without being reloaded.
- `@key` on list items and `Virtualize` on the attendance table keep re-rendering cheap as lists grow.
- Components that subscribe to service `OnChange` events implement `IDisposable` and unsubscribe, which prevents memory leaks.
- All forms validate input before any state changes.

## How Copilot assisted

| Step | How Copilot helped |
|---|---|
| 1. Event Card | Generated the first version of `EventCard.razor` and the `Event` model from a prompt describing the fields (name, date, location) and two-way binding. I then added capacity, edit mode and the `EventCallback`. |
| 2. Routing | Suggested the `@page` routes with `{Id:int}` constraints and the `NavigationManager` "Back to events" handler, and helped design the "Event not found" state and the custom 404 page in `App.razor`. |
| 3. Debugging | Explained a runtime crash: `@bind-Value:event="oninput"` on `InputText` throws "ChangeEventArgs cannot be converted to System.String" because `InputText` only handles `onchange`. Copilot suggested a plain `<input @bind ... @bind:event="oninput">` for live updates, which fixed it. |
| 4. Optimization | Recommended DataAnnotations validation on the models, `@key` and `Virtualize` for lists, and unsubscribing from service events in `Dispose` to avoid memory leaks. |
| 5. Advanced features | Scaffolded the registration `EditForm` with validation, the `UserSessionService` state container and the `AttendanceService`, which I refined with duplicate-email and capacity checks and the check-in toggle. |

## Run locally

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
dotnet restore
dotnet watch run
```

Then open the URL shown in the terminal, for example `http://localhost:5000`.
