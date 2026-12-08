using System.Diagnostics;
using System.Text;
using BlackHoleUniverse.Chemistry;
using BlackHoleUniverse.Ecology;
using BlackHoleUniverse.Physics;
using BlackHoleUniverse.Storage;
using BlackHoleUniverse.Universe;
using BlackHoleUniverse.Web;

namespace BlackHoleUniverse.Core;

public class SimulationEngine
{
    private readonly SimulationConfig config;
    private readonly WorldState world;
    private readonly CheckpointManager checkpoints;
    private readonly EventLogger logger;
    private readonly UniverseMonitor monitor;
    private readonly ChemistryEngine chemistry;
    private readonly Ecosystem ecosystem;

    private string lastEpoch = "";
    private int lastCellCount;
    private bool extinctionLogged;
    private int lastStarCount;
    private int lastNeutronStarCount;

    public SimulationEngine(
        SimulationConfig config,
        WorldState world,
        CheckpointManager checkpoints,
        EventLogger logger,
        UniverseMonitor monitor)
    {
        this.config = config;
        this.world = world;
        this.checkpoints = checkpoints;
        this.logger = logger;
        this.monitor = monitor;

        chemistry = new ChemistryEngine(config.MaxAtoms);
        ecosystem = new Ecosystem(config);

        lastEpoch = world.Epoch;
        lastCellCount = world.LivingCellCount;
        lastStarCount = world.StarCount;
        lastNeutronStarCount = world.NeutronStarCount;
    }

    public async Task RunAsync(CancellationToken token)
    {
        logger.Log("Simulasyon motoru baslatildi.");

        var timer = Stopwatch.StartNew();
        double lastTime = timer.Elapsed.TotalSeconds;
        double saveAccumulator = 0.0;

        try
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(100, token);

                double currentTime =
                    timer.Elapsed.TotalSeconds;

                double elapsed = currentTime - lastTime;
                lastTime = currentTime;

                if (elapsed <= 0.0)
                    continue;

                double simulationDelta =
                    elapsed * config.TimeScale;

                while (simulationDelta > 0.0)
                {
                    double step = Math.Min(
                        simulationDelta,
                        config.MaxPhysicsStep);

                    Step(step);
                    simulationDelta -= step;
                }

                monitor.Publish(world, logger);

                saveAccumulator += elapsed;

                if (world.Tick % config.StatusIntervalTicks == 0)
                    PrintStatus();

                if (config.AutoSave &&
                    saveAccumulator >=
                    config.CheckpointIntervalSeconds)
                {
                    checkpoints.Save(world);
                    saveAccumulator = 0.0;
                    logger.Log("Otomatik kayit alindi.");
                }
            }
        }
        catch (OperationCanceledException)
            when (token.IsCancellationRequested)
        {
            logger.Log("Simulasyon durdurma istegi alindi.");
        }
        finally
        {
            checkpoints.Save(world);
            logger.Log("Son durum kaydedildi.");
            PrintStatus();
            monitor.Publish(world, logger);
        }
    }

    private void Step(double dt)
    {
        world.Clock.Advance(dt);
        world.Tick++;

        Thermodynamics.Update(world);
        Spacetime.Update(world);

        Gravity.Step(world, dt);
        UpdateCelestialBodies(world, dt);
        chemistry.Step(world, dt);
        ecosystem.Step(world, dt);

        string epoch = UniverseRules.EpochName(
            world.Temperature);

        if (epoch != world.Epoch)
        {
            world.Epoch = epoch;
            logger.Log(
                $"{epoch}: " +
                UniverseRules.Describe(world.Temperature));
        }

        CheckMilestones();
    }

    private static void UpdateCelestialBodies(WorldState world, double dt)
    {
        // Keep star positions stable for now; planets orbit their stars.
        foreach (var planet in world.Planets)
        {
            var star = world.Stars.FirstOrDefault(s => s.Id == planet.StarId && s.Alive);
            if (star != null)
                planet.UpdateOrbit(world.Age, star.Position);
        }
    }

    private void CheckMilestones()
    {
        if (!world.FirstAtomsLogged &&
            world.LivingAtomCount > 0)
        {
            world.FirstAtomsLogged = true;

            logger.Log(
                "Ilk atomlar olustu: " +
                $"{world.LivingAtomCount} atom.");
        }

        if (!world.FirstMoleculeLogged &&
            world.LivingMoleculeCount > 0)
        {
            world.FirstMoleculeLogged = true;

            logger.Log(
                "Ilk molekuller sentezlendi: " +
                $"{world.LivingMoleculeCount} molekul.");
        }

        if (!world.FirstOrganicLogged &&
            world.OrganicMoleculeCount > 0)
        {
            world.FirstOrganicLogged = true;

            logger.Log(
                "Ilk organik bilesikler belirdi: " +
                $"{world.OrganicMoleculeCount} molekul.");
        }

        if (!world.FirstStarLogged && world.StarCount > 0)
        {
            world.FirstStarLogged = true;
            logger.Log($"Yildiz sistemleri olustu: {world.StarCount} yildiz, {world.PlanetCount} gezegen.");
        }

        if (!world.FirstPlanetLogged && world.HabitablePlanetCount > 0)
        {
            world.FirstPlanetLogged = true;
            var p = world.Planets.First(x => x.IsHabitable);
            logger.Log($"Yasanabilir gezegen bulundu: {p.Name} ({p.TypeName}, {p.SurfaceTemperatureK:F0}K).");
        }

        int neutron = world.NeutronStarCount;
        if (!world.FirstNeutronStarLogged && neutron > 0)
        {
            world.FirstNeutronStarLogged = true;
            logger.Log($"Ilk notron yildizi gozlemlendi. Toplam: {neutron}.");
        }
        else if (neutron > lastNeutronStarCount && world.FirstNeutronStarLogged)
        {
            logger.Log($"Yeni notron yildizi olustu. Toplam: {neutron}.");
        }
        lastNeutronStarCount = neutron;

        if (!world.FirstBlackHoleLogged &&
            world.BlackHoles.Count > 0)
        {
            world.FirstBlackHoleLogged = true;

            var blackHole = world.BlackHoles[0];

            logger.Log(
                "Ilk kara delik olustu. " +
                $"Kutle: {blackHole.Mass:F1}.");
        }

        int cells = world.LivingCellCount;

        if (world.LifeStarted &&
            lastCellCount == 0 &&
            cells > 0)
        {
            extinctionLogged = false;

            logger.Log(
                "Yasam basladi: " +
                $"{cells} ilk hucre, " +
                $"{world.SpeciesCount} tur.");
        }

        if (world.LifeStarted &&
            lastCellCount > 0 &&
            cells == 0 &&
            !extinctionLogged)
        {
            extinctionLogged = true;

            logger.Log(
                "Toplu yok olus: tum hucreler oldu.");
        }

        lastCellCount = cells;
    }

    private void PrintStatus()
    {
        var builder = new StringBuilder();

        builder.Append(
            $"Tick {world.Tick,6} | " +
            $"yas {world.Age,8:F1} Myr | " +
            $"T {world.Temperature,8:E1} K | " +
            $"{world.Epoch,-15}");

        Console.WriteLine(builder.ToString());

        Console.WriteLine(
            $"  madde {world.LivingMatterCount,4} | " +
            $"atom {world.LivingAtomCount,4} | " +
            $"molekul {world.LivingMoleculeCount,4} " +
            $"(organik {world.OrganicMoleculeCount,3}) | " +
            $"yildiz {world.StarCount,3} (notron {world.NeutronStarCount,2}) | " +
            $"gezegen {world.PlanetCount,3} | " +
            $"kara delik {world.BlackHoles.Count,2} | " +
            $"hucre {world.LivingCellCount,4} | " +
            $"tur {world.SpeciesCount,3}");

        if (world.LifeStarted)
        {
            Console.WriteLine(
                $"  {Biodiversity.Report(world)} | " +
                $"su {world.Environment.Water:F2} " +
                $"O2 {world.Environment.Oxygen:F2} " +
                $"kaynak {world.Environment.ResourceLevel:F0}");
        }
    }
}
