namespace BlackHoleUniverse.Physics;

public enum MatterKind
{
    Gas,
    Dust,
    Star,
    Remnant
}

/// <summary>Evrenin ilk madde parcacigi (gaz/toz bulutu).</summary>
public sealed class Matter
{
    public int Id { get; set; }

    public MatterKind Kind { get; set; } = MatterKind.Gas;

    public double Mass { get; set; } = 1.0;

    public Vec3 Position { get; set; }

    public Vec3 Velocity { get; set; }

    public bool Alive { get; set; } = true;

    public double Radius =>
        0.12 * Math.Cbrt(Math.Max(Mass, 0.001));

    public double KineticEnergy =>
        0.5 * Mass * Velocity.LengthSquared;
}
