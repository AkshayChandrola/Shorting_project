namespace LoadShorting;

/// <summary>
/// Provides random outcomes and creates loads for a simulation.
/// </summary>
public interface IRandomHelper
{
    int GetNumber(int min, int max);

    bool IsHit(int percent);

    Load CreateLoad(int id);
}
