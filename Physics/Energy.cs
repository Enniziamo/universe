namespace BlackHoleUniverse.Physics;

public static class Energy
{
    public const double SpeedOfLight = 299792458.0;

    public static double Kinetic(double mass, Vec3 velocity)
        => 0.5 * mass * velocity.LengthSquared;

    public static double Gravitational(
        double mass1,
        double mass2,
        double distance)
    {
        return -Gravity.G * mass1 * mass2 /
               Math.Max(distance, 1.0e-6);
    }

    public static double Thermal(
        double temperature,
        double particleCount)
    {
        // Boltzmann sabiti keyfi birimlerde.
        const double k = 8.617333262e-5;
        return particleCount * k * Math.Max(temperature, 0.0);
    }

    public static double MassToEnergy(double mass)
        => mass * SpeedOfLight * SpeedOfLight;

    public static double TotalMechanicalEnergy(
        IReadOnlyList<Matter> bodies)
    {
        double total = 0.0;

        for (int i = 0; i < bodies.Count; i++)
        {
            if (!bodies[i].Alive)
                continue;

            total += bodies[i].KineticEnergy;

            for (int j = i + 1; j < bodies.Count; j++)
            {
                if (!bodies[j].Alive)
                    continue;

                total += Gravitational(
                    bodies[i].Mass,
                    bodies[j].Mass,
                    Vec3.Distance(
                        bodies[i].Position,
                        bodies[j].Position));
            }
        }

        return total;
    }
}
