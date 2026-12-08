using BlackHoleUniverse.Core;

namespace BlackHoleUniverse.Physics;

/// <summary>Genisleme ve kozmolojik olcek faktoru.</summary>
public static class Spacetime
{
    public static double ScaleFactorAt(double age)
        => 1.0 + Math.Max(age, 0.0) / 1000.0;

    public static double HubbleAt(double age)
        => 1.0 / (1000.0 + Math.Max(age, 0.0));

    public static void Update(WorldState world)
    {
        world.ScaleFactor =
            ScaleFactorAt(world.Age);
    }

    public static double ExpansionRate(WorldState world)
        => HubbleAt(world.Age) *
           Math.Max(world.ScaleFactor, 1.0e-9);
}
