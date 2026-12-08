using System.Text;
using BlackHoleUniverse.Biology;

namespace BlackHoleUniverse.Evolution;

/// <summary>Gen indeksleri ve gen ifadesi yardimcilari.</summary>
public static class Genetics
{
    public const int GeneCount = 8;

    public const int GeneSize = 0;
    public const int GeneMetabolism = 1;
    public const int GeneReproduction = 2;
    public const int GeneAggression = 3;
    public const int GeneResilience = 4;
    public const int GeneLifespan = 5;
    public const int GeneEfficiency = 6;
    public const int GeneSocial = 7;

    public static double Trait(DNA dna, int index)
        => dna.Get(index);

    public static string SpeciesKey(DNA dna)
    {
        var builder = new StringBuilder(8);

        for (int i = 0; i < GeneCount; i++)
        {
            int bucket = (int)Math.Clamp(
                Math.Floor(Trait(dna, i) * 5.0),
                0, 4);

            builder.Append(bucket);
        }

        return builder.ToString();
    }

    public static string Describe(DNA dna)
    {
        return $"boy={Trait(dna, GeneSize):F2} " +
               $"met={Trait(dna, GeneMetabolism):F2} " +
               $"ure={Trait(dna, GeneReproduction):F2} " +
               $"saldirgan={Trait(dna, GeneAggression):F2} " +
               $"dayaniklilik={Trait(dna, GeneResilience):F2}";
    }
}
