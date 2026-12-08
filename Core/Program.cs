using System.Runtime.InteropServices;
using BlackHoleUniverse.Core;
using BlackHoleUniverse.Storage;
using BlackHoleUniverse.Universe;
using BlackHoleUniverse.Web;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("BLACKHOLE UNIVERSE v0.2");
        Console.WriteLine("========================");

        var config = new SimulationConfig();

        var database = new UniverseDatabase(
            "universe.db");

        var checkpoints =
            new CheckpointManager(database);

        var world = checkpoints.Load(config);

        bool resumed = world != null;

        world ??= BigBang.Create(config);

        var logger = new EventLogger(
            database, world.Clock);

        if (resumed)
        {
            logger.Log(
                $"Kayitli evren geri yuklendi. " +
                $"Yas: {world.Age:F1} Myr, " +
                $"Tick: {world.Tick}.");
        }
        else
        {
            logger.Log(BigBang.Announcement(world));
        }

        var monitor = new UniverseMonitor(world, logger);
        var dashboard = new UniverseDashboard(config, monitor);

        using var cancellation =
            new CancellationTokenSource();

        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cancellation.Cancel();
        };

        // SIGTERM (ornegin terminali kapatan servisler) icin de
        // temiz kapanis sagla.
        using var sigterm = OperatingSystem.IsWindows()
            ? null
            : PosixSignalRegistration.Create(
                PosixSignal.SIGTERM,
                context =>
                {
                    context.Cancel = true;
                    cancellation.Cancel();
                });

        if (await dashboard.StartAsync())
        {
            Console.WriteLine(
                $"Web paneli: {dashboard.Url}");
            Console.WriteLine(
                "Tarayicidan acabilirsiniz. " +
                "Durdurmak icin Ctrl+C.");
        }

        var engine = new SimulationEngine(
            config,
            world,
            checkpoints,
            logger,
            monitor);

        try
        {
            await engine.RunAsync(cancellation.Token);
        }
        finally
        {
            await dashboard.DisposeAsync();
        }

        Console.WriteLine(
            "BlackHole Universe kapatildi.");
    }
}
