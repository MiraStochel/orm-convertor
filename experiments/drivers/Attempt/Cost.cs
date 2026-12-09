using Experiments.Drivers.Attempts.Channels;

namespace Experiments.Drivers.Attempts;

/// <summary>The cost of an attempt, by the two bases a driver can compute.</summary>
internal static class Cost
{
    public const string ListPrice = "list price";
    public const string MachineBasis = "machine";

    /// <summary>
    /// Tokens times the price list, without cache discounts: <paramref name="tokensIn"/> is every input
    /// token of the request, the ones read from a cache and written to it included, at the plain input
    /// price. Reasoning tokens are added at the output price only where the channel does not count them
    /// inside its output tokens.
    /// </summary>
    public static decimal? FromPrices(Prices? prices, long? tokensIn, long? tokensOut, long? tokensReasoning, bool reasoningInsideOutput)
    {
        if (prices is null || tokensIn is null || tokensOut is null)
        {
            return null;
        }

        var output = tokensOut.Value + (reasoningInsideOutput ? 0 : tokensReasoning ?? 0);
        return (tokensIn.Value * prices.UsdPerMillionIn + output * prices.UsdPerMillionOut) / 1_000_000m;
    }

    /// <summary>Machine time times the machine rate: seconds × watts / 3.6e6 × USD per kWh.</summary>
    public static decimal? FromMachine(Machine? machine, double? seconds)
        => machine is null || seconds is null ? null : (decimal)seconds.Value * machine.Watts / 3_600_000m * machine.UsdPerKwh;

    /// <summary>
    /// The cost of a request to a model over an API: machine time for a local server whose producer
    /// file has a machine block, the price list otherwise, nothing where neither can be computed.
    /// </summary>
    public static void Apply(Producer producer, AttemptOutcome outcome, bool reasoningInsideOutput)
    {
        if (producer.Channel == "local" && producer.Machine is not null)
        {
            if (FromMachine(producer.Machine, outcome.Seconds) is { } machine)
            {
                outcome.CostUsd = machine;
                outcome.CostBasis = MachineBasis;
            }

            return;
        }

        if (FromPrices(producer.Prices, outcome.TokensIn, outcome.TokensOut, outcome.TokensReasoning, reasoningInsideOutput) is { } price)
        {
            outcome.CostUsd = price;
            outcome.CostBasis = ListPrice;
        }
    }
}
