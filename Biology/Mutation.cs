using BlackHoleUniverse.Core;
using BlackHoleUniverse.Evolution;

namespace BlackHoleUniverse.Biology;

public static class Mutation
{
    public static void Apply(
        DNA dna,
        RandomManager random,
        double rate)
    {
        for (int i = 0; i < dna.Genes.Length; i++)
        {
            if (!random.Chance(rate))
                continue;

            double delta = random.Gaussian() * 0.12;

            dna.Genes[i] =
                Math.Clamp(dna.Genes[i] + delta, 0.0, 1.0);
        }
    }

    public static DNA CreateMutated(
        DNA parent,
        RandomManager random,
        double rate)
    {
        var child = parent.Clone();

        Apply(child, random, rate);

        return child;
    }

    public static double MutationRate(
        DNA dna,
        double baseRate = 0.06)
    {
        // Dusuk metabolik verimlilik daha yuksek mutasyon orani.
        double efficiency = Genetics.Trait(
            dna, Genetics.GeneEfficiency);

        return baseRate * (1.5 - efficiency);
    }
}
