using BlackHoleUniverse.Core;

namespace BlackHoleUniverse.Physics;

public enum StarKind
{
    Protostar,
    MainSequence,
    RedGiant,
    WhiteDwarf,
    NeutronStar
}

/// <summary>
/// Basitleştirilmiş yıldız/kompakt nesne modeli.
/// Kütle birimi "güneş kütlesi" benzeri simülasyon birimidir.
/// </summary>
public sealed class Star
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public StarKind Kind { get; set; } = StarKind.Protostar;

    public Vec3 Position { get; set; }

    public Vec3 Velocity { get; set; }

    public double Mass { get; set; } = 1.0;

    public double Radius { get; set; } = 1.0;

    public double SurfaceTemperatureK { get; set; } = 3000.0;

    public double Luminosity { get; set; } = 1.0;

    public double AgeMyr { get; set; }

    public bool Alive { get; set; } = true;

    public string KindName => Kind switch
    {
        StarKind.Protostar => "Protostar",
        StarKind.MainSequence => "Main Sequence",
        StarKind.RedGiant => "Red Giant",
        StarKind.WhiteDwarf => "White Dwarf",
        StarKind.NeutronStar => "Neutron Star",
        _ => "Star"
    };

    public static Star Create(RandomManager random, int id, double radius)
    {
        double mass = SampleMass(random);
        var kind = KindFromMass(mass);
        var (r, t, l) = PropertiesFor(kind, mass, random);

        return new Star
        {
            Id = id,
            Name = $"Star-{id:000}",
            Kind = kind,
            Mass = mass,
            Radius = r,
            SurfaceTemperatureK = t,
            Luminosity = l,
            Position = RandomPointInSphere(random, radius),
            Velocity = new Vec3(
                random.Gaussian() * 0.01,
                random.Gaussian() * 0.01,
                random.Gaussian() * 0.01)
        };
    }

    private static double SampleMass(RandomManager random)
    {
        // Basit IMF benzeri dağılım: çoğunluk küçük, az sayıda büyük.
        double u = Math.Max(0.0001, random.NextDouble());
        return Math.Clamp(0.2 * Math.Pow(u, -0.7), 0.2, 25.0);
    }

    private static StarKind KindFromMass(double mass)
    {
        // Başlangıç anlık görüntüsü: büyük kütleler daha ileri evrede görünsün.
        if (mass >= 10.0) return StarKind.NeutronStar; // çekirdek çökmesi kalıntısı
        if (mass >= 2.5) return StarKind.RedGiant;
        if (mass >= 0.9) return StarKind.MainSequence;
        return StarKind.Protostar;
    }

    private static (double radius, double tempK, double luminosity)
        PropertiesFor(StarKind kind, double mass, RandomManager random)
    {
        return kind switch
        {
            StarKind.Protostar => (
                Math.Max(0.4, 0.8 * Math.Pow(mass, 0.8)),
                2500 + random.NextDouble() * 1500,
                0.2 * Math.Pow(mass, 2.0)),

            StarKind.MainSequence => (
                Math.Pow(mass, 0.8),
                3500 + 2200 * Math.Pow(mass, 0.55),
                Math.Pow(mass, 3.5)),

            StarKind.RedGiant => (
                20 + mass * 8,
                3200 + random.NextDouble() * 800,
                200 + mass * 120),

            StarKind.WhiteDwarf => (
                0.012,
                8000 + random.NextDouble() * 20000,
                0.001 + random.NextDouble() * 0.01),

            // Nötron yıldızı: çok küçük yarıçap, çok yüksek sıcaklık.
            StarKind.NeutronStar => (
                0.00002, // ~12 km ölçeğinin simülasyon temsili
                600000 + random.NextDouble() * 400000,
                0.2 + random.NextDouble() * 0.5),

            _ => (1.0, 5800.0, 1.0)
        };
    }

    private static Vec3 RandomPointInSphere(
        RandomManager random,
        double radius)
    {
        double r = radius * Math.Cbrt(random.NextDouble());
        double theta = random.Range(0.0, 2.0 * Math.PI);
        double phi = Math.Acos(random.Range(-1.0, 1.0));

        return new Vec3(
            r * Math.Sin(phi) * Math.Cos(theta),
            r * Math.Sin(phi) * Math.Sin(theta),
            r * Math.Cos(phi));
    }
}
