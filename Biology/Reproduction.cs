using BlackHoleUniverse.Core;
using BlackHoleUniverse.Evolution;
using BlackHoleUniverse.Physics;

namespace BlackHoleUniverse.Biology;

public static class Reproduction
{
    public static Cell? TryDivide(
        Cell parent,
        WorldState world,
        double dt)
    {
        if (!parent.Alive)
            return null;

        if (parent.Age < 12.0)
            return null;

        if (world.LivingCellCount >=
            world.Environment.CarryingCapacity)
        {
            return null;
        }

        if (parent.Energy < parent.ReproductionThreshold)
            return null;

        double reproduction =
            Genetics.Trait(
                parent.Genome,
                Genetics.GeneReproduction);

        double chance = 0.03 + 0.20 * reproduction;

        if (!world.Random.Chance(chance * dt))
            return null;

        double cost =
            parent.ReproductionThreshold * 0.75;

        parent.Energy -= cost;

        var childGenome = Mutation.CreateMutated(
            parent.Genome,
            world.Random,
            Mutation.MutationRate(parent.Genome));

        bool producer = parent.IsProducer;

        // Nadir yatay gecis: trofik seviye degisebilir.
        if (world.Random.Chance(0.01))
            producer = !producer;

        var child = new Cell
        {
            Id = world.NewId(),
            Genome = childGenome,
            Energy = Math.Max(20.0, cost * 0.6),
            Age = 0.0,
            Alive = true,
            IsProducer = producer,
            Generation = parent.Generation + 1,
            Position = parent.Position + new Vec3(
                world.Random.Gaussian() * 0.5,
                world.Random.Gaussian() * 0.5,
                world.Random.Gaussian() * 0.5)
        };

        return child;
    }
}
