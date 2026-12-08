namespace BlackHoleUniverse.Core;

public class SimulationClock
{
    /// <summary>Evren yasi (milyon yil).</summary>
    public double UniverseAge { get; private set; }

    public SimulationClock(double initialTime = 0)
    {
        if (initialTime < 0)
            throw new ArgumentOutOfRangeException(
                nameof(initialTime));

        UniverseAge = initialTime;
    }

    public void Advance(double deltaTime)
    {
        if (deltaTime < 0)
            throw new ArgumentOutOfRangeException(
                nameof(deltaTime));

        UniverseAge += deltaTime;
    }

    public void Restore(double savedTime)
    {
        if (savedTime < 0)
            throw new ArgumentOutOfRangeException(
                nameof(savedTime));

        UniverseAge = savedTime;
    }
}
