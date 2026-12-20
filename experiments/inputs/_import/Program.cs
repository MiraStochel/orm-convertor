using Experiments.Inputs.Import;

// import <repository root> <output root> [--verify "<connection string>"]
//     Writes the populations matrix and external under the output root and checks them.
// check <output root> [--verify "<connection string>"]
//     Checks the inputs under the output root against FORMATS, section 2. Reads nothing else.
//
// benchmarks <output root> --tool <address> --release <version> --verify "<connection string>" [--sets <ldbc,fiben,sede>]
//     Writes the population benchmark under the output root: the catalogs an instance of the tool serves at the address,
//     over the data sets loaded into the server (datasets/README.md), and checks the inputs it wrote.
//     The address may be a folder holding <set>.json, the catalogs as the tool served them.
//
// benchmarks-timing <output root> --tool <address or folder> --verify "<connection string>" [--sets <ldbc,fiben,sede>]
//     Times every query of the catalogs once with a cold cache and writes _import/benchmarks/timing.tsv and slow.tsv,
//     which benchmarks reads for its time rule. Run it on a server that runs nothing else.
//
// The connection string names a SQL Server without a database. The import and the check create the database
// ExperimentsImport there when it is missing, and a schema per check, which they drop again.

try
{
    var arguments = args.ToList();
    string? server = null;
    var verify = arguments.IndexOf("--verify");
    if (verify >= 0)
    {
        if (verify + 1 >= arguments.Count)
        {
            throw new ImportException("--verify takes a connection string.");
        }

        server = arguments[verify + 1];
        arguments.RemoveRange(verify, 2);
    }

    if (arguments is ["benchmarks-timing", ..])
    {
        string? Named(string name)
        {
            var at = arguments.IndexOf(name);
            if (at < 0 || at + 1 >= arguments.Count)
            {
                return null;
            }

            var value = arguments[at + 1];
            arguments.RemoveRange(at, 2);
            return value;
        }

        var timingTool = Named("--tool");
        var timingSets = Named("--sets")?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? [];
        if (server is null || timingTool is null || arguments is not ["benchmarks-timing", var timingRoot])
        {
            Console.Error.WriteLine("usage: Import benchmarks-timing <output root> --tool <address or folder> --verify \"<connection string>\" [--sets <ldbc,fiben,sede>]");
            return 2;
        }

        return await BenchmarkImport.Time(Path.GetFullPath(timingRoot), timingTool, server, timingSets);
    }

    if (arguments is ["benchmarks", ..])
    {
        string Option(string name)
        {
            var at = arguments.IndexOf(name);
            if (at < 0 || at + 1 >= arguments.Count)
            {
                throw new ImportException($"benchmarks needs {name} <value>.");
            }

            var value = arguments[at + 1];
            arguments.RemoveRange(at, 2);
            return value;
        }

        var tool = Option("--tool");
        var release = Option("--release");
        var sets = arguments.Contains("--sets") ? Option("--sets").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) : [];
        if (server is null || arguments is not ["benchmarks", var benchmarkRoot])
        {
            Console.Error.WriteLine("usage: Import benchmarks <output root> --tool <address> --release <version> --verify \"<connection string>\" [--sets <ldbc,fiben,sede>]");
            return 2;
        }

        var written = new Summary();
        await BenchmarkImport.Run(Path.GetFullPath(benchmarkRoot), tool, release, server, sets, written);
        foreach (var (kind, count) in written.Inputs.Concat(written.Items).OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            Console.WriteLine($"{kind}: {count}");
        }

        Section("left out", written.LeftOut);
        return 0;
    }

    var database = server is null ? null : new Database(server);

    if (arguments is ["check", var checkedRoot])
    {
        return Report(Path.GetFullPath(checkedRoot), database);
    }

    if (arguments is not [var repositoryRoot, var outputRoot])
    {
        Console.Error.WriteLine("usage: Import <repository root> <output root> [--verify \"<connection string>\"]");
        Console.Error.WriteLine("       Import check <output root> [--verify \"<connection string>\"]");
        return 2;
    }

    var repository = new Repository(repositoryRoot);
    var output = Path.GetFullPath(outputRoot);
    var tables = AppContext.BaseDirectory;

    // The commit is recorded as the origin of every input, so nothing the import reads may differ from it.
    var changed = repository.Changed([.. MatrixImport.SourcePaths, .. ExternalImport.SourcePaths]);
    if (changed.Length > 0)
    {
        throw new ImportException($"The source paths differ from the commit:\n{changed}");
    }

    var commit = repository.Commit();
    var summary = new Summary();

    foreach (var population in (string[])[MatrixImport.Population, ExternalImport.Population])
    {
        var folder = Path.Combine(output, population);
        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    MatrixImport.Run(repository, commit, output, tables, database, summary);
    ExternalImport.Run(repository, commit, output, tables, database, summary);

    Console.WriteLine($"commit {commit}");
    Console.WriteLine(database is null
        ? "references not run: no --verify, so every item is written as unverified"
        : $"references run in the database {Database.Name}");

    foreach (var (population, count) in summary.Inputs)
    {
        Console.WriteLine($"inputs {population}: {count}, items: {summary.Items.GetValueOrDefault(population)}");
    }

    foreach (var (value, count) in summary.Verified.OrderBy(pair => pair.Key, StringComparer.Ordinal))
    {
        Console.WriteLine($"referenceVerified {value}: {count}");
    }

    Section("removed or rewritten", summary.Stripped.Select(pair => $"{pair.Key}: {pair.Value}"));
    Section("left out", summary.LeftOut);
    Section("mismatches", summary.Mismatches);
    Section("notes", summary.Notes);

    var result = Report(output, database);
    return summary.Mismatches.Count > 0 ? 1 : result;
}
catch (ImportException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}

static void Section(string title, IEnumerable<string> lines)
{
    var list = lines.ToList();
    Console.WriteLine($"{title}: {(list.Count == 0 ? "none" : list.Count)}");
    foreach (var line in list)
    {
        Console.WriteLine($"  {line}");
    }
}

static int Report(string root, Database? database)
{
    var findings = Check.Run(root, database, out var inputs, out var references);
    Console.WriteLine($"check: {inputs} inputs, {references} references run{(database is null ? " (no --verify)" : string.Empty)}, {findings.Count} findings");
    foreach (var finding in findings)
    {
        Console.WriteLine($"  {finding}");
    }

    return findings.Count == 0 ? 0 : 1;
}
