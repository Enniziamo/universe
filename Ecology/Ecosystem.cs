using BlackHoleUniverse.Biology;
using BlackHoleUniverse.Core;
using BlackHoleUniverse.Evolution;
using BlackHoleUniverse.Physics;
using BlackHoleUniverse.Universe;

namespace BlackHoleUniverse.Ecology;

/// <summary>
/// Cevre, metabolizma, besin zinciri, ureme ve secilimi
/// her fizik adiminda birlikte isletir.
/// </summary>
public sealed class Ecosystem
{
    private readonly SimulationConfig config;

    public Ecosystem(SimulationConfig config)
    {
        this.config = config;
    }

    public void Step(WorldState world, double dt)
    {
        UpdateEnvironment(world, dt);

        if (!world.LifeStarted)
        {
            TryStartLife(world);

            if (!world.LifeStarted)
                return;
        }

        var snapshot = world.Cells
            .Where(c => c.Alive)
            .ToList();

        foreach (var cell in snapshot)
        {
            if (!cell.Alive)
                continue;

            Metabolism.Process(cell, world, dt);

            if (!cell.Alive)
                continue;

            Adaptation.Apply(cell, world, dt);

            if (!cell.Alive)
                continue;

            FoodChain.TryPredate(cell, world, dt);
        }

        var newborns = new List<Cell>();

        foreach (var cell in world.Cells)
        {
            if (!cell.Alive)
                continue;

            var child = Reproduction.TryDivide(
                cell, world, dt);

            if (child != null)
                newborns.Add(child);
        }

        if (newborns.Count > 0)
            world.Cells.AddRange(newborns);

        NaturalSelection.Apply(world, dt);

        world.Populations = Population.Build(world.Cells);
    }

    private static void UpdateEnvironment(
        WorldState world,
        double dt)
    {
        var environment = world.Environment;

        environment.Temperature = world.Temperature;

        environment.Radiation = Math.Max(
            0.0,
            1.0 - world.Age / 60.0);

        environment.Water = Math.Clamp(
            0.30 + 0.30 * Math.Exp(-world.Age / 800.0),
            0.0, 1.0);

        double producers = world.Cells
            .Count(c => c.Alive && c.IsProducer);

        double organic = world.OrganicMoleculeCount;

        environment.ResourceLevel = Math.Min(
            5000.0,
            environment.ResourceLevel +
            (0.2 +
             organic * 0.02 +
             producers * 0.08) * dt);

        environment.Oxygen = Math.Min(
            1.0,
            environment.Oxygen +
            producers * 0.0008 * dt);
    }

    private void TryStartLife(WorldState world)
    {
        if (!config.EnableLife)
            return;

        if (world.Temperature >
            UniverseRules.LifeTemperature)
        {
            return;
        }

        if (world.OrganicMoleculeCount <
            UniverseRules.MinOrganicForLife)
        {
            return;
        }

        if (world.Environment.Habitability < 0.15)
            return;

        const int initialCells = 30;

        for (int i = 0; i < initialCells; i++)
        {
            var genome = DNA.Create(world.Random);

            world.Cells.Add(new Cell
            {
                Id = world.NewId(),
                Genome = genome,
                Energy = 90.0,
                Age = 0.0,
                Alive = true,
                IsProducer = i < initialCells / 2,
                Generation = 0,
                Position = new Vec3(
                    world.Random.Gaussian() * 2.0,
                    world.Random.Gaussian() * 2.0,
                    world.Random.Gaussian() * 2.0)
            });
        }

        world.Environment.ResourceLevel = Math.Max(
            world.Environment.ResourceLevel, 250.0);

        world.LifeStarted = true;
        world.Populations = Population.Build(world.Cells);
    }
}
