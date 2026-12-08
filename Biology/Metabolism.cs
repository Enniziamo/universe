using BlackHoleUniverse.Core;
using BlackHoleUniverse.Evolution;
using BlackHoleUniverse.Physics;

namespace BlackHoleUniverse.Biology;

/// <summary>
/// Cell energy budget. Producers use light/water; consumers use local resources.
/// When a planet is provided, local planet conditions drive metabolism.
/// </summary>
public static class Metabolism
{
    public static void Process(
        Cell cell,
        WorldState world,
        double dt,
        Planet? planet = null)
    {
        if (!cell.Alive)
            return;

        var environment = world.Environment;

        double localTemp = planet?.SurfaceTemperatureK ?? environment.Temperature;
        double localWater = planet?.Water ?? environment.Water;
        double localOxygen = planet?.Oxygen ?? environment.Oxygen;
        double localResources = planet != null
            ? Math.Min(environment.ResourceLevel, 5000.0) // shared pool simplified per-planet via env
            : environment.ResourceLevel;

        double metabolism =
            0.4 + Genetics.Trait(
                cell.Genome, Genetics.GeneMetabolism);

        double size = cell.Size;

        double resilience =
            Genetics.Trait(
                cell.Genome, Genetics.GeneResilience);

        if (cell.IsProducer)
        {
            double light = 0.4 + 0.6 * Math.Clamp(localWater, 0.0, 1.0);
            // Habitable temperature sweet spot boosts producers.
            double tempFactor = 1.0 - Math.Min(1.0, Math.Abs(localTemp - 295.0) / 220.0);
            light *= (0.4 + 0.6 * Math.Max(0.0, tempFactor));

            double gain = (1.5 + 5.0 * metabolism) * light * dt;
            cell.Energy += gain;

            environment.ResourceLevel = Math.Min(
                5000.0,
                environment.ResourceLevel + gain * 0.4);
        }
        else
        {
            double demand = (0.8 + 1.2 * metabolism) * size * dt;
            double available = environment.ResourceLevel;
            double gain = Math.Min(available, demand);

            cell.Energy += gain;
            environment.ResourceLevel -= gain;
        }

        double maintenance = (0.7 + 0.9 * size) * dt;

        double optimum = 295.0;
        double tolerance = 50.0 + 170.0 * resilience;

        double distance = Math.Abs(localTemp - optimum);
        if (distance > tolerance)
        {
            maintenance +=
                (distance - tolerance) / Math.Max(60.0, optimum) *
                (1.0 - resilience) *
                size * 2.0 * dt;
        }

        // Low oxygen stresses non-producers a bit (soft constraint).
        if (!cell.IsProducer)
        {
            maintenance += (1.0 - Math.Clamp(localOxygen, 0.0, 1.0)) * 0.15 * dt;
        }

        maintenance +=
            environment.Radiation *
            (1.0 - resilience) * 0.3 * dt;

        // Very low water is harsh.
        maintenance += (1.0 - Math.Clamp(localWater, 0.0, 1.0)) * 0.4 * dt;

        cell.Energy -= maintenance;
        cell.Age += dt;

        if (cell.Energy <= 0.0)
        {
            cell.Energy = 0.0;
            cell.Alive = false;
        }
    }
}
