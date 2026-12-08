using BlackHoleUniverse.Biology;
using BlackHoleUniverse.Core;

namespace BlackHoleUniverse.Ecology;

public static class Biodiversity
{
    public static double ShannonIndex(
        IEnumerable<Cell> cells)
    {
        var list = cells
            .Where(c => c.Alive)
            .ToList();

        if (list.Count == 0)
            return 0.0;

        double entropy = 0.0;

        foreach (var group in list.GroupBy(c => c.SpeciesKey))
        {
            double probability =
                (double)group.Count() / list.Count;

            entropy -= probability * Math.Log(probability);
        }

        return entropy;
    }

    public static double GeneticDiversity(
        IEnumerable<Cell> cells)
    {
        var list = cells
            .Where(c => c.Alive)
            .ToList();

        if (list.Count < 2)
            return 0.0;

        double sum = 0.0;
        int pairs = 0;

        for (int i = 0; i < list.Count; i++)
        {
            for (int j = i + 1; j < list.Count; j++)
            {
                sum += 1.0 - list[i].Genome
                    .Similarity(list[j].Genome);
                pairs++;
            }
        }

        return pairs == 0 ? 0.0 : sum / pairs;
    }

    public static string Report(WorldState world)
    {
        double shannon = ShannonIndex(world.Cells);
        double genetic = GeneticDiversity(world.Cells);

        return $"Shannon={shannon:F2} " +
               $"genetik={genetic:F3} " +
               $"tur={world.SpeciesCount} " +
               $"birey={world.LivingCellCount}";
    }
}
