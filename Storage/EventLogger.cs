using BlackHoleUniverse.Core;

namespace BlackHoleUniverse.Storage;

public sealed record UniverseEvent(
    double UniverseAge,
    string Message,
    DateTime CreatedAtUtc);

public class EventLogger
{
    private const int RecentCapacity = 200;

    private readonly UniverseDatabase database;
    private readonly SimulationClock clock;
    private readonly object recentGate = new();
    private readonly List<UniverseEvent> recent = new();

    public EventLogger(
        UniverseDatabase database,
        SimulationClock clock)
    {
        this.database = database;
        this.clock = clock;

        try
        {
            recent.AddRange(
                database.LoadRecentEvents(RecentCapacity));
        }
        catch
        {
            // Gecmis okunamazsa yeni olaylarla devam et.
        }
    }

    public void Log(string message)
    {
        database.SaveEvent(clock.UniverseAge, message);

        var entry = new UniverseEvent(
            clock.UniverseAge,
            message,
            DateTime.UtcNow);

        lock (recentGate)
        {
            recent.Add(entry);

            if (recent.Count > RecentCapacity)
                recent.RemoveRange(
                    0, recent.Count - RecentCapacity);
        }

        Console.WriteLine(
            $"[EVREN {clock.UniverseAge:F3}] {message}");
    }

    /// <summary>En yeni olay once olacak sekilde dondurur.</summary>
    public IReadOnlyList<UniverseEvent> RecentEvents(int max)
    {
        lock (recentGate)
        {
            int skip = Math.Max(0, recent.Count - max);

            return recent
                .Skip(skip)
                .Reverse()
                .ToArray();
        }
    }
}
