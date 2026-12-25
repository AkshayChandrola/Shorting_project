namespace LoadShorting;

/// <summary>
/// Generates random outcomes and loads using the simulation settings.
/// </summary>
public class RandomHelper : IRandomHelper
{
    private const long InclusiveUpperBoundAdjustment = 1;

    private readonly Random _random;
    private readonly UserInput _input;

    public RandomHelper(UserInput input)
    {
        _input = input ?? throw new ArgumentNullException(nameof(input));
        _random = new Random(_input.RandomSeed);
    }

    /// <summary>
    /// Random number from min to max (both included).
    /// </summary>
    public int GetNumber(int min, int max)
    {
        if (min > max)
        {
            throw new ArgumentOutOfRangeException(nameof(min), "The minimum must not exceed the maximum.");
        }

        return (int)_random.NextInt64(min, (long)max + InclusiveUpperBoundAdjustment);
    }

    /// <summary>
    /// Decides randomly whether something happens, with a chance given in percent.
    /// </summary>
    /// <param name="percent">
    /// The chance that it happens, as a whole number from 0 to 100.
    /// 0 = never happens, 50 = about every second time, 100 = always happens.
    /// </param>
    /// <returns>
    /// true if it happens this time, false if it does not.
    /// </returns>
    /// <remarks>
    /// How it works: a random number from 1 to 100 is drawn. If the number is
    /// less than or equal to the percent value, it counts as a "hit".
    /// Example with percent = 30: the numbers 1 to 30 are a hit and 31 to 100
    /// are a miss, so it returns true about 30 times out of 100.
    /// It is used to decide whether a load is a tote and whether a divert fails.
    /// </remarks>
    public bool IsHit(int percent)
    {
        if (percent < UserInput.MinimumPercentage || percent > UserInput.MaximumPercentage)
        {
            throw new ArgumentOutOfRangeException(nameof(percent));
        }

        int number = GetNumber(UserInput.MinimumRandomRoll, UserInput.MaximumRandomRoll);
        return number <= percent;
    }

    /// <summary>
    /// Creates a random tote or carton using the configured load limits.
    /// </summary>
    public Load CreateLoad(int id)
    {
        if (IsHit(_input.TotePercent))
        {
            int skuCount = GetNumber(UserInput.MinimumToteSkuCount, UserInput.MaximumToteSkuCount);
            return new Tote
            {
                Id = id,
                SkuCount = skuCount,
                ItemCount = GetNumber(skuCount, UserInput.MaximumToteItemCount)
            };
        }

        return new Carton
        {
            Id = id,
            ItemCount = GetNumber(UserInput.MinimumCartonItemCount, UserInput.MaximumCartonItemCount)
        };
    }
}
