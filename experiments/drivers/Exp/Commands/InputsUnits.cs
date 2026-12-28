namespace Experiments.Drivers;

/// <summary>`exp inputs units`: the classes and queries `exp summary` expects a reply to deliver, one line each, for a person to check.</summary>
internal static class InputsUnits
{
    public static readonly Command Command = new(
        "inputs units",
        "inputs units [<set>/<input> …]",
        [],
        [],
        Run);

    private static int Run(Arguments arguments, Context context)
    {
        var layout = Layout.Find(context);
        context.Out.Write("input\tkind\tname\n");
        foreach (var key in arguments.Positional.Count > 0 ? arguments.Positional : [.. Inputs.Keys(layout.Inputs)])
        {
            var units = SourceUnits.Of(Path.Combine(layout.Inputs, key)) ?? throw new ExpException($"{key}: no input with source files in {layout.Inputs}.");
            foreach (var name in units.Classes)
            {
                context.Out.Write($"{key}\tclass\t{name}\n");
            }

            foreach (var name in units.Queries)
            {
                context.Out.Write($"{key}\tquery\t{name}\n");
            }
        }

        return 0;
    }
}
