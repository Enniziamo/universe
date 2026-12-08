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

            return world;
        }
    }
}
