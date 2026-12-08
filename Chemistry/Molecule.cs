using BlackHoleUniverse.Physics;

namespace BlackHoleUniverse.Chemistry;

public enum MoleculeKind
{
    Hydrogen,
    Water,
    CarbonDioxide,
    Methane,
    Ammonia,
    AminoAcid,
    Nucleotide,
    OrganicPolymer
}

public sealed class Molecule
{
    public int Id { get; set; }

    public MoleculeKind Kind { get; set; }

    public Vec3 Position { get; set; }

    public Vec3 Velocity { get; set; }

    public int AtomCount { get; set; }

    public bool Alive { get; set; } = true;

    public double Radius =>
        0.08 * Math.Cbrt(Math.Max(Mass, 0.001));

    public bool IsOrganic =>
        Kind is MoleculeKind.AminoAcid
             or MoleculeKind.Nucleotide
             or MoleculeKind.OrganicPolymer;

    public double Mass => Kind switch
    {
        MoleculeKind.Hydrogen => 2.0,
        MoleculeKind.Water => 18.0,
        MoleculeKind.CarbonDioxide => 44.0,
        MoleculeKind.Methane => 16.0,
        MoleculeKind.Ammonia => 17.0,
        MoleculeKind.AminoAcid => 75.0,
        MoleculeKind.Nucleotide => 120.0,
        MoleculeKind.OrganicPolymer => 480.0,
        _ => 1.0
    };

    public string Formula => Kind switch
    {
        MoleculeKind.Hydrogen => "H2",
        MoleculeKind.Water => "H2O",
        MoleculeKind.CarbonDioxide => "CO2",
        MoleculeKind.Methane => "CH4",
        MoleculeKind.Ammonia => "NH3",
        MoleculeKind.AminoAcid => "AminoAsit",
        MoleculeKind.Nucleotide => "Nukleotit",
        MoleculeKind.OrganicPolymer => "OrganikPolimer",
        _ => "?"
    };

    public override string ToString()
        => $"{Formula}#{Id}";
}
