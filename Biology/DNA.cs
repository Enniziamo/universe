using BlackHoleUniverse.Core;

namespace BlackHoleUniverse.Biology;

/// <summary>Bir canlinin kalitsal genomu (0..1 arasi genler).</summary>
public sealed class DNA
{
    public double[] Genes { get; set; } = Array.Empty<double>();

    public static DNA Create(RandomManager random)
    {
        var genes = new double[Evolution.Genetics.GeneCount];

        for (int i = 0; i < genes.Length; i++)
            genes[i] = random.NextDouble();

        return new DNA { Genes = genes };
    }

    public DNA Clone()
        => new() { Genes = (double[])Genes.Clone() };

    public double Get(int index)
        => index >= 0 && index < Genes.Length
            ? Math.Clamp(Genes[index], 0.0, 1.0)
            : 0.5;

    public double Similarity(DNA other)
    {
        int length = Math.Min(
            Genes.Length, other.Genes.Length);

        if (length == 0)
            return 0.0;

        double sum = 0.0;

        for (int i = 0; i < length; i++)
        {
            sum += 1.0 - Math.Min(
                1.0, Math.Abs(Genes[i] - other.Genes[i]));
        }

        return sum / length;
    }

    public override string ToString()
        => Evolution.Genetics.SpeciesKey(this);
}
