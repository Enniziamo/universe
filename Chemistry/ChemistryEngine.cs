using BlackHoleUniverse.Core;
using BlackHoleUniverse.Physics;
using BlackHoleUniverse.Universe;

namespace BlackHoleUniverse.Chemistry;

/// <summary>
/// Madde -> atom -> molekul -> organik polimer zincirini isletir.
/// </summary>
public sealed class ChemistryEngine
{
    private readonly int maxAtoms;

    public ChemistryEngine(int maxAtoms)
    {
        this.maxAtoms = maxAtoms;
    }

    public void Step(WorldState world, double dt)
    {
        if (world.Temperature >
            UniverseRules.AtomFormationTemperature)
        {
            return;
        }

        CondenseMatter(world);

        if (world.Temperature >
            UniverseRules.MoleculeFormationTemperature)
        {
            return;
        }

        Synthesize(world, dt);
        Polymerize(world, dt);
    }

    private void CondenseMatter(WorldState world)
    {
        if (world.Atoms.Count >= maxAtoms)
            return;

        var random = world.Random;

        foreach (var matter in world.Matter)
        {
            if (!matter.Alive)
                continue;

            // Yildiz cekirdekleri yogusmaz; kara delik tohumu olarak kalir.
            if (matter.Kind == MatterKind.Star)
                continue;

            if (world.Atoms.Count >= maxAtoms)
                break;

            // Her adimda parcaciklarin onemli bir kismi yogusur;
            // kalanlar yer cekimi icin kalir.
            if (!random.Chance(0.35))
                continue;

            int atomCount = random.Next(10, 21);

            for (int i = 0; i < atomCount; i++)
            {
                if (world.Atoms.Count >= maxAtoms)
                    break;

                world.Atoms.Add(new Atom
                {
                    Id = world.NewId(),
                    Kind = PickElement(random),
                    Position = matter.Position + new Vec3(
                        random.Gaussian() * 0.3,
                        random.Gaussian() * 0.3,
                        random.Gaussian() * 0.3),
                    Velocity = matter.Velocity
                });
            }

            matter.Alive = false;
        }

        world.Matter.RemoveAll(m => !m.Alive);
    }

    private static Element PickElement(
        RandomManager random)
    {
        double roll = random.NextDouble();

        if (roll < 0.62)
            return Element.Hydrogen;

        if (roll < 0.80)
            return Element.Helium;

        if (roll < 0.88)
            return Element.Carbon;

        if (roll < 0.94)
            return Element.Nitrogen;

        if (roll < 0.99)
            return Element.Oxygen;

        return Element.Iron;
    }

    private void Synthesize(WorldState world, double dt)
    {
        var pool = world.Atoms
            .Where(a => a.Alive)
            .GroupBy(a => a.Kind)
            .ToDictionary(
                g => g.Key,
                g => g.ToList());

        int attempts = Math.Max(
            1,
            (int)((world.Temperature >
                   UniverseRules.OrganicFormationTemperature
                    ? 3.0
                    : 14.0) *
                  Math.Min(dt, 5.0)));

        for (int i = 0; i < attempts; i++)
        {
            var molecule = ChemicalReactions.TrySynthesize(
                pool,
                world.Temperature,
                world.Random);

            if (molecule == null)
                continue;

            molecule.Id = world.NewId();
            world.Molecules.Add(molecule);
        }

        world.Atoms.RemoveAll(a => !a.Alive);
    }

    private void Polymerize(WorldState world, double dt)
    {
        if (world.Temperature >
            UniverseRules.OrganicFormationTemperature)
        {
            return;
        }

        if (!world.Random.Chance(0.25 * dt))
            return;

        var polymer = ChemicalReactions.Polymerize(
            world.Molecules, world.Random);

        if (polymer == null)
            return;

        polymer.Id = world.NewId();
        world.Molecules.Add(polymer);
    }
}
