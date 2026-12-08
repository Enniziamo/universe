using System.Text.Json;
using BlackHoleUniverse.Core;
using BlackHoleUniverse.Universe;

namespace BlackHoleUniverse.Storage
{
    public class CheckpointManager
    {
        private static readonly JsonSerializerOptions JsonOptions =
            new()
            {
                WriteIndented = false
            };

        private readonly UniverseDatabase database;

        public CheckpointManager(UniverseDatabase database)
        {
            this.database = database;
        }

        public void Save(WorldState world)
        {
            var state = new CheckpointState
            {
                Tick = world.Tick,
                UniverseAge = world.Clock.UniverseAge,
                RandomState = world.Random.State,
                SavedAtUtc = DateTime.UtcNow,
                Status = "Running",
                WorldJson = JsonSerializer.Serialize(
                    world, JsonOptions)
            };

            database.SaveCheckpoint(state);
        }

        /// <summary>
        /// Kayit varsa tam evreni, yoksa null dondurur.
        /// </summary>
        public WorldState? Load(SimulationConfig config)
        {
            var state = database.LoadCheckpoint();

            if (state == null)
                return null;

            WorldState? world = null;

            if (!string.IsNullOrWhiteSpace(state.WorldJson))
            {
                try
                {
                    world = JsonSerializer.Deserialize<WorldState>(
                        state.WorldJson, JsonOptions);
                }
                catch (JsonException)
                {
                    world = null;
                }
            }

            world ??= BigBang.Create(config);

            world.Clock.Restore(state.UniverseAge);
            world.Random.Restore(state.RandomState);
            world.Tick = state.Tick;

            // Backward-compat: older saves didn't have star/planet systems.
            EnsureCelestialBodies(world, config);

            return world;
        }
        private static void EnsureCelestialBodies(WorldState world, SimulationConfig config)
        {
            if (world.Stars.Count > 0 || world.Planets.Count > 0)
                return;

            int starCount = Math.Clamp(config.InitialStarCount, 6, 40);
            for (int i = 0; i < starCount; i++)
            {
                var star = BlackHoleUniverse.Physics.Star.Create(world.Random, world.NewId(), config.InitialUniverseRadius * 0.8);
                world.Stars.Add(star);

                int planetCount = world.Random.Next(2, 7);
                for (int p = 0; p < planetCount; p++)
                {
                    var planet = BlackHoleUniverse.Physics.Planet.Create(
                        world.Random,
                        world.NewId(),
                        star,
                        p,
                        star.SurfaceTemperatureK);
                    planet.UpdateOrbit(world.Age, star.Position);
                    world.Planets.Add(planet);
                }
            }
        }
    }
}
