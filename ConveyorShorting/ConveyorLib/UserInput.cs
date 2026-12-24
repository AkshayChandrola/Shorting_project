namespace LoadShorting;

public enum DestinationSelectionStrategy
{
    RoundRobin = 1,
    UniformRandom = 2
}

/// <summary>
/// Holds simulation settings and the supported input and load-generation limits.
/// </summary>
public class UserInput
{
    public const int FirstDestination = 1;
    public const int FailedDestination = 0;
    public const int MinimumDestinationCount = 1;
    public const int MaximumDestinationCount = 6;
    public const int MinimumConsecutiveLoads = 1;
    public const int MaximumConsecutiveLoads = 100000;
    public const int MinimumLoadCount = 1;
    public const int MaximumLoadCount = 10000000;
    public const int MinimumPercentage = 0;
    public const int MaximumPercentage = 100;
    public const int MinimumRandomRoll = 1;
    public const int MaximumRandomRoll = 100;
    public const int MinimumToteSkuCount = 1;
    public const int MaximumToteSkuCount = 10;
    public const int MaximumToteItemCount = 20;
    public const int MinimumCartonItemCount = 1;
    public const int MaximumCartonItemCount = 40;

    public int DestinationCount { get; set; }

    public DestinationSelectionStrategy Strategy { get; set; }

    public int ConsecutiveLoads { get; set; }

    public int FailurePercent { get; set; }

    public int LoadCount { get; set; }

    public int TotePercent { get; set; }

    public void AskUser()
    {
        Console.WriteLine("=== Conveyor destination simulation ===");

        DestinationCount = AskNumber(
            "Number of destinations (destination 0 = failed divert)",
            MinimumDestinationCount,
            MaximumDestinationCount);

        Console.WriteLine("Strategy: 1 = Round robin, 2 = Uniform random");
        Strategy = (DestinationSelectionStrategy)AskNumber(
            "Strategy",
            (int)DestinationSelectionStrategy.RoundRobin,
            (int)DestinationSelectionStrategy.UniformRandom);

        ConsecutiveLoads = AskNumber(
            "Consecutive loads with the same destination",
            MinimumConsecutiveLoads,
            MaximumConsecutiveLoads);
        FailurePercent = AskNumber("Failure percentage", MinimumPercentage, MaximumPercentage);
        LoadCount = AskNumber("Number of total loads", MinimumLoadCount, MaximumLoadCount);
        TotePercent = AskNumber("Percentage of totes (the rest are cartons)", MinimumPercentage, MaximumPercentage);
    }

    private int AskNumber(string question, int min, int max)
    {
        while (true)
        {
            Console.Write(question + " [" + min + "-" + max + "]: ");
            string? text = Console.ReadLine();

            if (text == null)
            {
                Console.WriteLine("No input available. Program stops.");
                Environment.Exit(1);
            }

            if (int.TryParse(text, out int number) && number >= min && number <= max)
            {
                return number;
            }

            Console.WriteLine("Invalid input, please try again.");
        }
    }
}

