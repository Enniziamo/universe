using BlackHoleUniverse.Core;

namespace BlackHoleUniverse.Physics;

public enum PlanetType
{
    Rocky,
    Ocean,
    Desert,
    GasGiant,
    IceWorld,
    Volcanic
}

public sealed class Planet
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public int StarId { get; set; }

    public string StarName { get; set; } = "";

    public PlanetType Type { get; set; } = PlanetType.Rocky;

    public double OrbitRadius { get; set; }

    public double OrbitPeriodMyr { get; set; } = 100.0;

    public double OrbitPhase { get; set; }

    public double Mass { get; set; } = 1.0;

    public double Radius { get; set; } = 1.0;

    public double SurfaceTemperatureK { get; set; } = 280.0;

    public double Water { get; set; }

    public double Oxygen { get; set; }

    public double Atmosphere { get; set; }

    public bool HasLife { get; set; }

    public Vec3 Position { get; set; }

    public string TypeName => Type switch
    {
        PlanetType.Rocky => "Rocky",
        PlanetType.Ocean => "Ocean",
        PlanetType.Desert => "Desert",
        PlanetType.GasGiant => "Gas Giant",
        PlanetType.IceWorld => "Ice World",
        PlanetType.Volcanic => "Volcanic",
        _ => "Planet"
    };

    public double HabitabilityScore
    {
        get
        {
            if (Type == PlanetType.GasGiant) return 0.0;

            double temp = Math.Max(0.0, 1.0 - Math.Abs(SurfaceTemperatureK - 288.0) / 160.0);
            double water = Math.Clamp(Water, 0.0, 1.0);
            double atmo = Math.Clamp(Atmosphere, 0.0, 1.0);
            double oxygen = Math.Clamp(Oxygen, 0.0, 1.0);
            // Oxygen is helpful but not required for life to start.
            double oxygenBonus = 0.6 + 0.4 * oxygen;
            return Math.Clamp(temp * (0.35 + 0.65 * water) * (0.25 + 0.75 * atmo) * oxygenBonus, 0.0, 1.0);
        }
    }

    public bool IsHabitable => HabitabilityScore >= 0.35 && Type != PlanetType.GasGiant;

    public void UpdateOrbit(double ageMyr, Vec3 starPosition)
    {
        double period = Math.Max(1.0, OrbitPeriodMyr);
        double angle = OrbitPhase + (ageMyr / period) * Math.PI * 2.0;
        Position = starPosition + new Vec3(
            Math.Cos(angle) * OrbitRadius,
            0.0,
            Math.Sin(angle) * OrbitRadius);
    }

    public static Planet Create(
        RandomManager random,
        int id,
        Star star,
        int index,
        double starTempK)
    {
        var type = RollType(random, index);
        double orbit = 4.0 + index * (2.8 + random.NextDouble() * 1.8);
        double baseTemp = starTempK / Math.Sqrt(orbit / 4.5);
        baseTemp = Math.Clamp(baseTemp, 40, 900);

        double water = type switch
        {
            PlanetType.Ocean => 0.75 + random.NextDouble() * 0.2,
            PlanetType.Rocky => 0.15 + random.NextDouble() * 0.5,
            PlanetType.IceWorld => 0.3 + random.NextDouble() * 0.4,
            PlanetType.Desert => random.NextDouble() * 0.08,
            PlanetType.Volcanic => random.NextDouble() * 0.15,
            _ => random.NextDouble() * 0.1
        };

        double atmosphere = type switch
        {
            PlanetType.GasGiant => 1.0,
            PlanetType.Ocean => 0.7 + random.NextDouble() * 0.3,
            PlanetType.Rocky => 0.4 + random.NextDouble() * 0.5,
            PlanetType.Desert => 0.1 + random.NextDouble() * 0.25,
            PlanetType.IceWorld => 0.2 + random.NextDouble() * 0.3,
            PlanetType.Volcanic => 0.5 + random.NextDouble() * 0.4,
            _ => 0.3
        };

        double mass = type == PlanetType.GasGiant
            ? 30 + random.NextDouble() * 120
            : 0.3 + random.NextDouble() * 2.2;

        double radius = type == PlanetType.GasGiant
            ? 3.5 + random.NextDouble() * 3.0
            : 0.5 + Math.Pow(mass, 0.35);

        double temp = type switch
        {
            PlanetType.IceWorld => Math.Min(baseTemp, 180),
            PlanetType.Volcanic => baseTemp + 120,
            PlanetType.GasGiant => baseTemp,
            _ => baseTemp
        };

        // Bias one planet per system toward habitability.
        if (index == 2 && type != PlanetType.GasGiant)
        {
            type = PlanetType.Rocky;
            temp = 260 + random.NextDouble() * 60;
            water = 0.45 + random.NextDouble() * 0.35;
            atmosphere = 0.6 + random.NextDouble() * 0.3;
        }

        var planet = new Planet
        {
            Id = id,
            Name = $"{star.Name}-P{index + 1}",
            StarId = star.Id,
            StarName = star.Name,
            Type = type,
            OrbitRadius = orbit,
            OrbitPeriodMyr = 20 + orbit * (6 + random.NextDouble() * 4),
            OrbitPhase = random.Range(0, Math.PI * 2),
            Mass = mass,
            Radius = radius,
            SurfaceTemperatureK = temp,
            Water = Math.Clamp(water, 0, 1),
            Atmosphere = Math.Clamp(atmosphere, 0, 1),
            Oxygen = 0.0
        };

        planet.UpdateOrbit(0, star.Position);
        return planet;
    }

    private static PlanetType RollType(RandomManager random, int index)
    {
        if (index >= 4) return random.Chance(0.6) ? PlanetType.GasGiant : PlanetType.IceWorld;
        double roll = random.NextDouble();
        if (roll < 0.30) return PlanetType.Rocky;
        if (roll < 0.45) return PlanetType.Ocean;
        if (roll < 0.60) return PlanetType.Desert;
        if (roll < 0.75) return PlanetType.IceWorld;
        if (roll < 0.90) return PlanetType.Volcanic;
        return PlanetType.GasGiant;
    }
}
