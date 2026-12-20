namespace Experiments.Drivers;

/// <summary>`exp inputs check`: every input against the format of an input, one line per problem.</summary>
internal static class InputsCheck
{
    public static readonly Command Command = new(
        "inputs check",
        "inputs check [<inputs root>]",
        [],
        [],
        Run);

    private static int Run(Arguments arguments, Context context)
    {
        arguments.NoMoreThan(1);
        var named = arguments.Positional.Count > 0 ? arguments.Positional[0] : null;
        var layout = Layout.Find(context, named);
        var root = named ?? layout.Inputs;
        var problems = new List<string>();
        var inputs = Inputs.LoadAll(root, Frameworks.Load(layout), problems);
        problems.AddRange(Inputs.Keys(root).SelectMany(key => Inputs.SourceNotes(root, key)));

        // An identifier names one input. Two folders with one identifier are two problems.
        foreach (var group in inputs.Where(input => input.Id.Length > 0).GroupBy(input => input.Key.Split('/')[0] + "/" + input.Id).Where(group => group.Count() > 1))
        {
            problems.Add($"{group.Key}: the identifier is used by {group.Count()} inputs.");
        }

        foreach (var problem in problems)
        {
            context.Out.WriteLine(problem);
        }

        context.Out.WriteLine(problems.Count == 0
            ? $"{inputs.Count} inputs, no problem."
            : $"{inputs.Count} inputs, {problems.Count} problems.");
        return problems.Count == 0 ? 0 : 1;
    }
}
