using BlackHoleUniverse.Biology;
using BlackHoleUniverse.Core;

namespace BlackHoleUniverse.Evolution;

/// <summary>Yas, uygunluk ve olum secimi.</summary>
public static class NaturalSelection
{
    public static void Apply(
        WorldState world,
        double dt)
    {
        foreach (var cell in world.Cells)
        {
            if (!cell.Alive)
                continue;

            cell.Fitness = ComputeFitness(cell, world);

            if (cell.Age > cell.Lifespan)
            {
                cell.Alive = false;
                cell.Energy = 0.0;
            }

            if (cell.Energy > 250.0)
                cell.Energy = 250.0;
        }

        world.Cells.RemoveAll(c => !c.Alive);

        int capacity = Math.Max(
            10, (int)world.Environment.CarryingCapacity);

        if (world.Cells.Count <= capacity)
            return;

        var weakest = world.Cells
            .OrderBy(c => c.Fitness)
            .Take(world.Cells.Count - capacity)
            .ToList();

        foreach (var cell in weakest)
            cell.Alive = false;

        world.Cells.RemoveAll(c => !c.Alive);
    }

    public static double ComputeFitness(
        Cell cell,
        WorldState world)
    {
        var environment = world.Environment;

        double fitness = cell.Energy;

        double resilience = Genetics.Trait(
            cell.Genome, Genetics.GeneResilience);

        double distance = Math.Abs(
            environment.Temperature - 300.0);

        fitness += resilience *
                   Math.Max(0.0, 220.0 - distance) * 0.15;

        fitness += cell.Generation * 0.05;

        if (cell.IsProducer)
            fitness += 8.0;

        fitness += Genetics.Trait(
            cell.Genome, Genetics.GeneSocial) * 4.0;

        return fitness;
    }
}
