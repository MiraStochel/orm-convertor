using Experiments.Drivers.Attempts.Channels;

namespace Experiments.Drivers.Attempts.Tests;

/// <summary>The parts that need no server: the table file, the generator of the order, the cost, the normalization of a context block, the write-back of the schema placeholder.</summary>
public sealed class CoreTests
{
    [Fact]
    public void A_table_keeps_unknown_columns_and_its_line_ends_and_gets_the_columns_it_lacks()
    {
        var file = Path.Combine(Path.GetTempPath(), $"attempt-tests-{Guid.NewGuid():N}.tsv");
        try
        {
            File.WriteAllText(file, "attempt\tcell\tmine\tproducer\r\na-1\tc1\tkeep me\tp\r\na-2\tc2\r\n\r\n");
            var ledger = new Ledger(file);

            ledger.Update("a-2", new Dictionary<string, string> { ["status"] = "ok", ["note"] = "a\ttab and a\nline break" });

            var lines = File.ReadAllText(file).Split("\r\n");
            Assert.StartsWith("attempt\tcell\tmine\tproducer\tprompt\t", lines[0]);
            Assert.EndsWith("\tstatus\tnote", lines[0]);
            Assert.StartsWith("a-1\tc1\tkeep me\tp\t", lines[1]);
            Assert.EndsWith("\tok\ta tab and a line break", lines[2]);
            Assert.Equal(4, lines.Length);
            Assert.Equal(string.Empty, lines[3]);
            Assert.All(lines.Take(3), line => Assert.Equal(lines[0].Count(character => character == '\t'), line.Count(character => character == '\t')));
            Assert.Empty(Directory.GetFiles(Path.GetDirectoryName(file)!, $".{Path.GetFileName(file)}*"));

            Assert.Throws<DriverException>(() => ledger.Update("a-3", new Dictionary<string, string> { ["status"] = "ok" }));
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void The_generator_gives_the_same_order_for_a_seed_on_every_runtime()
    {
        // The first outputs of xoshiro256** seeded through SplitMix64 from 0: fixed numbers, so a change of the
        // generator, or of a runtime under it, fails here.
        var generator = new Prng(0);
        Assert.Equal(0x99EC5F36CB75F2B4UL, generator.Next());
        Assert.Equal(0xBF6E1F784956452AUL, generator.Next());

        var items = Enumerable.Range(0, 20).ToList();
        new Prng(20261208).Shuffle(items);
        var again = Enumerable.Range(0, 20).ToList();
        new Prng(20261208).Shuffle(again);
        Assert.Equal(items, again);
        Assert.Equal(Enumerable.Range(0, 20), items.Order());
        Assert.NotEqual(Enumerable.Range(0, 20), items);

        // Every position gets every value about equally often.
        var counts = new int[3, 3];
        var many = new Prng(7);
        for (var i = 0; i < 30_000; i++)
        {
            var three = new List<int> { 0, 1, 2 };
            many.Shuffle(three);
            for (var position = 0; position < 3; position++)
            {
                counts[position, three[position]]++;
            }
        }

        Assert.All(counts.Cast<int>(), count => Assert.InRange(count, 9_500, 10_500));
    }

    [Fact]
    public void The_cost_is_tokens_times_the_price_list_without_a_cache_discount_or_machine_time_times_the_rate()
    {
        var prices = new Prices("2026-01-01", "test", 3m, 15m);

        Assert.Equal(0.0105m, Cost.FromPrices(prices, 1000, 500, 200, reasoningInsideOutput: true));
        Assert.Equal(0.0135m, Cost.FromPrices(prices, 1000, 500, 200, reasoningInsideOutput: false));
        Assert.Null(Cost.FromPrices(prices, null, 500, null, true));
        Assert.Null(Cost.FromPrices(null, 1000, 500, null, true));

        // A request whose input is above the threshold of the higher tier is priced at it as a whole; at the threshold it is not.
        var tiered = prices with { Above = new PriceTier(1000, 6m, 30m) };
        Assert.Equal(0.0105m, Cost.FromPrices(tiered, 1000, 500, null, true));
        Assert.Equal((1001 * 6m + 500 * 30m) / 1_000_000m, Cost.FromPrices(tiered, 1001, 500, null, true));

        // 2 s at 90 W and 0.25 USD per kWh.
        Assert.Equal(2m * 90m / 3_600_000m * 0.25m, Cost.FromMachine(new Machine(90m, 0.25m), 2.0));
        Assert.Null(Cost.FromMachine(null, 2.0));
    }

    [Fact]
    public void The_history_of_a_row_adds_up_what_its_earlier_requests_cost()
    {
        var row = new TsvRow { ["status"] = "failed", ["tokensIn"] = "100", ["tokensOut"] = "7", ["costUsd"] = "0.002", ["note"] = "HTTP 500" };
        var first = MakeCommand.History.Of(row);
        Assert.Equal("earlier requests: 1 failed, 0 refused, 0 interrupted, tokensIn 100, tokensOut 7, costUsd 0.002", first.ToString());

        // The driver was stopped while the next request was out: the row has the history, a start and no status.
        var interrupted = new TsvRow { ["status"] = string.Empty, ["startedUtc"] = "2026-01-01T00:00:00.000Z", ["note"] = first.ToString() };
        var second = MakeCommand.History.Of(interrupted);
        Assert.Equal("earlier requests: 1 failed, 0 refused, 1 interrupted, tokensIn 100, tokensOut 7, costUsd 0.002, unknown 1", second.ToString());

        var refused = new TsvRow { ["status"] = "refused", ["tokensIn"] = "50", ["tokensOut"] = "3", ["costUsd"] = "0.0015", ["note"] = second + "; the request carries 2 tools" };
        Assert.Equal("earlier requests: 1 failed, 1 refused, 1 interrupted, tokensIn 150, tokensOut 10, costUsd 0.0035, unknown 1", MakeCommand.History.Of(refused).ToString());

        Assert.False(MakeCommand.History.Of(new TsvRow()).Any);
    }

    /// <summary>An interrupted request, or a failed one that reported no usage, has its tokens and cost unknown, never zero.</summary>
    [Fact]
    public void A_request_without_tokens_is_unknown_and_not_zero()
    {
        var interrupted = new TsvRow { ["status"] = string.Empty, ["startedUtc"] = "2026-01-01T00:00:00.000Z" };
        var history = MakeCommand.History.Of(interrupted);
        Assert.Equal("earlier requests: 0 failed, 0 refused, 1 interrupted, tokensIn , tokensOut , costUsd , unknown 1", history.ToString());

        // Read back, and a failed request without usage added: still nothing known.
        var failed = new TsvRow { ["status"] = "failed", ["note"] = history + "; cause: HTTP error before any output; HTTP 529" };
        Assert.Equal("earlier requests: 1 failed, 0 refused, 1 interrupted, tokensIn , tokensOut , costUsd , unknown 2", MakeCommand.History.Of(failed).ToString());

        // A note of the form written before the count: its interrupted requests are the unknown ones.
        var old = new TsvRow { ["status"] = "ok", ["note"] = "earlier requests: 0 failed, 0 refused, 1 interrupted, tokensIn 0, tokensOut 0, costUsd 0; capture accepted" };
        Assert.Equal(1, MakeCommand.History.Of(old).Unknown);
    }

    [Fact]
    public void A_context_block_is_hashed_with_its_volatile_parts_replaced()
    {
        var directory = Path.Combine(Path.GetTempPath(), "attempt-tests", "some folder");
        var check = new CaptureCheck(directory, [], [@"cch=[0-9a-f]+"]);

        var one = check.Normalize($"cwd: {directory}\r\nalso {directory.Replace('\\', '/')}\nDate: 2026-12-08, mail a.b@example.org, header cch=1f2e3d;\n");
        var other = check.Normalize($"cwd: {directory}\nalso {directory.Replace('\\', '/')}\nDate: 2027-01-31, mail someone.else@example.com, header cch=998877;");

        Assert.Equal("cwd: <cwd>\nalso <cwd>\nDate: <date>, mail <email>, header <volatile>;", one);
        Assert.Equal(one, other);
        Assert.Equal("on <date> and on <date>, <date> too", check.Normalize("on December 8, 2026 and on 8 Dec 2026, 12/8/2026 too"));
        Assert.Equal("version 2.1.339 stays, and so does 16 GB", check.Normalize("version 2.1.339 stays, and so does 16 GB"));
    }

    [Fact]
    public void The_placeholder_is_written_back_where_the_name_stands_as_a_schema_and_nowhere_else()
    {
        static string Back(string text) => ToolApi.PlaceholderBack(text, "exp");

        Assert.Equal("FROM {{schema}}.Products p JOIN [{{schema}}].[Orders] o", Back("FROM exp.Products p JOIN [exp].[Orders] o"));
        Assert.Equal("[Table(\"Products\", Schema = \"{{schema}}\")]", Back("[Table(\"Products\", Schema = \"exp\")]"));
        Assert.Equal("<class name=\"Product\" table=\"Products\" schema=\"{{schema}}\">", Back("<class name=\"Product\" table=\"Products\" schema=\"exp\">"));
        Assert.Equal("@Table(name = \"Products\", schema = \"{{schema}}\")", Back("@Table(name = \"Products\", schema = \"exp\")"));

        // A word that only equals the name is no schema.
        Assert.Equal("var exp = Math.exp(x) + expression; // an exp. Really.", Back("var exp = Math.exp(x) + expression; // an exp. Really."));
        Assert.Equal("EXP.Products", Back("EXP.Products"));
        Assert.True(ToolApi.Mentions("EXP.Products", "exp", ignoreCase: true));
        Assert.False(ToolApi.Mentions("EXP.Products", "exp"));
    }

    [Fact]
    public void The_example_producer_files_are_read_by_the_driver_and_cover_every_protocol()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !Directory.Exists(Path.Combine(folder.FullName, "producers", "examples")))
        {
            folder = folder.Parent;
        }

        if (folder is null)
        {
            Assert.Skip("The folder producers/examples was not found above the test program: the tests run outside the repository.");
        }

        var protocols = Directory.GetFiles(Path.Combine(folder.FullName, "producers", "examples"), "*.json")
            .Select(file => Producer.Load(file, Path.GetFileNameWithoutExtension(file)))
            .Select(producer => producer.Protocol)
            .ToList();

        Assert.Equal([Producer.Anthropic, Producer.AnthropicBatch, Producer.Client, Producer.OpenAi, Producer.Tool], protocols.Distinct().Order());
    }

    /// <summary>The producer files of the folder (not the examples): each is read, its channel takes its settings, and none holds a placeholder.</summary>
    [Fact]
    public async Task The_producer_files_of_the_folder_are_read_and_checked_by_the_driver()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder is not null && !Directory.Exists(Path.Combine(folder.FullName, "producers", "examples")))
        {
            folder = folder.Parent;
        }

        if (folder is null)
        {
            Assert.Skip("The folder producers was not found above the test program: the tests run outside the repository.");
        }

        var files = Directory.GetFiles(Path.Combine(folder.FullName, "producers"), "*.json");
        Assert.NotEmpty(files);
        foreach (var file in files)
        {
            var producer = Producer.Load(file, Path.GetFileNameWithoutExtension(file));
            Assert.DoesNotContain("\"<", File.ReadAllText(file));
            IChannel? channel = producer.Protocol switch
            {
                Producer.OpenAi => new OpenAiChannel(producer),
                Producer.Anthropic => new AnthropicChannel(producer),
                Producer.AnthropicBatch => new AnthropicBatchChannel(producer),
                Producer.Client => new ClientChannel(producer),
                Producer.Tool => new ToolChannel(producer),
                "manual" => null,
                var other => throw new Xunit.Sdk.XunitException($"{file}: the protocol {other} is not known."),
            };

            if (channel is not null)
            {
                await using (channel)
                {
                    channel.CheckSettings();
                }
            }
        }
    }

    [Theory]
    [InlineData("csharp", "Dapper", 90)]
    [InlineData("java", "MyBatis", 100)]
    [InlineData("xml", "NHibernate", 30)]
    [InlineData("sql", "Dapper", 40)]
    [InlineData("hql", "NHibernate", 50)]
    [InlineData("hql", "Hibernate", 80)]
    [InlineData("jpql", "EclipseLink", 80)]
    public void The_language_of_an_input_file_gives_the_content_type_the_tool_reads(string lang, string source, int expected)
    {
        Assert.Equal(expected, ToolApi.ContentType(lang, source, null));
        Assert.Equal(40, ToolApi.ContentType(lang, source, "SqlQuery"));
        Assert.Throws<DriverException>(() => ToolApi.ContentType("text", source, null));
    }
    /// <summary>The attempts of a run are made against the inputs of its commit: the tool gets the files of that commit, not those of the working tree.</summary>
    [Fact]
    public void The_inputs_of_a_run_are_those_of_its_commit()
    {
        using var run = new TestRun();
        var file = Path.Combine(run.Root, "inputs", "set", "In", "input.json");
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, "{ \"items\": [ { \"name\": \"FindOld\" } ] }");
        string Git(params string[] arguments)
        {
            var start = new System.Diagnostics.ProcessStartInfo("git") { WorkingDirectory = run.Root, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
            foreach (var argument in new[] { "-c", "user.name=test", "-c", "user.email=test@example.org", "-c", "commit.gpgsign=false" }.Concat(arguments))
            {
                start.ArgumentList.Add(argument);
            }

            using var process = System.Diagnostics.Process.Start(start)!;
            var printed = process.StandardOutput.ReadToEnd();
            process.StandardError.ReadToEnd();
            process.WaitForExit();
            return printed.Trim();
        }

        Git("init", "-q");
        Git("add", "-A");
        Git("commit", "-q", "-m", "run");
        var commit = Git("rev-parse", "HEAD");
        File.WriteAllText(Path.Combine(run.Folder, "run.json"), $"{{ \"protocol\": \"draft\", \"commit\": \"{commit}\", \"producers\": [] }}");
        File.WriteAllText(file, "{ \"items\": [ { \"name\": \"FindResult\" } ] }");

        var log = new StringWriter();
        var folder = RunFolder.Open(run.Folder, null, null);
        folder.Log = log;
        Assert.Equal(Path.Combine(run.Folder, "work", "inputs-" + commit[..12]), folder.InputsDirectory);
        Assert.Contains("FindOld", File.ReadAllText(Path.Combine(folder.InputsDirectory, "set", "In", "input.json")));
        Assert.Contains("were taken out of git", log.ToString());

        // --inputs overrides.
        Assert.Equal(Path.Combine(run.Root, "inputs"), RunFolder.Open(run.Folder, null, Path.Combine(run.Root, "inputs")).InputsDirectory);

        // git keeps its objects read-only, which the removal of the test folder does not expect.
        foreach (var path in Directory.EnumerateFiles(Path.Combine(run.Root, ".git"), "*", SearchOption.AllDirectories))
        {
            File.SetAttributes(path, FileAttributes.Normal);
        }
    }
}
