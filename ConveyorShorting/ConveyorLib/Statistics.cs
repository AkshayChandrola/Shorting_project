namespace LoadShorting;

/// <summary>
/// Counts what happened to the loads and calculates the results.
/// </summary>
public class Statistics
{
    private readonly int[] _totesPerDestination;
    private readonly int[] _cartonsPerDestination;

    private int _totalLoads;
    private int _totalTotes;
    private int _totalCartons;
    private int _skusOfAllTotes;
    private int _itemsOfAllCartons;

    public int DestinationCount { get; }

    public Statistics(int destinationCount)
    {
        if (destinationCount < UserInput.MinimumDestinationCount ||
            destinationCount > UserInput.MaximumDestinationCount)
        {
            throw new ArgumentOutOfRangeException(nameof(destinationCount));
        }

        DestinationCount = destinationCount;
        _totesPerDestination = new int[destinationCount + UserInput.FirstDestination];
        _cartonsPerDestination = new int[destinationCount + UserInput.FirstDestination];
    }

    /// <summary>
    /// Adds a processed load to the statistics for its actual destination.
    /// </summary>
    /// <param name="load">The load to be added, which contains information about its type and contents.</param>
    /// <param name="reachedDestination">The identifier of the destination where the load was delivered.</param>
    public void AddLoad(Load load, int reachedDestination)
    {
        ArgumentNullException.ThrowIfNull(load);
        ValidateDestination(reachedDestination);

        switch (load)
        {
            case Tote tote:
                _totesPerDestination[reachedDestination]++;
                _totalTotes++;
                _skusOfAllTotes += tote.SkuCount;
                break;
            case Carton carton:
                _cartonsPerDestination[reachedDestination]++;
                _totalCartons++;
                _itemsOfAllCartons += carton.ItemCount;
                break;
            default:
                throw new ArgumentException("Unsupported load type.", nameof(load));
        }

        _totalLoads++;
    }

    public int GetToteCount(int destination)
    {
        ValidateDestination(destination);
        return _totesPerDestination[destination];
    }

    public int GetCartonCount(int destination)
    {
        ValidateDestination(destination);
        return _cartonsPerDestination[destination];
    }

    public int GetLoadCount(int destination)
    {
        ValidateDestination(destination);
        return _totesPerDestination[destination] + _cartonsPerDestination[destination];
    }

    /// <summary>
    /// Gets the percentage of all processed loads that reached a destination.
    /// </summary>
    /// <param name="destination">The destination to report, including the failed-divert destination.</param>
    /// <returns>The percentage of processed loads at the destination, or zero when no loads were processed.</returns>
    public double GetPercentage(int destination)
    {
        ValidateDestination(destination);

        if (_totalLoads == 0)
        {
            return 0;
        }

        return GetLoadCount(destination) * UserInput.PercentageScale / _totalLoads;
    }

    public double GetAverageSkusPerTote()
    {
        if (_totalTotes == 0)
        {
            return 0;
        }

        return (double)_skusOfAllTotes / _totalTotes;
    }

    public double GetAverageItemsPerCarton()
    {
        if (_totalCartons == 0)
        {
            return 0;
        }

        return (double)_itemsOfAllCartons / _totalCartons;
    }

    private void ValidateDestination(int destination)
    {
        if (destination < UserInput.FailedDestination || destination > DestinationCount)
        {
            throw new ArgumentOutOfRangeException(nameof(destination));
        }
    }
}
