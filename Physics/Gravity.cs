using BlackHoleUniverse.Chemistry;
using BlackHoleUniverse.Core;
using BlackHoleUniverse.Universe;

namespace BlackHoleUniverse.Physics;

/// <summary>
/// Basitlestirilmis N-cisim kuvveti + carpisma/birlesme.
/// Birlesen kutle esigi asilirsa kara delik olusur.
/// </summary>
public static class Gravity
{
    public const double G = 1.0;

    public const double Softening = 0.5;

    public const double MergeDistance = 1.2;

    public const double BlackHoleFormationMass = 15.0;

    private const double MaxSpeed = 50.0;

    public static void Step(WorldState world, double dt)
    {
        var bodies = world.Matter
            .Where(m => m.Alive)
            .ToList();

        var blackHoles = world.BlackHoles;

        int n = bodies.Count;

        if (n == 0 && blackHoles.Count == 0)
            return;

        // AccretionRate bir adimlik hizdir; her adimda sifirlanir.
        foreach (var blackHole in blackHoles)
            blackHole.AccretionRate = 0.0;

        var acceleration = new Vec3[n];
        var blackHoleAcceleration = new Vec3[blackHoles.Count];
        var atomAcceleration = new Vec3[world.Atoms.Count];
        var moleculeAcceleration = new Vec3[world.Molecules.Count];

        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                Vec3 delta =
                    bodies[j].Position - bodies[i].Position;

                double distanceSquared =
                    delta.LengthSquared +
                    Softening * Softening;

                double inverseDistance =
                    1.0 / Math.Sqrt(distanceSquared);

                double inverseCube =
                    inverseDistance * inverseDistance *
                    inverseDistance;

                var direction = delta * inverseCube;

                acceleration[i] +=
                    direction * (G * bodies[j].Mass);

                acceleration[j] -=
                    direction * (G * bodies[i].Mass);
            }
        }

        // Madde ile kara delikler birbirini karsilikli olarak ceker.
        for (int b = 0; b < blackHoles.Count; b++)
        {
            var blackHole = blackHoles[b];

            double soft = Math.Max(
                blackHole.Radius, Softening);

            for (int i = 0; i < n; i++)
            {
                Vec3 delta =
                    blackHole.Position - bodies[i].Position;

                double distanceSquared =
                    delta.LengthSquared + soft * soft;

                double inverseDistance =
                    1.0 / Math.Sqrt(distanceSquared);

                double inverseCube =
                    inverseDistance * inverseDistance *
                    inverseDistance;

                Vec3 pull =
                    delta * (G * blackHole.Mass * inverseCube);

                acceleration[i] += pull;

                if (blackHole.Mass > 0.0)
                {
                    blackHoleAcceleration[b] -=
                        pull * (bodies[i].Mass / blackHole.Mass);
                }
            }

            for (int i = 0; i < world.Atoms.Count; i++)
            {
                var atom = world.Atoms[i];

                if (!atom.Alive)
                    continue;

                Vec3 delta =
                    blackHole.Position - atom.Position;

                double distanceSquared =
                    delta.LengthSquared + soft * soft;

                double inverseDistance =
                    1.0 / Math.Sqrt(distanceSquared);

                double inverseCube =
                    inverseDistance * inverseDistance *
                    inverseDistance;

                Vec3 pull =
                    delta * (G * blackHole.Mass * inverseCube);

                atomAcceleration[i] += pull;
            }

            for (int i = 0; i < world.Molecules.Count; i++)
            {
                var molecule = world.Molecules[i];

                if (!molecule.Alive)
                    continue;

                Vec3 delta =
                    blackHole.Position - molecule.Position;

                double distanceSquared =
                    delta.LengthSquared + soft * soft;

                double inverseDistance =
                    1.0 / Math.Sqrt(distanceSquared);

                double inverseCube =
                    inverseDistance * inverseDistance *
                    inverseDistance;

                Vec3 pull =
                    delta * (G * blackHole.Mass * inverseCube);

                moleculeAcceleration[i] += pull;
            }
        }

        // Kara delikler de birbirini ceker.
        for (int i = 0; i < blackHoles.Count; i++)
        {
            for (int j = i + 1; j < blackHoles.Count; j++)
            {
                var a = blackHoles[i];
                var b = blackHoles[j];

                Vec3 delta =
                    b.Position - a.Position;

                double soft = Math.Max(
                    a.Radius + b.Radius, Softening);

                double distanceSquared =
                    delta.LengthSquared + soft * soft;

                double inverseDistance =
                    1.0 / Math.Sqrt(distanceSquared);

                double inverseCube =
                    inverseDistance * inverseDistance *
                    inverseDistance;

                Vec3 pull =
                    delta * (G * b.Mass * inverseCube);

                blackHoleAcceleration[i] += pull;

                if (b.Mass > 0.0)
                {
                    blackHoleAcceleration[j] -=
                        pull * (a.Mass / b.Mass);
                }
            }
        }

        for (int i = 0; i < n; i++)
        {
            var body = bodies[i];

            if (!body.Alive)
                continue;

            body.Velocity += acceleration[i] * dt;
            body.Velocity = ClampSpeed(body.Velocity);
            body.Position += body.Velocity * dt;
        }

        for (int i = 0; i < world.Atoms.Count; i++)
        {
            var atom = world.Atoms[i];

            if (!atom.Alive)
                continue;

            atom.Velocity += atomAcceleration[i] * dt;
            atom.Velocity = ClampSpeed(atom.Velocity);
            atom.Position += atom.Velocity * dt;
        }

        for (int i = 0; i < world.Molecules.Count; i++)
        {
            var molecule = world.Molecules[i];

            if (!molecule.Alive)
                continue;

            molecule.Velocity += moleculeAcceleration[i] * dt;
            molecule.Velocity = ClampSpeed(molecule.Velocity);
            molecule.Position += molecule.Velocity * dt;
        }

        for (int i = 0; i < blackHoles.Count; i++)
        {
            var blackHole = blackHoles[i];

            blackHole.Velocity +=
                blackHoleAcceleration[i] * dt;

            blackHole.Velocity =
                ClampSpeed(blackHole.Velocity);

            blackHole.Position +=
                blackHole.Velocity * dt;
        }

        CaptureIntoBlackHoles(world, dt);
        MergeCollisions(world);
        MergeBlackHoles(world, dt);
    }

    private static Vec3 ClampSpeed(Vec3 velocity)
    {
        double speed = velocity.Length;

        return speed > MaxSpeed
            ? velocity * (MaxSpeed / speed)
            : velocity;
    }

    private static void CaptureIntoBlackHoles(
        WorldState world,
        double dt)
    {
        if (world.BlackHoles.Count == 0)
            return;

        foreach (var blackHole in world.BlackHoles)
        {
            foreach (var body in world.Matter)
            {
                if (!body.Alive)
                    continue;

                if (!IsCaptured(
                        blackHole,
                        body.Position,
                        body.Radius))
                {
                    continue;
                }

                body.Alive = false;

                blackHole.Absorb(
                    body.Mass, body.Velocity, dt);
            }

            // Kimya adimi maddeyi atom ve molekullere donusturdugu
            // icin kara deliklerin bu havuzlari da yutabilmesi gerekir.
            foreach (var atom in world.Atoms)
            {
                if (!atom.Alive)
                    continue;

                if (!IsCaptured(
                        blackHole,
                        atom.Position,
                        atom.Radius))
                {
                    continue;
                }

                atom.Alive = false;

                blackHole.Absorb(
                    atom.Mass, atom.Velocity, dt);
            }

            foreach (var molecule in world.Molecules)
            {
                if (!molecule.Alive)
                    continue;

                if (!IsCaptured(
                        blackHole,
                        molecule.Position,
                        molecule.Radius))
                {
                    continue;
                }

                molecule.Alive = false;

                blackHole.Absorb(
                    molecule.Mass, molecule.Velocity, dt);
            }
        }

        world.Matter.RemoveAll(m => !m.Alive);
        world.Atoms.RemoveAll(a => !a.Alive);
        world.Molecules.RemoveAll(m => !m.Alive);
    }

    private static bool IsCaptured(
        BlackHole blackHole,
        Vec3 position,
        double radius)
    {
        return Vec3.Distance(
                   blackHole.Position, position) <=
               blackHole.Radius + radius;
    }

    private static void MergeCollisions(WorldState world)
    {
        bool mergedAny;

        do
        {
            mergedAny = false;

            var bodies = world.Matter
                .Where(m => m.Alive)
                .ToList();

            for (int i = 0; i < bodies.Count && !mergedAny; i++)
            {
                for (int j = i + 1; j < bodies.Count; j++)
                {
                    var a = bodies[i];
                    var b = bodies[j];

                    if (!a.Alive || !b.Alive)
                        continue;

                    double distance =
                        Vec3.Distance(
                            a.Position, b.Position);

                    if (distance >
                        MergeDistance + a.Radius + b.Radius)
                    {
                        continue;
                    }

                    Merge(a, b);
                    mergedAny = true;
                    break;
                }
            }
        }
        while (mergedAny);

        ResolveBlackHoles(world);

        world.Matter.RemoveAll(m => !m.Alive);
    }

    private static void Merge(Matter a, Matter b)
    {
        double totalMass = a.Mass + b.Mass;

        Vec3 momentum =
            a.Velocity * a.Mass +
            b.Velocity * b.Mass;

        Vec3 position =
            (a.Position * a.Mass +
             b.Position * b.Mass) / totalMass;

        a.Position = position;
        a.Velocity = momentum / totalMass;
        a.Mass = totalMass;
        a.Kind = a.Kind == MatterKind.Star ||
                 b.Kind == MatterKind.Star
            ? MatterKind.Star
            : MatterKind.Dust;
        b.Alive = false;
    }

    private static void ResolveBlackHoles(WorldState world)
    {
        foreach (var body in world.Matter)
        {
            if (!body.Alive)
                continue;

            if (body.Mass < BlackHoleFormationMass)
                continue;

            world.BlackHoles.Add(new BlackHole
            {
                Id = world.NewId(),
                Mass = body.Mass,
                Position = body.Position,
                Velocity = body.Velocity,
                FormedAtAge = world.Age
            });

            body.Alive = false;
        }
    }

    private static void MergeBlackHoles(
        WorldState world,
        double dt)
    {
        bool mergedAny;

        do
        {
            mergedAny = false;

            var blackHoles = world.BlackHoles;

            for (int i = 0;
                 i < blackHoles.Count && !mergedAny;
                 i++)
            {
                for (int j = i + 1;
                     j < blackHoles.Count;
                     j++)
                {
                    var a = blackHoles[i];
                    var b = blackHoles[j];

                    double distance =
                        Vec3.Distance(
                            a.Position, b.Position);

                    if (distance > a.Radius + b.Radius)
                        continue;

                    MergeBlackHoles(a, b, dt);
                    blackHoles.RemoveAt(j);

                    mergedAny = true;
                    break;
                }
            }
        }
        while (mergedAny);
    }

    private static void MergeBlackHoles(
        BlackHole a,
        BlackHole b,
        double dt)
    {
        double totalMass = a.Mass + b.Mass;

        Vec3 position =
            (a.Position * a.Mass +
             b.Position * b.Mass) / totalMass;

        a.Position = position;
        a.Absorb(b.Mass, b.Velocity, dt);

        if (b.FormedAtAge < a.FormedAtAge)
            a.FormedAtAge = b.FormedAtAge;
    }
}
