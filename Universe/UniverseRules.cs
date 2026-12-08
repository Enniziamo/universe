using BlackHoleUniverse.Physics;

namespace BlackHoleUniverse.Universe;

/// <summary>Evrenin caglarini ve gecis esiklerini tanimlar.</summary>
public static class UniverseRules
{
    public const double AtomFormationTemperature = 1.0e6;

    public const double MoleculeFormationTemperature = 5000.0;

    public const double OrganicFormationTemperature = 500.0;

    public const double LifeTemperature = 350.0;

    public const double MinMoleculesForLife = 150;

    public const double MinOrganicForLife = 20.0;

    public static readonly string[] EpochNames =
    {
        "Inflation",
        "Nucleosynthesis",
        "Recombination",
        "First Stars",
        "Chemistry",
        "Life",
        "Evolution"
    };

    public static string EpochName(double temperature)
    {
        return temperature switch
        {
            > 1.0e9 => "Inflation",
            > 1.0e6 => "Nucleosynthesis",
            > 5000.0 => "Recombination",
            > 500.0 => "First Stars",
            > 350.0 => "Chemistry",
            > 200.0 => "Life",
            _ => "Evolution"
        };
    }

    public static string Describe(double temperature)
    {
        string epoch = EpochName(temperature);

        return epoch switch
        {
            "Inflation" =>
                "Uzay genisliyor, madde henuz olusmadi.",
            "Nucleosynthesis" =>
                "Temel parcaciklar ve hafif elementler olusuyor.",
            "Recombination" =>
                "Atomlar olusuyor, evren seffaflasiyor.",
            "First Stars" =>
                "Ilk yildizlar ve molekuller beliriyor.",
            "Chemistry" =>
                "Organik kimya hizlaniyor.",
            "Life" =>
                "Yasam icin uygun kosullar olusuyor.",
            _ =>
                "Yasam evrimlesiyor ve cesitleniyor."
        };
    }
}
