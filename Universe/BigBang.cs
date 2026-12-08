using BlackHoleUniverse.Core;
using BlackHoleUniverse.Ecology;
using BlackHoleUniverse.Physics;

namespace BlackHoleUniverse.Universe;

/// <summary>Evreni sifirdan yaratan Buyuk Patlama.</summary>
public static class BigBang
{
    public static WorldState Create(SimulationConfig config)
    {
        var random = new RandomManager(config.Seed);

        var world = new WorldState
        {
            Random = random,
            Clock = new SimulationClock(config.InitialTime),
            Temperature = Thermodynamics.TemperatureAt(
                config.InitialTime),
            ScaleFactor = Spacetime.ScaleFactorAt(
                config.InitialTime),
            Environment = new BlackHoleUniverse.Ecology.Environment
            {
                CarryingCapacity = config.CarryingCapacity,
                ResourceLevel = 0.0,
                Water = 0.55,
                Oxygen = 0.0
            }
        };

        world.Epoch = UniverseRules.EpochName(
            world.Temperature);

        for (int i = 0; i < config.InitialMatterCount; i++)
        {
            world.Matter.Add(new Matter
            {
                Id = world.NewId(),
                Kind = MatterKind.Gas,
                Mass = random.Range(0.6, 1.8),
                Position = RandomPointInSphere(
                    random, config.InitialUniverseRadius),
                Velocity = new Vec3(
                    random.Gaussian() * 0.04,
                    random.Gaussian() * 0.04,
                    random.Gaussian() * 0.04)
            });
        }

        // Yer cekimi icin yogun tohumlar: ilk yildizlarin/deliklerin cekirdegi.
        for (int i = 0; i < 10; i++)
        {
            world.Matter.Add(new Matter
            {
                Id = world.NewId(),
                Kind = MatterKind.Star,
                Mass = random.Range(4.0, 9.0),
                Position = RandomPointInSphere(
                    random, config.InitialUniverseRadius * 0.5),
                Velocity = new Vec3(
                    random.Gaussian() * 0.02,
                    random.Gaussian() * 0.02,
                    random.Gaussian() * 0.02)
            });
        }

        // Yıldız sistemleri ve gezegenler (Big Bang sonrası oluşumun basitleştirilmiş temsili).
        CreateStarSystems(world, config, random);

        return world;
    }

    public static string Announcement(WorldState world)
    {
        return "Buyuk Patlama gerceklesti. " +
               $"Sicaklik {world.Temperature:E2} K, " +
               $"{world.LivingMatterCount} madde parcacigi, " +
               $"{world.StarCount} yildiz, {world.PlanetCount} gezegen.";
    }

    private static void CreateStarSystems(
        WorldState world,
        SimulationConfig config,
        RandomManager random)
    {
        int starCount = Math.Clamp(config.InitialStarCount, 6, 40);
        for (int i = 0; i < starCount; i++)
        {
            var star = Star.Create(random, world.NewId(), config.InitialUniverseRadius * 0.8);
            world.Stars.Add(star);

            int planetCount = random.Next(2, 7);
            for (int p = 0; p < planetCount; p++)
            {
                var planet = Planet.Create(
                    random,
                    world.NewId(),
                    star,
                    p,
                    star.SurfaceTemperatureK);
                world.Planets.Add(planet);
            }
        }
    }

    private static Vec3 RandomPointInSphere(
        RandomManager random,
        double radius)
    {
        double r = radius *
                   Math.Cbrt(random.NextDouble());

        double theta = random.Range(
            0.0, 2.0 * Math.PI);

        double phi = Math.Acos(
            random.Range(-1.0, 1.0));

        return new Vec3(
            r * Math.Sin(phi) * Math.Cos(theta),
            r * Math.Sin(phi) * Math.Sin(theta),
            r * Math.Cos(phi));
    }
}
