using BlackHoleUniverse.Core;
using BlackHoleUniverse.Storage;
using BlackHoleUniverse.Universe;

namespace BlackHoleUniverse.Web;

/// <summary>
/// Owns the simulation and exposes the latest monitor snapshot to Blazor components.
/// </summary>
public sealed class SimulationService : IAsyncDisposable
{
    private readonly SimulationConfig config;
    private readonly UniverseDatabase database;
    private readonly CheckpointManager checkpoints;
    private readonly EventLogger logger;
    private readonly CancellationTokenSource cts = new();
    private Task? runTask;

    public WorldState World { get; }
    public UniverseMonitor Monitor { get; }
    public EventLogger Logger => logger;
    public SimulationConfig Config => config;

    public SimulationService(SimulationConfig config)
    {
        this.config = config;
        database = new UniverseDatabase("universe.db");
        checkpoints = new CheckpointManager(database);

        var loaded = checkpoints.Load(config);
        bool resumed = loaded != null;
        World = loaded ?? BigBang.Create(config);
        logger = new EventLogger(database, World.Clock);

        if (resumed)
        {
            logger.Log($"Saved universe resumed. Age: {World.Age:F1} Myr, Tick: {World.Tick}.");
        }
        else
        {
            logger.Log(BigBang.Announcement(World));
        }

        Monitor = new UniverseMonitor(World, logger);
    }

    public void Start()
    {
        if (runTask != null) return;

        var engine = new SimulationEngine(config, World, checkpoints, logger, Monitor);
        runTask = Task.Run(() => engine.RunAsync(cts.Token));
    }

    public async ValueTask DisposeAsync()
    {
        cts.Cancel();
        if (runTask != null)
        {
            try { await runTask; }
            catch (OperationCanceledException) { }
        }
        cts.Dispose();
    }
}
