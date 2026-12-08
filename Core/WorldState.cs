using System.Text.Json.Serialization;
using BlackHoleUniverse.Biology;
using BlackHoleUniverse.Chemistry;
using BlackHoleUniverse.Evolution;
using BlackHoleUniverse.Physics;
using BlackHoleUniverse.Universe;

namespace BlackHoleUniverse.Core;

/// <summary>
/// Tum evrenin tek, seri hale getirilebilir durumu.
/// Clock ve Random checkpoint tablosunda ayri tutulur.
/// </summary>
public sealed class WorldState
{
    [JsonIgnore]
    public SimulationClock Clock { get; set; } = new();

    [JsonIgnore]
    public RandomManager Random { get; set; } = new(2026);

    public long Tick { get; set; }

    public double ScaleFactor { get; set; } = 1.0;

    public double Temperature { get; set; } = 1.0e10;

    public string Epoch { get; set; } = "Inflation";

    public Ecology.Environment Environment { get; set; } = new();

    public List<Matter> Matter { get; set; } = new();

    public List<Atom> Atoms { get; set; } = new();

    public List<Molecule> Molecules { get; set; } = new();

    public List<Cell> Cells { get; set; } = new();

    public List<Star> Stars { get; set; } = new();

    public List<Planet> Planets { get; set; } = new();

    public List<BlackHole> BlackHoles { get; set; } = new();

    public List<Population> Populations { get; set; } = new();

    public bool LifeStarted { get; set; }

    public bool FirstAtomsLogged { get; set; }

    public bool FirstMoleculeLogged { get; set; }

    public bool FirstOrganicLogged { get; set; }

    public bool FirstStarLogged { get; set; }

    public bool FirstPlanetLogged { get; set; }

    public bool FirstNeutronStarLogged { get; set; }

    public bool FirstBlackHoleLogged { get; set; }

    public int NextId { get; set; } = 1;

    public int NewId() => NextId++;

    [JsonIgnore]
    public double Age => Clock.UniverseAge;

    [JsonIgnore]
    public double Redshift =>
        1.0 / Math.Max(ScaleFactor, 1.0e-9) - 1.0;

    [JsonIgnore]
    public int LivingMatterCount =>
        Matter.Count(m => m.Alive);

    [JsonIgnore]
    public int LivingAtomCount =>
        Atoms.Count(a => a.Alive);

    [JsonIgnore]
    public int LivingMoleculeCount =>
        Molecules.Count(m => m.Alive);

    [JsonIgnore]
    public int OrganicMoleculeCount =>
        Molecules.Count(m => m.Alive && m.IsOrganic);

    [JsonIgnore]
    public int LivingCellCount =>
        Cells.Count(c => c.Alive);

    [JsonIgnore]
    public int SpeciesCount =>
        Populations.Count(p => p.Count > 0);

    [JsonIgnore]
    public int StarCount => Stars.Count(s => s.Alive);

    [JsonIgnore]
    public int PlanetCount => Planets.Count;

    [JsonIgnore]
    public int HabitablePlanetCount => Planets.Count(p => p.IsHabitable);

    [JsonIgnore]
    public int NeutronStarCount =>
        Stars.Count(s => s.Alive && s.Kind == StarKind.NeutronStar);

    [JsonIgnore]
    public double TotalMass
    {
        get
        {
            double mass = Matter.Where(m => m.Alive).Sum(m => m.Mass);
            mass += Atoms.Where(a => a.Alive).Sum(a => a.Mass);
            mass += Molecules.Where(m => m.Alive).Sum(m => m.Mass);
            mass += Stars.Where(s => s.Alive).Sum(s => s.Mass);
            mass += Planets.Sum(p => p.Mass * 0.001); // küçük katkı
            mass += BlackHoles.Sum(b => b.Mass);
            return mass;
        }
    }
}
