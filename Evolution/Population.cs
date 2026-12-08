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

    public static List<Population> Build(
        IEnumerable<Cell> cells)
    {
        return cells
            .Where(c => c.Alive)
            .GroupBy(c => c.SpeciesKey)
            .Select(group => new Population
            {
                SpeciesKey = group.Key,
                Name = $"Tur-{group.Key}",
                Count = group.Count(),
                Generation = group.Max(c => c.Generation),
                AverageEnergy = group.Average(c => c.Energy),
                AverageFitness = group.Average(c => c.Fitness),
                AverageSize = group.Average(c => c.Size),
                IsProducer = group.Count(c => c.IsProducer) * 2 >=
                             group.Count(),
                TrophicLevel = group
                    .OrderByDescending(c => c.Fitness)
                    .First()
                    .TrophicLevel
            })
            .OrderByDescending(p => p.Count)
            .ToList();
    }
}
