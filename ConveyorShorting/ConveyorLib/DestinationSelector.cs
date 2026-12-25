namespace LoadShorting;

/// <summary>
/// Chooses the destination for every load.
/// </summary>
public class DestinationSelector
{
    private const int NoLoadsRemaining = 0;

    private readonly UserInput _input;
    private readonly IRandomHelper _random;

    private int _lastRoundRobin = UserInput.FirstDestination - 1;
    private int _currentDestination = UserInput.FailedDestination;
    private int _loadsLeft;

    public DestinationSelector(UserInput input, IRandomHelper random)
    {
        _input = input ?? throw new ArgumentNullException(nameof(input));
        _random = random ?? throw new ArgumentNullException(nameof(random));

        if (_input.DestinationCount < UserInput.MinimumDestinationCount ||
            _input.DestinationCount > UserInput.MaximumDestinationCount)
        {
            throw new ArgumentOutOfRangeException(nameof(input), "Destination count is outside the supported range.");
        }

        if (_input.ConsecutiveLoads < UserInput.MinimumConsecutiveLoads ||
            _input.ConsecutiveLoads > UserInput.MaximumConsecutiveLoads)
        {
            throw new ArgumentOutOfRangeException(nameof(input), "Consecutive load count is outside the supported range.");
        }
    }

    /// <summary>
    /// Returns the next destination, retaining it for the configured number of consecutive loads.
    /// </summary>
    public int GetNextDestination()
    {
        if (_loadsLeft == NoLoadsRemaining)
        {
            _currentDestination = ChooseNewDestination();
            _loadsLeft = _input.ConsecutiveLoads;
        }

        _loadsLeft--;
        return _currentDestination;
    }

    private int ChooseNewDestination()
    {
        return _input.Strategy switch
        {
            DestinationSelectionStrategy.RoundRobin => ChooseRoundRobinDestination(),
            DestinationSelectionStrategy.UniformRandom =>
                _random.GetNumber(UserInput.FirstDestination, _input.DestinationCount),
            _ => throw new ArgumentOutOfRangeException(nameof(_input.Strategy), _input.Strategy, "Unsupported destination selection strategy.")
        };
    }

    private int ChooseRoundRobinDestination()
    {
        _lastRoundRobin++;
        if (_lastRoundRobin > _input.DestinationCount)
        {
            _lastRoundRobin = UserInput.FirstDestination;
        }

        return _lastRoundRobin;
    }
}
