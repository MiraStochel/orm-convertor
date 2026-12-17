using System.Globalization;
using Experiments.Drivers.Attempts.Channels;

namespace Experiments.Drivers.Attempts;

internal static class Program
{
    private static async Task<int> Main(string[] arguments)
    {
        Console.OutputEncoding = Text.Utf8;
        using var cancellation = new CancellationTokenSource();
        Console.CancelKeyPress += (_, pressed) =>
        {
            pressed.Cancel = true;
            cancellation.Cancel();
        };

        return await Cli.RunAsync(arguments, Console.Out, Console.Error, cancellation.Token);
    }
}

internal static class Cli
{
    public const int UsageError = 2;

    public const string Usage = """
        attempt make <run folder> --producer <key> [options]

          --site <name>                   where the attempts are made (ledger column "site")
          --limit <n>                     at most n attempts in this call
          --order random|ledger           order of the attempts (default: random)
          --seed <n>                      seed of the random order (default: "seed" of run.json, else the clock)
          --dry-run                       list the attempts that would be made, send nothing
          --retry-failed                  make the attempts with the status "failed" again
          --retry-refused                 make the attempts with the status "refused" again
          --measure-context               protocol "client": one attempt, print the context blocks and their hashes
          --cold                          protocol "orm-convertor-http": restart the instance before every cell
          --producers <folder>            folder of the producer files (default: ../../producers of the run)
          --inputs <folder>               folder of the inputs (default: ../../inputs of the run)
          --max-consecutive-failures <n>  stop after n failed requests in a row (default: 3)

        Exit code: 0 every attempt was made and counts, 3 attempts failed, were refused or still wait, 2 the call or a file of the run is wrong.
        """;

    public static async Task<int> RunAsync(string[] arguments, TextWriter output, TextWriter error, CancellationToken cancellation = default, Func<Shared.JudgeProcess, CancellationToken, Task<int>>? startJudge = null)
    {
        // Numbers are read and written the same way on every machine.
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        if (arguments.Length == 0 || arguments[0] is "-h" or "--help" or "help")
        {
            output.WriteLine(Usage);
            return arguments.Length == 0 ? UsageError : 0;
        }

        try
        {
            if (arguments[0] != "make")
            {
                throw new DriverException($"Unknown command \"{arguments[0]}\".");
            }

            return await new MakeCommand(Parse(arguments[1..], startJudge), output, error).RunAsync(cancellation);
        }
        catch (DriverException e)
        {
            error.WriteLine($"error: {e.Message}");
            return UsageError;
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            error.WriteLine("stopped. The attempt that was under way has a start and no status in the ledger: the next call makes it again and notes it.");
            return MakeCommand.Incomplete;
        }
    }

    private static MakeOptions Parse(string[] arguments, Func<Shared.JudgeProcess, CancellationToken, Task<int>>? startJudge)
    {
        string? run = null, producer = null, site = null, producers = null, inputs = null;
        int? limit = null;
        ulong? seed = null;
        var random = true;
        var failures = 3;
        bool dry = false, retryFailed = false, retryRefused = false, measure = false, cold = false;

        for (var i = 0; i < arguments.Length; i++)
        {
            string Value() => i + 1 < arguments.Length ? arguments[++i] : throw new DriverException($"{arguments[i]} needs a value.");

            int Whole(string name)
                => int.TryParse(Value(), NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number > 0
                    ? number
                    : throw new DriverException($"{name} needs a positive whole number.");

            switch (arguments[i])
            {
                case "--producer": producer = Value(); break;
                case "--site": site = Value(); break;
                case "--limit": limit = Whole("--limit"); break;
                case "--order":
                    random = Value() switch
                    {
                        "random" => true,
                        "ledger" => false,
                        var other => throw new DriverException($"--order is random or ledger, not {other}."),
                    };
                    break;
                case "--seed":
                    seed = ulong.TryParse(Value(), NumberStyles.None, CultureInfo.InvariantCulture, out var given)
                        ? given
                        : throw new DriverException("--seed needs a whole number that is not negative.");
                    break;
                case "--dry-run": dry = true; break;
                case "--retry-failed": retryFailed = true; break;
                case "--retry-refused": retryRefused = true; break;
                case "--measure-context": measure = true; break;
                case "--cold": cold = true; break;
                case "--producers": producers = Value(); break;
                case "--inputs": inputs = Value(); break;
                case "--max-consecutive-failures": failures = Whole("--max-consecutive-failures"); break;
                case var option when option.StartsWith("--", StringComparison.Ordinal):
                    throw new DriverException($"Unknown option {option}.");
                default:
                    run = run is null ? arguments[i] : throw new DriverException($"Unexpected argument {arguments[i]}.");
                    break;
            }
        }

        return new MakeOptions
        {
            RunFolder = run ?? throw new DriverException("The run folder is missing."),
            Producer = producer ?? throw new DriverException("--producer is missing."),
            Site = site,
            Limit = limit,
            RandomOrder = random,
            Seed = seed,
            DryRun = dry,
            RetryFailed = retryFailed,
            RetryRefused = retryRefused,
            MeasureContext = measure,
            Cold = cold,
            ProducersDirectory = producers,
            InputsDirectory = inputs,
            MaxConsecutiveFailures = failures,
            StartJudge = startJudge,
        };
    }
}
