using BlackHoleUniverse.Physics;

namespace BlackHoleUniverse.Chemistry;

public enum Element
{
    Hydrogen,
    Helium,
    Carbon,
    Nitrogen,
    Oxygen,
    Iron
}

public sealed class Atom
{
    public int Id { get; set; }

    public Element Kind { get; set; }

    public Vec3 Position { get; set; }

    public Vec3 Velocity { get; set; }

    public bool Alive { get; set; } = true;

    public double Radius =>
        0.05 * Math.Cbrt(Math.Max(Mass, 0.001));

    public double Mass => Kind switch
    {
        Element.Hydrogen => 1.0,
        Element.Helium => 4.0,
        Element.Carbon => 12.0,
        Element.Nitrogen => 14.0,
        Element.Oxygen => 16.0,
        Element.Iron => 56.0,
        _ => 1.0
    };

    public string Symbol => Kind switch
    {
        Element.Hydrogen => "H",
        Element.Helium => "He",
        Element.Carbon => "C",
        Element.Nitrogen => "N",
        Element.Oxygen => "O",
        Element.Iron => "Fe",
        _ => "?"
    };

    public override string ToString()
        => $"{Symbol}#{Id}";
}
