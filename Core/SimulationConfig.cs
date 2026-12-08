namespace BlackHoleUniverse.Core;

public class SimulationConfig
{
    public string UniverseName { get; set; }
        = "BlackHole Universe";

    /// <summary>Deterministik evren tohumu.</summary>
    public ulong Seed { get; set; } = 2026;

    public double InitialTime { get; set; } = 0;

    /// <summary>
    /// Bir gercek saniyede ilerleyen sanal sure (milyon yil).
    /// 20 => evren ~14 saniyede yasam cagina ulasir.
    /// </summary>
    public double TimeScale { get; set; } = 20;

    /// <summary>Her kac gercek saniyede kayit alinacak?</summary>
    public int CheckpointIntervalSeconds { get; set; } = 30;

    /// <summary>Tek bir fizik adiminin maksimum uzunlugu (milyon yil).</summary>
    public double MaxPhysicsStep { get; set; } = 1.0;

    public bool AutoSave { get; set; } = true;

    public int InitialMatterCount { get; set; } = 256;

    public double InitialUniverseRadius { get; set; } = 40.0;

    /// <summary>Bellek/snapshot siniri.</summary>
    public int MaxAtoms { get; set; } = 12000;

    public int CarryingCapacity { get; set; } = 600;

    public int InitialStarCount { get; set; } = 16;

    public bool EnableLife { get; set; } = true;

    public int StatusIntervalTicks { get; set; } = 25;

    /// <summary>Yerel web panelini ac.</summary>
    public bool EnableWebDashboard { get; set; } = true;

    /// <summary>
    /// Panelin dinleyecegi yerel port. Doluysa 5080-5089
    /// araliginda bos bir port denenir.
    /// </summary>
    public int WebPort { get; set; } = 5080;
}
