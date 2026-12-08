using BlackHoleUniverse.Biology;
using BlackHoleUniverse.Core;
using BlackHoleUniverse.Evolution;
using BlackHoleUniverse.Physics;
using BlackHoleUniverse.Universe;

namespace BlackHoleUniverse.Ecology;

/// <summary>
/// Planet-aware ecosystem: environment updates, life seeding on habitable planets,
/// metabolism/food chain/reproduction per planet, and global population stats.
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
        UpdatePlanets(world, dt);

        if (!world.LifeStarted)
        {
            TryStartLife(world);

            if (!world.LifeStarted)
                return;
        }

        // Process each living cell. We snapshot to allow safe iteration when reproducing.
        var snapshot = world.Cells
            .Where(c => c.Alive)
            .ToList();

        foreach (var cell in snapshot)
        {
            if (!cell.Alive)
                continue;

            var planet = ResolvePlanet(world, cell.PlanetId);
            if (planet != null)
            {
                // Keep cell loosely anchored near its planet.
                cell.Position = planet.Position + ClampOffset(cell.Position - planet.Position, 2.5);
            }

            Metabolism.Process(cell, world, dt, planet);

            if (!cell.Alive)
                continue;

            Adaptation.Apply(cell, world, dt);

            if (!cell.Alive)
                continue;

            // Predation only among same-planet cells (enforced in FoodChain).
            FoodChain.TryPredate(cell, world, dt);
        }

        var newborns = new List<Cell>();

        foreach (var cell in world.Cells)
        {
            if (!cell.Alive)
                continue;

            var child = Reproduction.TryDivide(cell, world, dt);
            if (child != null)
            {
                // Inherit planet and place near parent.
                child.PlanetId = cell.PlanetId;
                child.Position = cell.Position + new Vec3(
                    world.Random.Gaussian() * 0.2,
                    world.Random.Gaussian() * 0.2,
                    world.Random.Gaussian() * 0.2);
                newborns.Add(child);
            }
        }

        if (newborns.Count > 0)
            world.Cells.AddRange(newborns);

        NaturalSelection.Apply(world, dt);

        world.Populations = Population.Build(world.Cells, world.Planets);

        // Update life markers per planet.
        foreach (var planet in world.Planets)
        {
            planet.HasLife = world.Cells.Any(c => c.Alive && c.PlanetId == planet.Id);
        }
    }

    private static void UpdateEnvironment(WorldState world, double dt)
    {
        var environment = world.Environment;

        environment.Temperature = world.Temperature;

        environment.Radiation = Math.Max(
            0.0,
            1.0 - world.Age / 60.0);

        // Global water/oxygen are coarse averages; planets carry local values.
        double avgWater = world.Planets.Count > 0
            ? world.Planets.Average(p => p.Water)
            : 0.55;
        double avgOxygen = world.Planets.Count > 0
            ? world.Planets.Average(p => p.Oxygen)
            : 0.0;

        environment.Water = Math.Clamp(avgWater, 0.0, 1.0);
        environment.Oxygen = Math.Clamp(avgOxygen, 0.0, 1.0);

        double producers = world.Cells.Count(c => c.Alive && c.IsProducer);
        double organic = world.OrganicMoleculeCount;

        environment.ResourceLevel = Math.Min(
            5000.0,
            environment.ResourceLevel +
            (0.2 + organic * 0.02 + producers * 0.08) * dt);
    }

    private static void UpdatePlanets(WorldState world, double dt)
    {
        var starById = world.Stars.Where(s => s.Alive).ToDictionary(s => s.Id);

        foreach (var planet in world.Planets)
        {
            if (starById.TryGetValue(planet.StarId, out var star))
            {
                planet.UpdateOrbit(world.Age, star.Position);

                // Slow atmospheric evolution from local producers.
                int localProducers = world.Cells.Count(c => c.Alive && c.PlanetId == planet.Id && c.IsProducer);
                if (localProducers > 0)
                {
                    planet.Oxygen = Math.Min(1.0, planet.Oxygen + localProducers * 0.0005 * dt);
                    planet.Water = Math.Clamp(planet.Water + localProducers * 0.00002 * dt, 0.0, 1.0);
                }
            }

            // Gentle thermal drift toward star-driven baseline is already baked in;
            // keep values stable.
            planet.Oxygen = Math.Clamp(planet.Oxygen, 0.0, 1.0);
            planet.Water = Math.Clamp(planet.Water, 0.0, 1.0);
        }
    }

    private void TryStartLife(WorldState world)
    {
        if (!config.EnableLife)
            return;

        if (world.Temperature > UniverseRules.LifeTemperature)
            return;

        if (world.OrganicMoleculeCount < UniverseRules.MinOrganicForLife)
            return;

        // Pick habitable planets. Life can emerge independently on multiple worlds.
        var candidates = world.Planets
            .Where(p => p.IsHabitable)
            .OrderByDescending(p => p.HabitabilityScore)
            .Take(3)
            .ToList();

        // Fallback: if no planets exist yet, keep old behavior (global life).
        if (candidates.Count == 0)
        {
            if (world.Planets.Count > 0)
                return; // planets exist but none habitable yet

            SeedCells(world, planetId: 0, center: Vec3.Zero, count: 24);
            world.LifeStarted = true;
            world.Populations = Population.Build(world.Cells, world.Planets);
            return;
        }

        int seeded = 0;
        foreach (var planet in candidates)
        {
            // Slightly different initial mix per planet.
            int count = 18 + world.Random.Next(0, 14);
            SeedCells(world, planet.Id, planet.Position, count);
            seeded++;
        }

        if (seeded > 0)
        {
            world.Environment.ResourceLevel = Math.Max(world.Environment.ResourceLevel, 250.0);
            world.LifeStarted = true;
            world.Populations = Population.Build(world.Cells, world.Planets);
        }
    }

    private static void SeedCells(WorldState world, int planetId, Vec3 center, int count)
    {
        for (int i = 0; i < count; i++)
        {
            var genome = DNA.Create(world.Random);

            world.Cells.Add(new Cell
            {
                Id = world.NewId(),
                Genome = genome,
                Energy = 90.0,
                Age = 0.0,
                Alive = true,
                IsProducer = i < count / 2,
                Generation = 0,
                PlanetId = planetId,
                Position = center + new Vec3(
                    world.Random.Gaussian() * 1.2,
                    world.Random.Gaussian() * 1.2,
                    world.Random.Gaussian() * 1.2)
            });
        }
    }

    private static Planet? ResolvePlanet(WorldState world, int planetId)
    {
        if (planetId == 0) return null;
        // Small list; linear scan is fine.
        for (int i = 0; i < world.Planets.Count; i++)
        {
            if (world.Planets[i].Id == planetId)
                return world.Planets[i];
        }
        return null;
    }

    private static Vec3 ClampOffset(Vec3 offset, double maxLen)
    {
        double len = offset.Length;
        if (len <= maxLen || len < 1e-9) return offset;
        return offset * (maxLen / len);
    }
}
