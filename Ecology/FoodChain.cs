using BlackHoleUniverse.Biology;
using BlackHoleUniverse.Core;
using BlackHoleUniverse.Evolution;
using BlackHoleUniverse.Physics;

namespace BlackHoleUniverse.Ecology;

public enum TrophicLevel
{
    Producer,
    Herbivore,
    Carnivore
}

/// <summary>Uretici - otcul - etcil besin zinciri.</summary>
public static class FoodChain
{
    public static TrophicLevel Classify(Cell cell)
    {
        if (cell.IsProducer)
            return TrophicLevel.Producer;

        return Genetics.Trait(
            cell.Genome, Genetics.GeneAggression) > 0.55
            ? TrophicLevel.Carnivore
            : TrophicLevel.Herbivore;
    }

    public static void TryPredate(
        Cell predator,
        WorldState world,
        double dt)
    {
        if (!predator.Alive || predator.IsProducer)
            return;

        double aggression = Genetics.Trait(
            predator.Genome, Genetics.GeneAggression);

        if (aggression < 0.35)
            return;

        var predatorLevel = Classify(predator);

        Cell? prey = null;
        double bestDistance = 2.5;

        foreach (var candidate in world.Cells)
        {
            if (!candidate.Alive || candidate.Id == predator.Id)
                continue;

            // Aynı gezegen dışındaki canlılarla doğrudan etkileşim yok.
            if (predator.PlanetId != candidate.PlanetId)
                continue;

            bool canEat = predatorLevel == TrophicLevel.Carnivore
                ? !candidate.IsProducer
                : candidate.IsProducer;

            if (!canEat)
                continue;

            // Güçlü/türe yakın avı kaçırma ihtimali.
            if (candidate.Size > predator.Size * 1.4)
                continue;

            double distance = Vec3.Distance(
                predator.Position,
                candidate.Position);

            if (distance >= bestDistance)
                continue;

            bestDistance = distance;
            prey = candidate;
        }

        if (prey == null)
            return;

        if (!world.Random.Chance(aggression * 0.5 * dt))
            return;

        double gain =
            prey.Size * 8.0 +
            prey.Energy * 0.4;

        predator.Energy += gain;

        prey.Alive = false;
        prey.Energy = 0.0;

        world.Environment.ResourceLevel = Math.Min(
            5000.0,
            world.Environment.ResourceLevel +
            prey.Size * 0.5);
    }
}
