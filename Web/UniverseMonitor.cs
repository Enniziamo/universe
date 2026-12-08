using BlackHoleUniverse.Core;
using BlackHoleUniverse.Ecology;
using BlackHoleUniverse.Storage;
using BlackHoleUniverse.Universe;

namespace BlackHoleUniverse.Web;

public sealed record CountsDto(
    int Matter,
    int Atoms,
    int Molecules,
    int OrganicMolecules,
    int BlackHoles,
    int Cells,
    int Species,
    double TotalMass);

public sealed record EnvironmentDto(
    double Temperature,
    double ResourceLevel,
    double Water,
    double Oxygen,
    double Radiation,
    double Habitability,
    double CarryingCapacity);

public sealed record PopulationDto(
    string SpeciesKey,
    string Name,
    int Count,
    int Generation,
    double AverageEnergy,
    double AverageFitness,
    double AverageSize,
    bool IsProducer,
    string TrophicLevel);

public sealed record BlackHoleDto(
    int Id,
    double Mass,
    double SchwarzschildRadius,
    double HawkingTemperature,
    double FormedAtAge);

public sealed record HistoryPoint(
    long Tick,
    double Age,
    double Temperature,
    int Matter,
    int Atoms,
    int Molecules,
    int OrganicMolecules,
    int Cells,
    int Species,
    double Shannon,
    double Habitability);

public sealed record UniverseSnapshot(
    long Tick,
    double Age,
    double Temperature,
    string Epoch,
    int EpochIndex,
    IReadOnlyList<string> Epochs,
    double ScaleFactor,
    double Redshift,
    bool LifeStarted,
    DateTime CapturedAtUtc,
    CountsDto Counts,
    EnvironmentDto Environment,
    IReadOnlyList<PopulationDto> Populations,
    IReadOnlyList<BlackHoleDto> BlackHoles,
    IReadOnlyList<EventDto> Events,
    IReadOnlyList<HistoryPoint> History);

public sealed record EventDto(
    double UniverseAge,
    string Message,
    DateTime CreatedAtUtc);

/// <summary>
/// Simulasyon thread'i ile web thread'leri arasinda kopru.
/// Motor her turda degismez bir snapshot yayinlar; HTTP istekleri
/// yalnizca bu snapshot'i okur, canli WorldState'e dokunmaz.
/// </summary>
public sealed class UniverseMonitor
{
    public const int HistoryLimit = 600;

    private const int MaxPopulations = 100;
    private const int MaxEvents = 40;

    private readonly object gate = new();
    private readonly Queue<HistoryPoint> history = new();
    private UniverseSnapshot current;

    public UniverseMonitor(WorldState world, EventLogger logger)
    {
        current = Capture(world, logger);
    }

    public UniverseSnapshot Current => Volatile.Read(ref current);

    public void Publish(WorldState world, EventLogger logger)
    {
        lock (gate)
        {
            var point = Sample(world);

            history.Enqueue(point);

            while (history.Count > HistoryLimit)
                history.Dequeue();

            var snapshot = Capture(world, logger);

            Volatile.Write(ref current, snapshot);
        }
    }

    private UniverseSnapshot Capture(
        WorldState world,
        EventLogger logger)
    {
        string epoch = UniverseRules.EpochName(world.Temperature);
        int epochIndex = Array.IndexOf(
            UniverseRules.EpochNames, epoch);

        var environment = world.Environment;

        var populations = world.Populations
            .Where(p => p.Count > 0)
            .OrderByDescending(p => p.Count)
            .Take(MaxPopulations)
            .Select(p => new PopulationDto(
                p.SpeciesKey,
                p.Name,
                p.Count,
                p.Generation,
                p.AverageEnergy,
                p.AverageFitness,
                p.AverageSize,
                p.IsProducer,
                p.TrophicLevel))
            .ToList();

        var blackHoles = world.BlackHoles
            .OrderByDescending(b => b.Mass)
            .Select(b => new BlackHoleDto(
                b.Id,
                b.Mass,
                b.SchwarzschildRadius,
                b.HawkingTemperature,
                b.FormedAtAge))
            .ToList();

        var events = logger
            .RecentEvents(MaxEvents)
            .Select(e => new EventDto(
                e.UniverseAge,
                e.Message,
                e.CreatedAtUtc))
            .ToList();

        return new UniverseSnapshot(
            world.Tick,
            world.Age,
            world.Temperature,
            epoch,
            epochIndex < 0 ? 0 : epochIndex,
            UniverseRules.EpochNames,
            world.ScaleFactor,
            world.Redshift,
            world.LifeStarted,
            DateTime.UtcNow,
            new CountsDto(
                world.LivingMatterCount,
                world.LivingAtomCount,
                world.LivingMoleculeCount,
                world.OrganicMoleculeCount,
                world.BlackHoles.Count,
                world.LivingCellCount,
                world.SpeciesCount,
                world.TotalMass),
            new EnvironmentDto(
                environment.Temperature,
                environment.ResourceLevel,
                environment.Water,
                environment.Oxygen,
                environment.Radiation,
                environment.Habitability,
                environment.CarryingCapacity),
            populations,
            blackHoles,
            events,
            history.ToArray());
    }

    private static HistoryPoint Sample(WorldState world)
    {
        var environment = world.Environment;

        return new HistoryPoint(
            world.Tick,
            world.Age,
            world.Temperature,
            world.LivingMatterCount,
            world.LivingAtomCount,
            world.LivingMoleculeCount,
            world.OrganicMoleculeCount,
            world.LivingCellCount,
            world.SpeciesCount,
            Biodiversity.ShannonIndex(world.Cells),
            environment.Habitability);
    }
}
