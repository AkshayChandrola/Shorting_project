namespace LoadShorting;

/// <summary>
/// Handles all loads one after another.
/// </summary>
public class Simulator
{
    private readonly UserInput _input;
    private readonly Statistics _statistics;
    private readonly OutputPrinter _printer;
    private readonly IRandomHelper _random;
    private readonly DestinationSelector _selector;

    /// <summary>
    /// Initializes the simulator and its random-load and destination-selection helpers.
    /// </summary>
    /// <param name="input">The simulation settings entered by the user.</param>
    /// <param name="statistics">The statistics collector for processed loads.</param>
    /// <param name="printer">The printer used to display load and summary results.</param>
    public Simulator(UserInput input, Statistics statistics, OutputPrinter printer)
        : this(input, statistics, printer, null)
    {
    }

    /// <summary>
    /// Initializes the simulator with an optional random/load generator.
    /// </summary>
    /// <param name="input">The simulation settings entered by the user.</param>
    /// <param name="statistics">The statistics collector for processed loads.</param>
    /// <param name="printer">The printer used to display load and summary results.</param>
    /// <param name="random">The random/load generator, or null to use the configured seeded generator.</param>
    public Simulator(UserInput input, Statistics statistics, OutputPrinter printer, IRandomHelper random)
    {
        _input = input ?? throw new ArgumentNullException(nameof(input));
        _statistics = statistics ?? throw new ArgumentNullException(nameof(statistics));
        _printer = printer ?? throw new ArgumentNullException(nameof(printer));

        if (statistics.DestinationCount != input.DestinationCount)
        {
            throw new ArgumentException("Statistics must be configured for the same destination count as the simulation.", nameof(statistics));
        }

        _random = random ?? new RandomHelper(_input);
        _selector = new DestinationSelector(_input, _random);
    }

    /// <summary>
    /// Processes every load, applies a possible divert failure, and records the result.
    /// </summary>
    public void RunAllLoads()
    {
        Console.WriteLine();

        for (int id = UserInput.FirstDestination; id <= _input.LoadCount; id++)
        {
            // 1. Create the arriving load from the configured tote percentage.
            Load load = _random.CreateLoad(id);

            // 2. Choose the intended destination using the configured strategy.
            int selectedDestination = _selector.GetNextDestination();

            // 3. A divert failure sends the load to the failure destination.
            int reachedDestination = selectedDestination;
            if (_random.IsHit(_input.FailurePercent))
            {
                reachedDestination = UserInput.FailedDestination;
            }

            // 4. Store and display both the intended and actual destinations.
            _statistics.AddLoad(load, reachedDestination);
            _printer.PrintReachedDestination(load, selectedDestination, reachedDestination);
        }
    }
}
