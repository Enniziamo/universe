using BlackHoleUniverse.Core;
using BlackHoleUniverse.Physics;

namespace BlackHoleUniverse.Chemistry;

/// <summary>
/// Sicaklik kosullarina bagli kimyasal tepkime tablosu.
/// Girdiler atom havuzundan secilir ve tuketilir.
/// </summary>
public static class ChemicalReactions
{
    public sealed record Reaction(
        MoleculeKind Product,
        Element[] Inputs,
        double MaxTemperature,
        int Weight);

    private static readonly Reaction[] Reactions =
    {
        new(MoleculeKind.Hydrogen,
            new[] { Element.Hydrogen, Element.Hydrogen },
            5000.0, 1),

        new(MoleculeKind.Water,
            new[]
            {
                Element.Hydrogen,
                Element.Hydrogen,
                Element.Oxygen
            },
            500.0, 2),

        new(MoleculeKind.CarbonDioxide,
            new[]
            {
                Element.Carbon,
                Element.Oxygen,
                Element.Oxygen
            },
            500.0, 1),

        new(MoleculeKind.Methane,
            new[]
            {
                Element.Carbon,
                Element.Hydrogen,
                Element.Hydrogen,
                Element.Hydrogen,
                Element.Hydrogen
            },
            500.0, 1),

        new(MoleculeKind.Ammonia,
            new[]
            {
                Element.Nitrogen,
                Element.Hydrogen,
                Element.Hydrogen,
                Element.Hydrogen
            },
            500.0, 1),

        new(MoleculeKind.AminoAcid,
            new[]
            {
                Element.Carbon,
                Element.Hydrogen,
                Element.Hydrogen,
                Element.Oxygen,
                Element.Nitrogen
            },
            500.0, 4),

        new(MoleculeKind.Nucleotide,
            new[]
            {
                Element.Carbon,
                Element.Carbon,
                Element.Hydrogen,
                Element.Hydrogen,
                Element.Oxygen,
                Element.Oxygen,
                Element.Nitrogen,
                Element.Nitrogen
            },
            500.0, 4)
    };

    public static Molecule? TrySynthesize(
        Dictionary<Element, List<Atom>> pool,
        double temperature,
        RandomManager random)
    {
        var eligible = new List<Reaction>();

        foreach (var reaction in Reactions)
        {
            if (temperature > reaction.MaxTemperature)
                continue;

            if (!HasInputs(pool, reaction.Inputs))
                continue;

            for (int i = 0; i < reaction.Weight; i++)
                eligible.Add(reaction);
        }

        if (eligible.Count == 0)
            return null;

        var chosen = random.Pick(eligible);

        var selected = new List<Atom>(chosen.Inputs.Length);

        foreach (var element in chosen.Inputs)
        {
            var list = pool[element];

            var atom = list[^1];
            list.RemoveAt(list.Count - 1);
            selected.Add(atom);
        }

        foreach (var atom in selected)
            atom.Alive = false;

        Vec3 position = Vec3.Zero;
        Vec3 velocity = Vec3.Zero;

        foreach (var atom in selected)
        {
            position += atom.Position;
            velocity += atom.Velocity;
        }

        position /= selected.Count;
        velocity /= selected.Count;

        var molecule = new Molecule
        {
            Id = random.Next(1, int.MaxValue),
            Kind = chosen.Product,
            Position = position,
            Velocity = velocity,
            AtomCount = selected.Count
        };

        return molecule;
    }

    public static Molecule? Polymerize(
        IReadOnlyList<Molecule> candidates,
        RandomManager random,
        int required = 4)
    {
        var alive = candidates
            .Where(m => m.Alive && m.IsOrganic &&
                        m.Kind != MoleculeKind.OrganicPolymer)
            .ToList();

        if (alive.Count < required)
            return null;

        var chosen = new List<Molecule>(required);
        var used = new HashSet<int>();

        while (chosen.Count < required)
        {
            var molecule = random.Pick(alive);

            if (!used.Add(molecule.Id))
                continue;

            chosen.Add(molecule);
        }

        Vec3 position = Vec3.Zero;
        Vec3 velocity = Vec3.Zero;

        foreach (var molecule in chosen)
        {
            molecule.Alive = false;
            position += molecule.Position;
            velocity += molecule.Velocity;
        }

        position /= required;
        velocity /= required;

        return new Molecule
        {
            Id = random.Next(1, int.MaxValue),
            Kind = MoleculeKind.OrganicPolymer,
            Position = position,
            Velocity = velocity,
            AtomCount = chosen.Sum(m => m.AtomCount)
        };
    }

    private static bool HasInputs(
        Dictionary<Element, List<Atom>> pool,
        Element[] inputs)
    {
        var counts = new Dictionary<Element, int>();

        foreach (var element in inputs)
        {
            counts[element] =
                counts.GetValueOrDefault(element) + 1;
        }

        foreach (var (element, needed) in counts)
        {
            if (!pool.TryGetValue(element, out var atoms) ||
                atoms.Count < needed)
            {
                return false;
            }
        }

        return true;
    }
}
