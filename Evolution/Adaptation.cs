using BlackHoleUniverse.Biology;
using BlackHoleUniverse.Core;

namespace BlackHoleUniverse.Evolution;

/// <summary>
/// Cevresel stresin hucre enerjisine etkisi.
/// Zamanla dayaniklilik geni secilir.
/// </summary>
public static class Adaptation
{
    private const double OptimumTemperature = 300.0;

    public static void Apply(
        Cell cell,
        WorldState world,
        double dt)
    {
        if (!cell.Alive)
            return;

        var environment = world.Environment;

        double resilience = Genetics.Trait(
            cell.Genome, Genetics.GeneResilience);

        double tolerance =
            50.0 + 150.0 * resilience;

        double distance = Math.Abs(
            environment.Temperature - OptimumTemperature);

        if (distance <= tolerance)
            return;

        double penalty =
            (distance - tolerance) / OptimumTemperature *
            (1.0 - resilience) *
            cell.Size * dt;

        cell.Energy -= penalty;

        if (cell.Energy <= 0.0)
        {
            cell.Energy = 0.0;
            cell.Alive = false;
        }
    }

    public static double Stress(
        Cell cell,
        WorldState world)
    {
        double resilience = Genetics.Trait(
            cell.Genome, Genetics.GeneResilience);

        double tolerance =
            50.0 + 150.0 * resilience;

        double distance = Math.Abs(
            world.Environment.Temperature -
            OptimumTemperature);

        return Math.Max(
            0.0, distance - tolerance) /
            OptimumTemperature;
    }
}
