using BlackHoleUniverse.Physics;

namespace BlackHoleUniverse.Universe;

public sealed class BlackHole
{
    // Kara delik kutlesi gunes kutlesi cinsindendir. Gravity.G
    // simulasyon icin keyfi birimlerde oldugu icin, SI ciktilarini
    // uretmek amaciyla gercek fiziksel sabitler kullanilir.
    private const double SolarMassKg = 1.98847e30;

    private const double GravitationalConstant = 6.67430e-11;

    private const double ReducedPlanckConstant = 1.054571817e-34;

    private const double BoltzmannConstant = 1.380649e-23;

    public int Id { get; set; }

    public Vec3 Position { get; set; }

    public Vec3 Velocity { get; set; }

    public double Mass { get; set; }

    /// <summary>Son adimda yutulan kutle / adim suresi.</summary>
    public double AccretionRate { get; set; }

    public double FormedAtAge { get; set; }

    /// <summary>Yakalama yaricapi (keyfi birim).</summary>
    public double Radius =>
        0.35 * Math.Cbrt(Math.Max(Mass, 0.001));

    /// <summary>Fiziksel Schwarzschild yaricapi (metre).</summary>
    public double SchwarzschildRadius =>
        2.0 * GravitationalConstant * Mass * SolarMassKg /
        (Energy.SpeedOfLight * Energy.SpeedOfLight);

    /// <summary>Hawking sicakligi (kelvin).</summary>
    public double HawkingTemperature =>
        ReducedPlanckConstant *
        Energy.SpeedOfLight * Energy.SpeedOfLight *
        Energy.SpeedOfLight /
        (8.0 * Math.PI * GravitationalConstant *
         Mass * SolarMassKg * BoltzmannConstant);

    public void Absorb(double mass, Vec3 velocity, double dt)
    {
        if (mass <= 0.0)
            return;

        double totalMass = Mass + mass;

        // Momentum korunumu: yutulan maddenin hizi kara deligin
        // hizina kutle agirlikli olarak eklenir.
        if (totalMass > 0.0)
        {
            Velocity =
                (Velocity * Mass + velocity * mass) /
                totalMass;
        }

        Mass = totalMass;

        if (dt > 0.0)
            AccretionRate += mass / dt;
    }

    public override string ToString()
        => $"Kara delik #{Id} | Kutle: {Mass:F1} | " +
           $"Olay ufku: {SchwarzschildRadius:E2} m";
}
