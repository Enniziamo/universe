using BlackHoleUniverse.Core;
using BlackHoleUniverse.Evolution;
using BlackHoleUniverse.Physics;

namespace BlackHoleUniverse.Biology;

public sealed class Cell
{
    public int Id { get; set; }

    public DNA Genome { get; set; } = new();

    public double Energy { get; set; } = 50.0;

    public double Age { get; set; }

    public bool Alive { get; set; } = true;

    public bool IsProducer { get; set; }

    public Vec3 Position { get; set; }

    public int PlanetId { get; set; }

    public int Generation { get; set; }

    public double Fitness { get; set; }

    public double Size =>
        0.5 + Genetics.Trait(Genome, Genetics.GeneSize);

    public double Lifespan =>
        80.0 + Genetics.Trait(
            Genome, Genetics.GeneLifespan) * 600.0;

    public double ReproductionThreshold =>
        55.0 + Genetics.Trait(
            Genome, Genetics.GeneSize) * 45.0;

    public string SpeciesKey => Genetics.SpeciesKey(Genome);

    public string TrophicLevel =>
        IsProducer
            ? "Producer"
            : Genetics.Trait(
                Genome, Genetics.GeneAggression) > 0.55
                ? "Carnivore"
                : "Herbivore";

    public override string ToString()
        => $"Cell#{Id} [{TrophicLevel}] " +
           $"energy={Energy:F1} age={Age:F1}";
}
