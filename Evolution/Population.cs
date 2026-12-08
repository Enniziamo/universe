using BlackHoleUniverse.Biology;

namespace BlackHoleUniverse.Evolution;

/// <summary>Ayni gen imzasini paylasan canli grubu.</summary>
public sealed class Population
{
    public string SpeciesKey { get; set; } = "";

    public string Name { get; set; } = "";

    public int Count { get; set; }

    public int Generation { get; set; }

    public double AverageEnergy { get; set; }

    public double AverageFitness { get; set; }

    public double AverageSize { get; set; }

    public bool IsProducer { get; set; }

    public string TrophicLevel { get; set; } = "Bilinmiyor";

    public int PlanetId { get; set; }

    public string PlanetName { get; set; } = "";

    public string PlanetType { get; set; } = "";

    public static List<Population> Build(
        IEnumerable<Cell> cells,
        IEnumerable<BlackHoleUniverse.Physics.Planet>? planets = null)
    {
        var planetMap = (planets ?? Array.Empty<BlackHoleUniverse.Physics.Planet>())
            .ToDictionary(p => p.Id);

        return cells
            .Where(c => c.Alive)
            .GroupBy(c => (c.SpeciesKey, c.PlanetId))
            .Select(group =>
            {
                planetMap.TryGetValue(group.Key.PlanetId, out var planet);
                var dominant = group
                    .OrderByDescending(c => c.Fitness)
                    .First();
                return new Population
                {
                    SpeciesKey = group.Key.SpeciesKey,
                    Name = $"Species-{group.Key.SpeciesKey}",
                    PlanetId = group.Key.PlanetId,
                    PlanetName = planet?.Name ?? (group.Key.PlanetId == 0 ? "Global" : $"Planet-{group.Key.PlanetId}"),
                    PlanetType = planet?.TypeName ?? "Unknown",
                    Count = group.Count(),
                    Generation = group.Max(c => c.Generation),
                    AverageEnergy = group.Average(c => c.Energy),
                    AverageFitness = group.Average(c => c.Fitness),
                    AverageSize = group.Average(c => c.Size),
                    IsProducer = group.Count(c => c.IsProducer) * 2 >=
                                 group.Count(),
                    TrophicLevel = dominant.TrophicLevel
                };
            })
            .OrderByDescending(p => p.Count)
            .ToList();
    }
}
