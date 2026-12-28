using System.Text;

namespace Experiments.Drivers;

/// <summary>`exp &lt;command&gt; …`: the commands of the pipeline, in the order of a run.</summary>
internal static class Program
{
    internal static readonly Command[] Commands =
    [
        InputsCheck.Command,
        InputsUnits.Command,
        Sample.Command,
        RunInit.Command,
        RunAddProducer.Command,
        PromptsRender.Command,
        PackageBuild.Command,
        PackageImport.Command,
        Judge.Command,
        Repair.Command,
        AfterTool.Command,
        RateExport.Command,
        RateSheet.Command,
        RateImport.Command,
        Summary.Command,
        Check.Command,
        CorpusCommands.Fetch,
        CorpusCommands.CheckCommand,
        CorpusCommands.Search,
    ];

    /// <summary>Options every command takes: the folder of the experiments and the date written into manifests.</summary>
    private static readonly string[] Global = ["root", "date"];

    public static int Main(string[] args)
    {
        Console.OutputEncoding = new UTF8Encoding(false);
        return Run(args, new Context(Console.Out, Console.Error));
    }

    /// <summary>Exit codes: 0 done, 1 the command found problems, 2 wrong use or unusable data.</summary>
    internal static int Run(string[] args, Context context)
    {
        // The longest name wins, so that `package import` is not read as `package` with an argument.
        var command = Commands
            .OrderByDescending(candidate => candidate.Name.Length)
            .FirstOrDefault(candidate => candidate.Name.Split(' ') is var words && args.Length >= words.Length && words.SequenceEqual(args.Take(words.Length)));
        if (command is null)
        {
            context.Error.WriteLine("usage: exp <command> [arguments] [--root <folder of the experiments>]");
            foreach (var known in Commands)
            {
                context.Error.WriteLine("  exp " + known.Usage);
            }

            return 2;
        }

        try
        {
            var arguments = new Arguments(args[command.Name.Split(' ').Length..], [.. command.Options, .. Global], command.Flags);
            var scoped = new Context(context.Out, context.Error)
            {
                Root = arguments.Option("root") ?? context.Root,
                Date = arguments.Option("date") ?? context.Date,
                Start = context.Start,
                Download = context.Download,
            };
            return command.Run(arguments, scoped);
        }
        catch (ExpException exception)
        {
            context.Error.WriteLine("exp: " + exception.Message);
            context.Error.WriteLine("usage: exp " + command.Usage);
            return 2;
        }
    }
}
