using BlackHoleUniverse.Core;
using BlackHoleUniverse.Evolution;

namespace BlackHoleUniverse.Biology;

/// <summary>
/// Hucre enerji butcesi: ureticiler isik/kimyasal enerji,
/// tuketiciler cevre kaynagi kullanir.
/// </summary>
public static class Metabolism
{
    public static void Process(
        Cell cell,
        WorldState world,
        double dt)
    {
        if (!cell.Alive)
            return;

        var environment = world.Environment;

        double metabolism =
            0.4 + Genetics.Trait(
                cell.Genome, Genetics.GeneMetabolism);

        double size =
            cell.Size;

        double resilience =
            Genetics.Trait(
                cell.Genome, Genetics.GeneResilience);

        if (cell.IsProducer)
        {
            double light = 0.5 + environment.Water;

            double gain =
                (1.5 + 5.0 * metabolism) *
                light * dt;

            cell.Energy += gain;

            environment.ResourceLevel =
                Math.Min(
                    5000.0,
                    environment.ResourceLevel + gain * 0.4);
        }
        else
        {
            double demand =
                (0.8 + 1.2 * metabolism) *
                size * dt;

            double gain = Math.Min(
                environment.ResourceLevel, demand);

            cell.Energy += gain;
            environment.ResourceLevel -= gain;
        }

        double maintenance =
            (0.7 + 0.9 * size) * dt;

        double optimum = 300.0;
        double tolerance =
            60.0 + 180.0 * resilience;

        double distance = Math.Abs(
            environment.Temperature - optimum);

        if (distance > tolerance)
        {
            maintenance +=
                (distance - tolerance) / optimum *
                (1.0 - resilience) *
                size * 2.0 * dt;
        }

        maintenance +=
            environment.Radiation *
            (1.0 - resilience) * 0.5 * dt;

        cell.Energy -= maintenance;
        cell.Age += dt;

        if (cell.Energy <= 0.0)
        {
            cell.Energy = 0.0;
            cell.Alive = false;
        }
    }
}
