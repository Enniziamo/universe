namespace BlackHoleUniverse.Ecology;

/// <summary>Yasamin icinde evrimlestigi ortam.</summary>
public sealed class Environment
{
    public double Temperature { get; set; } = 1.0e10;

    public double ResourceLevel { get; set; }

    public double CarryingCapacity { get; set; } = 600;

    public double Radiation { get; set; } = 1.0;

    public double Water { get; set; } = 0.55;

    public double Oxygen { get; set; }

    public double Habitability
    {
        get
        {
            if (Temperature <= 0.0)
                return 0.0;

            double thermal = Math.Max(
                0.0,
                1.0 - Math.Abs(Temperature - 300.0) / 300.0);

            double water = Math.Clamp(Water, 0.0, 1.0);

            double radiation = Math.Clamp(
                1.0 - Radiation, 0.0, 1.0);

            return thermal * water * radiation;
        }
    }

    public override string ToString()
        => $"T={Temperature:F1}K kaynak={ResourceLevel:F0} " +
           $"O2={Oxygen:F2} yasanabilirlik={Habitability:F2}";
}
