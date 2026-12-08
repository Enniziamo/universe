using BlackHoleUniverse.Core;
using BlackHoleUniverse.Ecology;
using BlackHoleUniverse.Physics;
using BlackHoleUniverse.Storage;
using BlackHoleUniverse.Universe;

namespace BlackHoleUniverse.Web;

public sealed record CountsDto(
    int Matter,
    int Atoms,
    int Molecules,
    int OrganicMolecules,
    int Stars,
    int Planets,
    int HabitablePlanets,
    int NeutronStars,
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
    int PlanetId,
    string PlanetName,
    string PlanetType,
    int Count,
    int Generation,
    double AverageEnergy,
    double AverageFitness,
    double AverageSize,
    bool IsProducer,
    string TrophicLevel);

public sealed record StarDto(
    int Id,
    string Name,
    string Kind,
    double Mass,
    double Radius,
    double SurfaceTemperatureK,
    double Luminosity,
    int PlanetCount,
    int LifeBearingPlanetCount);

public sealed record PlanetDto(
    int Id,
    string Name,
    int StarId,
    string StarName,
    string Type,
    double OrbitRadius,
    double Mass,
    double SurfaceTemperatureK,
    double Water,
    double Oxygen,
    double Atmosphere,
    double HabitabilityScore,
    bool HasLife,
    int CellCount,
    int SpeciesCount);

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
    int Stars,
    int Planets,
    int HabitablePlanets,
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
    IReadOnlyList<StarDto> Stars,
    IReadOnlyList<PlanetDto> Planets,
    IReadOnlyList<PopulationDto> Populations,
    IReadOnlyList<BlackHoleDto> BlackHoles,
    IReadOnlyList<EventDto> Events,
    IReadOnlyList<HistoryPoint> History);

public sealed record EventDto(
    double UniverseAge,
    string Message,
    DateTime CreatedAtUtc);

/// <summary>
/// Bridge between simulation thread and web/UI thread.
/// Publishes immutable snapshots so readers never touch mutable world state.
/// </summary>
public sealed class UniverseMonitor
{
    public const int HistoryLimit = 600;

    private const int MaxPopulations = 120;
    private const int MaxEvents = 60;
    private const int MaxStars = 60;
    private const int MaxPlanets = 120;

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

        var cellsByPlanet = world.Cells
            .Where(c => c.Alive)
            .GroupBy(c => c.PlanetId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var stars = world.Stars
            .Where(s => s.Alive)
            .OrderByDescending(s => s.Mass)
            .Take(MaxStars)
            .Select(s =>
            {
                var planetList = world.Planets.Where(p => p.StarId == s.Id).ToList();
                int lifePlanets = planetList.Count(p => p.HasLife || (cellsByPlanet.TryGetValue(p.Id, out var cc) && cc.Count > 0));
                return new StarDto(
                    s.Id,
                    s.Name,
                    s.KindName,
                    s.Mass,
                    s.Radius,
                    s.SurfaceTemperatureK,
                    s.Luminosity,
                    planetList.Count,
                    lifePlanets);
            })
            .ToList();

        var planets = world.Planets
            .OrderByDescending(p => p.HasLife)
            .ThenByDescending(p => p.HabitabilityScore)
            .ThenBy(p => p.StarId)
            .ThenBy(p => p.OrbitRadius)
            .Take(MaxPlanets)
            .Select(p =>
            {
                cellsByPlanet.TryGetValue(p.Id, out var planetCells);
                planetCells ??= new List<Biology.Cell>();
                return new PlanetDto(
                    p.Id,
                    p.Name,
                    p.StarId,
                    p.StarName,
                    p.TypeName,
                    p.OrbitRadius,
                    p.Mass,
                    p.SurfaceTemperatureK,
                    p.Water,
                    p.Oxygen,
                    p.Atmosphere,
                    p.HabitabilityScore,
                    p.HasLife || planetCells.Count > 0,
                    planetCells.Count,
                    planetCells.Select(c => c.SpeciesKey).Distinct().Count());
            })
            .ToList();

        var populations = world.Populations
            .Where(p => p.Count > 0)
            .OrderByDescending(p => p.Count)
            .Take(MaxPopulations)
            .Select(p => new PopulationDto(
                p.SpeciesKey,
                p.Name,
                p.PlanetId,
                p.PlanetName,
                p.PlanetType,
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
                world.StarCount,
                world.PlanetCount,
                world.HabitablePlanetCount,
                world.NeutronStarCount,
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
            stars,
            planets,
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
            world.StarCount,
            world.PlanetCount,
            world.HabitablePlanetCount,
            world.LivingCellCount,
            world.SpeciesCount,
            Biodiversity.ShannonIndex(world.Cells),
            environment.Habitability);
    }
}
