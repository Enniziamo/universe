using System.Text.Json.Serialization;

namespace BlackHoleUniverse.Core;

/// <summary>
/// xorshift64* tabanli, durumu kaydedilip geri yuklenebilen PRNG.
/// Ayni tohum her zaman ayni evreni uretir.
/// </summary>
public class RandomManager
{
    [JsonInclude]
    public ulong State { get; private set; }

    public RandomManager()
    {
        State = 2026;
    }

    public RandomManager(ulong seed)
    {
        State = seed == 0 ? 1 : seed;
    }

    public void Restore(ulong state)
    {
        State = state == 0 ? 1 : state;
    }

    public ulong NextUInt64()
    {
        ulong x = State;

        x ^= x >> 12;
        x ^= x << 25;
        x ^= x >> 27;

        State = x;

        return x * 2685821657736338717UL;
    }

    public double NextDouble()
    {
        return (NextUInt64() >> 11) *
               (1.0 / 9007199254740992.0);
    }

    public int Next(int min, int max)
    {
        if (min >= max)
            throw new ArgumentOutOfRangeException(
                nameof(max), "max, min'den buyuk olmali.");

        return min + (int)(NextUInt64() %
                           (ulong)(max - min));
    }

    public double Range(double min, double max)
        => min + NextDouble() * (max - min);

    public bool Chance(double probability)
        => NextDouble() < probability;

    /// <summary>Yaklasik standart normal dagilim (Box-Muller).</summary>
    public double Gaussian()
    {
        double u1 = Math.Max(NextDouble(), 1.0e-12);
        double u2 = NextDouble();

        return Math.Sqrt(-2.0 * Math.Log(u1)) *
               Math.Cos(2.0 * Math.PI * u2);
    }

    public T Pick<T>(IReadOnlyList<T> items)
    {
        if (items.Count == 0)
            throw new ArgumentException(
                "Bos listeden secim yapilamaz.", nameof(items));

        return items[Next(0, items.Count)];
    }
}
