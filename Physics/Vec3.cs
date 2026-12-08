namespace BlackHoleUniverse.Physics;

/// <summary>Basit, JSON ile uyumlu cift hassasiyetli 3B vektor.</summary>
public struct Vec3
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Z { get; set; }

    public Vec3(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public static Vec3 Zero => new(0, 0, 0);

    public double LengthSquared => X * X + Y * Y + Z * Z;

    public double Length => Math.Sqrt(LengthSquared);

    public Vec3 Normalized()
    {
        double length = Length;
        return length < 1.0e-12
            ? Zero
            : new Vec3(X / length, Y / length, Z / length);
    }

    public static double Distance(Vec3 a, Vec3 b)
        => (a - b).Length;

    public static Vec3 operator +(Vec3 a, Vec3 b)
        => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

    public static Vec3 operator -(Vec3 a, Vec3 b)
        => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

    public static Vec3 operator -(Vec3 a)
        => new(-a.X, -a.Y, -a.Z);

    public static Vec3 operator *(Vec3 a, double scalar)
        => new(a.X * scalar, a.Y * scalar, a.Z * scalar);

    public static Vec3 operator *(double scalar, Vec3 a)
        => a * scalar;

    public static Vec3 operator /(Vec3 a, double scalar)
        => new(a.X / scalar, a.Y / scalar, a.Z / scalar);

    public static double Dot(Vec3 a, Vec3 b)
        => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

    public override string ToString()
        => $"({X:F2}, {Y:F2}, {Z:F2})";
}
