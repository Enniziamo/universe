using BlackHoleUniverse.Core;

namespace BlackHoleUniverse.Physics;

/// <summary>
/// Evrenin soguma egrisi. Sicaklik yasla birlikte hizla duser;
/// kimya ve yasam esikleri bu egriye gore acilir.
/// </summary>
public static class Thermodynamics
{
    public const double CmbTemperatureToday = 2.725;

    public static double TemperatureAt(double age)
    {
        double safeAge = Math.Max(age, 0.0);

        return 1.0e10 / (1.0 + safeAge * 1.0e5)
               + CmbTemperatureToday;
    }

    public static void Update(WorldState world)
    {
        world.Temperature = TemperatureAt(world.Age);
    }

    public static double Entropy(
        IReadOnlyList<double> probabilities)
    {
        double entropy = 0.0;

        foreach (double probability in probabilities)
        {
            if (probability <= 0.0)
                continue;

            entropy -= probability *
                       Math.Log(probability);
        }

        return entropy;
    }

    public static double EquilibriumEnergy(double temperature)
        => 8.617333262e-5 * Math.Max(temperature, 0.0);
}
