using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;

namespace Experiments.Drivers.Attempts.Tests;

/// <summary>
/// The protocol <c>orm-convertor-http</c> against a stub of the tool's conversion endpoint. The
/// stub answers in the shape of the tool's own response: the frameworks, the content types, the
/// record kinds and the catalog state as the numbers of their enumerations, in camelCase.
/// </summary>
public sealed class ToolTests : IDisposable
{
    private readonly TestRun run = new();

    public void Dispose() => run.Dispose();

    /// <summary>An input of the source Dapper: a C# file and a SQL file, both with the schema placeholder. The C# file has CRLF and begins with a byte order mark.</summary>
    private void Input(string name = "In")
    {
        var folder = Path.Combine(run.Root, "inputs", "set", name);
        Directory.CreateDirectory(Path.Combine(folder, "files"));
        File.WriteAllText(Path.Combine(folder, "input.json"), """
            {
              "id": "In", "population": "matrix", "source": "Dapper",
              "files": [ { "file": "Shop.cs", "lang": "csharp" }, { "file": "FindCheapProducts.sql", "lang": "sql" } ],
              "items": []
            }
            """);
        File.WriteAllText(Path.Combine(folder, "files", "Shop.cs"), "[Table(\"Products\", Schema = \"{{schema}}\")]\r\npublic class Product { public int ProductId { get; set; } }\r\n", new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        File.WriteAllText(Path.Combine(folder, "files", "FindCheapProducts.sql"), "SELECT ProductId FROM {{schema}}.Products WHERE Price < @maxPrice\n");
        File.WriteAllText(Path.Combine(folder, "schema.sql"),
            "CREATE TABLE {{schema}}.Categories (CategoryId int NOT NULL PRIMARY KEY);\r\nGO\r\n"
            + "CREATE TABLE {{schema}}.Products (ProductId int NOT NULL PRIMARY KEY, Price decimal(9,2) NOT NULL,\n"
            + "  CategoryId int NOT NULL REFERENCES {{schema}}.Categories (CategoryId));\ngo\n");
    }

    /// <summary>The answer of a conversion as the tool gives it: the artifacts echo the units the stub received, so a test sees what was sent.</summary>
    private static JsonObject Converted(Received received, int catalogState, string version = "2.4.2")
    {
        var request = received.Json;
        var units = request["sources"]!.AsArray();
        return new JsonObject
        {
            ["runId"] = Guid.NewGuid().ToString(),
            ["toolVersion"] = version,
            ["sourceFramework"] = request["sourceOrm"]!.GetValue<int>(),
            ["sourceFrameworkVersion"] = "2.1.72",
            ["targetFramework"] = request["targetOrm"]!.GetValue<int>(),
            ["targetFrameworkVersion"] = "10.0.0",
            ["targetDatabaseDialect"] = 10,
            ["sources"] = new JsonArray(
                new JsonObject
                {
                    ["contentType"] = 10,
                    ["content"] = "// from " + units[0]!["name"]!.GetValue<string>() + "\r\n" + units[0]!["content"]!.GetValue<string>(),
                    ["name"] = null,
                    ["entity"] = "Product",
                    ["units"] = new JsonArray("Shop.cs"),
                },
                new JsonObject
                {
                    ["contentType"] = 20,
                    ["content"] = "public static List<Product> FindCheapProducts(ShopContext db, decimal maxPrice) => db.Products.FromSqlRaw(\"" + units[1]!["content"]!.GetValue<string>().Trim() + "\").ToList();",
                    ["name"] = null,
                    ["entity"] = null,
                    ["units"] = new JsonArray("FindCheapProducts.sql"),
                },
                new JsonObject { ["contentType"] = 20, ["content"] = "```\nvar exp = Math.Exp(1); // a fence and a word like the schema's name\n```", ["name"] = null, ["entity"] = null, ["units"] = new JsonArray() }),
            ["records"] = new JsonArray(
                new JsonObject { ["kind"] = 5, ["framework"] = 30, ["artifact"] = 10, ["entity"] = "Product", ["property"] = "ProductId", ["category"] = 3, ["feature"] = null, ["unit"] = null, ["query"] = null, ["reason"] = "The key was supplied from the catalog table exp.Products." },
                new JsonObject { ["kind"] = 2, ["framework"] = 30, ["artifact"] = null, ["entity"] = null, ["property"] = null, ["category"] = null, ["feature"] = 4, ["unit"] = "FindCheapProducts.sql", ["query"] = "FindCheapProducts", ["reason"] = "The ordering was lost." }),
            ["facts"] = new JsonArray(),
            ["catalogState"] = catalogState,
            ["catalogReadMilliseconds"] = catalogState == 2 ? 12.5 : null,
            ["declaredSourceDialect"] = null,
            ["maxNestingDepth"] = 128,
            ["maxQueryTextLength"] = 1048576,
        };
    }

    private static Task<StubServer> ToolAsync(int catalogState, string version = "2.4.2") => StubServer.StartAsync(async (received, response) =>
    {
        if (received.Path.EndsWith("/ready", StringComparison.Ordinal))
        {
            return;
        }

        response.ContentType = "application/json";
        await response.WriteAsync(Converted(received, catalogState, version).ToJsonString());
    });

    private static JsonObject Settings(string? url, string? urlNoSchema, JsonObject? extra = null)
    {
        extra ??= [];
        extra["urlNoSchema"] = urlNoSchema;
        extra["warmRepeats"] ??= 3;
        var settings = new JsonObject
        {
            ["kind"] = "tool",
            ["channel"] = "tool",
            ["protocol"] = "orm-convertor-http",
            ["version"] = "2.4.2",
            ["machine"] = new JsonObject { ["watts"] = 3_600_000, ["usdPerKwh"] = 1 },
            ["extra"] = extra,
        };
        if (url is not null)
        {
            settings["url"] = url;
        }

        return settings;
    }

    [Fact]
    public async Task A_conversion_becomes_a_reply_with_the_placeholder_written_back_and_a_row_of_timings()
    {
        Input();
        await using var tool = await ToolAsync(catalogState: 0);
        run.Producer("tool", Settings(null, tool.Url + "/orm"));
        var attempts = run.Cell("c0000000301", "tool", "the tool gets no prompt\n", attempts: 2, variant: "no-schema");

        var (exit, output, error) = await run.MakeAsync("tool", "--order", "ledger");

        Assert.True(exit == 0, output + error);

        // The request: the frameworks and the languages as the numbers of the API, the files under their names,
        // and the placeholder replaced by the name of the catalog schema. One first request and three warm ones per attempt.
        Assert.Equal(8, tool.Requests.Count);
        Assert.All(tool.Requests, request => Assert.Equal("/orm/convert", request.Path));
        var body = tool.Requests[0].Json;
        Assert.Equal(10, body["sourceOrm"]!.GetValue<int>());
        Assert.Equal(30, body["targetOrm"]!.GetValue<int>());
        var units = body["sources"]!.AsArray();
        Assert.Equal(2, units.Count);
        Assert.Equal(90, units[0]!["contentType"]!.GetValue<int>());
        Assert.Equal("Shop.cs", units[0]!["name"]!.GetValue<string>());
        Assert.Equal("[Table(\"Products\", Schema = \"exp\")]\npublic class Product { public int ProductId { get; set; } }\n", units[0]!["content"]!.GetValue<string>());
        Assert.Equal(40, units[1]!["contentType"]!.GetValue<int>());
        Assert.Contains("FROM exp.Products", units[1]!["content"]!.GetValue<string>());
        Assert.DoesNotContain("{{schema}}", tool.Requests[0].Body);
        Assert.Equal(["sourceOrm", "targetOrm", "sources"], body.AsObject().Select(pair => pair.Key));
        Assert.All(tool.Requests, request => Assert.Equal(tool.Requests[0].Body, request.Body));

        // The reply: a FILE block per artifact with the content type as the role, the placeholder back, a REPORT block.
        var reply = run.Reply(attempts[0]);
        Assert.DoesNotContain("\r", reply);
        Assert.Contains("FILE: Product.cs | CSharpEntity\n```csharp\n// from Shop.cs\n[Table(\"Products\", Schema = \"{{schema}}\")]\n", reply);
        Assert.Contains("FILE: CSharpQuery.cs | CSharpQuery\n```csharp\npublic static List<Product> FindCheapProducts(", reply);
        Assert.Contains("FROM {{schema}}.Products WHERE", reply);

        // A second artifact of one role gets a number, a fence inside the content a longer fence around it,
        // and a word that only looks like the schema's name stays.
        Assert.Contains("FILE: CSharpQuery2.cs | CSharpQuery\n````csharp\n```\nvar exp = Math.Exp(1);", reply);
        Assert.Contains("\n```\n````\n", reply);

        var report = JsonNode.Parse(reply[(reply.IndexOf("REPORT:\n```json\n", StringComparison.Ordinal) + 16)..reply.LastIndexOf("\n```", StringComparison.Ordinal)])!;
        Assert.Equal("tool 2.4.2", report["model"]!.GetValue<string>());
        Assert.Empty(report["toolsUsed"]!.AsArray());
        Assert.Empty(report["contextUsed"]!.AsArray());
        var assumptions = report["assumptions"]!.AsArray().Select(text => text!.GetValue<string>()).ToList();
        Assert.Equal(
            [
                "Supplied (Product.ProductId, artifact CSharpEntity): The key was supplied from the catalog table {{schema}}.Products.",
                "Loss (query FindCheapProducts, unit FindCheapProducts.sql): The ordering was lost.",
            ],
            assumptions);

        // The records as the tool returned them, beside the reply.
        var records = JsonNode.Parse(File.ReadAllText(run.AttemptFile(attempts[0], "records.json")))!.AsArray();
        Assert.Equal(2, records.Count);
        Assert.Equal("The key was supplied from the catalog table exp.Products.", records[0]!["reason"]!.GetValue<string>());

        var row = run.Row(attempts[0]);
        Assert.Equal("ok", row["status"]);
        Assert.Equal("tool", row["channel"]);
        Assert.Equal("2.4.2", row["version"]);
        Assert.Equal("machine", row["costBasis"]);
        Assert.InRange(Math.Abs(double.Parse(row["seconds"], CultureInfo.InvariantCulture) - double.Parse(row["costUsd"], CultureInfo.InvariantCulture)), 0, 0.001);
        Assert.Equal(string.Empty, row["tokensIn"]);
        Assert.Contains("catalog NotConfigured; 3 artifacts, 2 records", row["note"]);

        // The second attempt of the cell says whether the tool gave the same bytes.
        Assert.Contains($"reply identical to {attempts[0]}", run.Row(attempts[1])["note"]);
        Assert.Equal(reply, run.Reply(attempts[1]));

        // timings.tsv: one row per attempt.
        var timings = File.ReadAllLines(Path.Combine(run.Folder, "timings.tsv"));
        Assert.Equal("cell\tattempt\tfirstMs\twarmMedianMs\twarmRuns\tcatalogReadMs\tinputBytes\tcoldMs", timings[0]);
        Assert.Equal(3, timings.Length);
        var timing = timings[1].Split('\t');
        Assert.Equal("c0000000301", timing[0]);
        Assert.Equal(attempts[0], timing[1]);
        Assert.Equal(double.Parse(row["seconds"], CultureInfo.InvariantCulture) * 1000, double.Parse(timing[2], CultureInfo.InvariantCulture), 0.6);
        Assert.True(double.Parse(timing[3], CultureInfo.InvariantCulture) > 0);
        Assert.Equal("3", timing[4]);
        Assert.Equal(string.Empty, timing[5]);
        Assert.Equal(units.Sum(unit => System.Text.Encoding.UTF8.GetByteCount(unit!["content"]!.GetValue<string>())).ToString(CultureInfo.InvariantCulture), timing[6]);
        Assert.Equal(string.Empty, timing[7]);
    }

    /// <summary>With extra.wholeFiles the request asks for whole files, and a query is named after the type it declares. The test above sends no such field.</summary>
    [Fact]
    public async Task Whole_files_are_asked_for_by_the_producer_file_and_named_after_their_type()
    {
        Input();
        await using var tool = await StubServer.StartAsync(async (received, response) =>
        {
            var converted = Converted(received, 0);
            converted["sources"] = new JsonArray(
                new JsonObject { ["contentType"] = 70, ["content"] = "package shop;\r\n\r\nimport java.util.List;\r\n\r\npublic final class FindCheapProductsQuery {\r\n}", ["entity"] = null },
                new JsonObject { ["contentType"] = 70, ["content"] = "package shop;\n\npublic interface ProductMapper {\n}", ["entity"] = null },
                new JsonObject { ["contentType"] = 20, ["content"] = "namespace Shop;\n\npublic static class CountProductsQuery\n{\n}", ["entity"] = null },
                new JsonObject { ["contentType"] = 20, ["content"] = "public static int Bare() => 1; // public class No", ["entity"] = null });
            response.ContentType = "application/json";
            await response.WriteAsync(converted.ToJsonString());
        });
        run.Producer("tool", Settings(null, tool.Url, new JsonObject { ["wholeFiles"] = true }));
        var attempt = run.Cell("c0000000320", "tool", "unused\n", variant: "no-schema")[0];

        var (exit, output, error) = await run.MakeAsync("tool");

        Assert.True(exit == 0, output + error);
        Assert.All(tool.Requests, request => Assert.True(request.Json["wholeFiles"]!.GetValue<bool>()));
        var names = run.Reply(attempt).Split('\n').Where(line => line.StartsWith("FILE: ", StringComparison.Ordinal));
        Assert.Equal(["FILE: FindCheapProductsQuery.java | JavaQuery", "FILE: ProductMapper.java | JavaQuery", "FILE: CountProductsQuery.cs | CSharpQuery", "FILE: CSharpQuery.cs | CSharpQuery"], names);
    }

    [Fact]
    public async Task Without_a_set_count_the_warm_requests_go_on_for_three_runs_and_a_second()
    {
        Input();
        await using var tool = await ToolAsync(catalogState: 0);
        var settings = Settings(null, tool.Url);
        settings["extra"]!.AsObject().Remove("warmRepeats");
        run.Producer("tool", settings);
        var attempt = run.Cell("c0000000302", "tool", "unused\n", variant: "no-schema")[0];

        var (exit, _, _) = await run.MakeAsync("tool");

        Assert.Equal(0, exit);
        var timing = File.ReadAllLines(Path.Combine(run.Folder, "timings.tsv"))[1].Split('\t');
        var runs = int.Parse(timing[4], CultureInfo.InvariantCulture);
        Assert.True(runs >= 3);
        Assert.True(runs * double.Parse(timing[3], CultureInfo.InvariantCulture) > 300 || runs == 5000, $"{runs} warm runs with a median of {timing[3]} ms");
        Assert.Equal(runs + 1, tool.Requests.Count);
        Assert.Equal("ok", run.Row(attempt)["status"]);
    }

    [Fact]
    public async Task A_conversion_the_tool_refuses_is_a_reply_without_a_file()
    {
        Input();
        await using var tool = await StubServer.StartAsync(async (received, response) =>
        {
            response.ContentType = "application/json";
            if (received.Json["targetOrm"]!.GetValue<int>() == 60)
            {
                // The answer of an instance to a request it cannot act on: ProblemDetails.
                response.StatusCode = 400;
                response.ContentType = "application/problem+json";
                await response.WriteAsync("""{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"Bad Request","status":400,"detail":"Source unit 1 is null; a unit declares a content type and a content."}""");
                return;
            }

            var converted = Converted(received, 0);
            converted["sources"] = new JsonArray();
            converted["records"] = new JsonArray(new JsonObject { ["kind"] = 1, ["framework"] = 40, ["entity"] = "Product", ["reason"] = "The entity has no key and the target requires one." });
            await response.WriteAsync(converted.ToJsonString());
        });
        run.Producer("tool", Settings(null, tool.Url));
        var refusedByRecords = run.Cell("c0000000303", "tool", "unused\n", target: "Hibernate", variant: "no-schema")[0];
        var refusedByStatus = run.Cell("c0000000304", "tool", "unused\n", target: "MyBatis", variant: "no-schema")[0];

        var (exit, output, error) = await run.MakeAsync("tool");

        Assert.True(exit == 0, output + error);
        foreach (var attempt in (string[])[refusedByRecords, refusedByStatus])
        {
            Assert.Equal("ok", run.Row(attempt)["status"]);
            Assert.DoesNotContain("FILE:", run.Reply(attempt));
            Assert.StartsWith("REPORT:\n```json\n", run.Reply(attempt));
        }

        Assert.Contains("Failure (Product): The entity has no key and the target requires one.", run.Reply(refusedByRecords));
        Assert.Contains("Refused: Source unit 1 is null", run.Reply(refusedByStatus));
        Assert.Contains("HTTP 400", run.Row(refusedByStatus)["note"]);
        Assert.Equal("[]\n", File.ReadAllText(run.AttemptFile(refusedByStatus, "records.json")));
    }

    [Fact]
    public async Task An_instance_that_is_not_the_one_named_does_not_count_and_one_that_is_down_fails()
    {
        Input();
        await using var withCatalog = await ToolAsync(catalogState: 2);
        await using var otherVersion = await ToolAsync(catalogState: 0, version: "2.5.0");
        run.Producer("tool", Settings(null, withCatalog.Url));
        var attempt = run.Cell("c0000000305", "tool", "unused\n", variant: "no-schema")[0];

        // An instance that reads a catalog is not the instance of the variant no-schema.
        var (exit, _, _) = await run.MakeAsync("tool");
        Assert.Equal(3, exit);
        Assert.Equal("refused", run.Row(attempt)["status"]);
        Assert.Contains("catalog state Reached for the variant no-schema", run.Row(attempt)["note"]);
        Assert.False(run.HasReply(attempt));

        // Neither is an instance of another version than the producer file names.
        run.Producer("tool", Settings(null, otherVersion.Url));
        (exit, _, _) = await run.MakeAsync("tool", "--retry-refused");
        Assert.Equal(3, exit);
        Assert.Contains("reports the version 2.5.0", run.Row(attempt)["note"]);
        Assert.True(File.Exists(run.AttemptFile(attempt, "refused-2.txt")));

        // No instance at the address: the request failed, and it is a row.
        run.Producer("tool", Settings(null, "http://127.0.0.1:9"));
        (exit, _, _) = await run.MakeAsync("tool", "--retry-refused");
        Assert.Equal(3, exit);
        Assert.Equal("failed", run.Row(attempt)["status"]);
        Assert.StartsWith("earlier requests: 0 failed, 2 refused, 0 interrupted", run.Row(attempt)["note"]);
    }

    [Fact]
    public async Task With_cold_the_instance_is_restarted_before_the_first_request_of_the_cell()
    {
        Input();
        await using var tool = await ToolAsync(catalogState: 0);
        var extra = new JsonObject
        {
            // Stand-ins for the commands that stop and start an instance. The stub keeps running.
            ["stopCommandNoSchema"] = new JsonArray("dotnet", "--version"),
            ["startCommandNoSchema"] = "dotnet --version",
            ["readyUrlNoSchema"] = tool.Url + "/ready",
        };
        run.Producer("tool", Settings(null, tool.Url, extra));
        var attempt = run.Cell("c0000000306", "tool", "unused\n", variant: "no-schema")[0];

        var (exit, output, error) = await run.MakeAsync("tool", "--cold");

        Assert.True(exit == 0, output + error);
        Assert.Equal("/ready", tool.Requests[0].Path);
        Assert.Equal("/convert", tool.Requests[1].Path);
        var timing = File.ReadAllLines(Path.Combine(run.Folder, "timings.tsv"))[1].Split('\t');
        Assert.Equal(timing[2], timing[7]);
        Assert.NotEqual(string.Empty, timing[7]);
        Assert.Contains("cold: the instance was restarted", run.Row(attempt)["note"]);
    }

    /// <summary>
    /// The restarted instance outlives the driver. It is started without the driver's handles, so
    /// a caller that reads the output of the driver to its end does not wait for the instance.
    /// </summary>
    [Fact]
    public async Task With_cold_the_restarted_instance_does_not_hold_the_output_of_the_driver()
    {
        Input();
        await using var tool = await ToolAsync(catalogState: 0);
        const int Lives = 40;
        var extra = new JsonObject
        {
            ["stopCommandNoSchema"] = new JsonArray("dotnet", "--version"),
            // A stand-in for an instance: a process that keeps running after the driver ends.
            ["startCommandNoSchema"] = OperatingSystem.IsWindows()
                ? new JsonArray("powershell", "-NoProfile", "-Command", $"Start-Sleep -Seconds {Lives}")
                : new JsonArray("sleep", Lives.ToString(CultureInfo.InvariantCulture)),
            ["readyUrlNoSchema"] = tool.Url + "/ready",
        };
        run.Producer("tool", Settings(null, tool.Url, extra));
        run.Cell("c0000000307", "tool", "unused\n", variant: "no-schema");

        var driver = Path.Combine(AppContext.BaseDirectory, "attempt.dll");
        var start = new System.Diagnostics.ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        foreach (var argument in new[] { driver, "make", run.Folder, "--producer", "tool", "--site", "test-site", "--cold" })
        {
            start.ArgumentList.Add(argument);
        }

        var clock = System.Diagnostics.Stopwatch.StartNew();
        using var process = System.Diagnostics.Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        var error = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
        await Task.WhenAll(output, error).WaitAsync(TimeSpan.FromSeconds(Lives * 2), TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);

        Assert.True(process.ExitCode == 0, await output + await error);
        Assert.Contains("made 1 attempts", await output);
        Assert.True(clock.Elapsed < TimeSpan.FromSeconds(Lives - 10), $"the output of the driver ended after {clock.Elapsed.TotalSeconds:0} s");
    }

    [Fact]
    public async Task For_the_variant_schema_the_tables_of_the_cell_replace_what_the_catalog_schema_held()
    {
        const string Server = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true;Connect Timeout=15";
        const string Database = "ExperimentsCatalogTest";
        try
        {
            await using var probe = new SqlConnection(Server);
            await probe.OpenAsync(TestContext.Current.CancellationToken);
        }
        catch (Exception e) when (e is SqlException or PlatformNotSupportedException or InvalidOperationException)
        {
            Assert.Skip($"SQL Server LocalDB is not available on this machine, so the database work of the variant schema was not tested: {e.Message.Split('\n')[0]}");
        }

        async Task<List<string>> QueryAsync(string connection, string sql)
        {
            await using var database = new SqlConnection(connection);
            await database.OpenAsync(TestContext.Current.CancellationToken);
            await using var command = new SqlCommand(sql, database);
            var rows = new List<string>();
            await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);
            while (await reader.ReadAsync(TestContext.Current.CancellationToken))
            {
                rows.Add(reader.GetString(0));
            }

            return rows;
        }

        const string Recreate = $"IF DB_ID('{Database}') IS NOT NULL BEGIN ALTER DATABASE [{Database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{Database}]; END";
        await QueryAsync(Server, Recreate + $"; CREATE DATABASE [{Database}]; SELECT 'made'");
        var catalog = Server + ";Database=" + Database;
        try
        {
            // What an earlier cell left: two tables of the catalog schema bound by a foreign key, a table of another
            // schema that points into it, and a table of another schema that the driver must leave alone.
            await QueryAsync(catalog, """
                EXEC('CREATE SCHEMA exp'); EXEC('CREATE SCHEMA other');
                CREATE TABLE exp.Parent (Id int NOT NULL PRIMARY KEY);
                CREATE TABLE exp.Child (Id int NOT NULL PRIMARY KEY, ParentId int NOT NULL REFERENCES exp.Parent (Id));
                CREATE TABLE other.Kept (Id int NOT NULL PRIMARY KEY, ParentId int NULL REFERENCES exp.Parent (Id));
                SELECT 'made';
                """);

            Input();
            await using var tool = await ToolAsync(catalogState: 2);
            run.Producer("tool", Settings(tool.Url, null, new JsonObject { ["catalogConnection"] = catalog }));
            var attempt = run.Cell("c0000000307", "tool", "unused\n", variant: "schema")[0];

            // For the tool a cell of the variant few-shot, tools, docs or caution is a cell of schema: the same request to the instance with the catalog.
            var tools = run.Cell("c0000000310", "tool", "unused\n", variant: "tools")[0];
            var examples = run.Cell("c0000000312", "tool", "unused\n", variant: "few-shot")[0];
            var docs = run.Cell("c0000000311", "tool", "unused\n", variant: "docs")[0];
            var caution = run.Cell("c0000000313", "tool", "unused\n", variant: "caution")[0];

            var (exit, output, error) = await run.MakeAsync("tool");

            Assert.True(exit == 0, output + error);
            var tables = await QueryAsync(catalog, "SELECT SCHEMA_NAME(schema_id) + '.' + name FROM sys.tables ORDER BY 1");
            Assert.Equal(["exp.Categories", "exp.Products", "other.Kept"], tables);
            Assert.Equal(["Products -> Categories"], await QueryAsync(catalog, "SELECT OBJECT_NAME(parent_object_id) + ' -> ' + OBJECT_NAME(referenced_object_id) FROM sys.foreign_keys"));

            var row = run.Row(attempt);
            Assert.Equal("ok", row["status"]);
            Assert.Contains("catalog Reached", row["note"]);
            Assert.Contains("\"database catalog: Reached\"", run.Reply(attempt));
            Assert.Contains("Schema = \"{{schema}}\"", run.Reply(attempt));
            Assert.Equal("12.5", File.ReadAllLines(Path.Combine(run.Folder, "timings.tsv"))[1].Split('\t')[5]);
            Assert.Contains("Schema = \\\"exp\\\"", tool.Requests[0].Body);

            Assert.Equal(run.Reply(attempt), run.Reply(examples));
            Assert.Equal(run.Reply(attempt), run.Reply(caution));
            var asSchema = run.Row(tools);
            Assert.Equal("ok", asSchema["status"]);
            Assert.Contains("catalog Reached", asSchema["note"]);
            Assert.Contains("\"database catalog: Reached\"", run.Reply(tools));
            Assert.Equal("ok", run.Row(docs)["status"]);
            Assert.Contains("\"database catalog: Reached\"", run.Reply(docs));
            Assert.Equal(20, tool.Requests.Count);
            Assert.All(tool.Requests, request => Assert.Equal(tool.Requests[0].Body, request.Body));
        }
        finally
        {
            SqlConnection.ClearAllPools();
            await QueryAsync(Server, Recreate + "; SELECT 'dropped'");
        }
    }

    [Fact]
    public async Task A_catalog_database_that_cannot_be_reached_stops_the_call_and_leaves_the_row_as_it_was()
    {
        Input();
        await using var tool = await ToolAsync(catalogState: 2);
        const string Unreachable = "Server=tcp:127.0.0.1,9;Database=ExperimentsCatalogTest;User ID=nobody;Password=nothing;Connect Timeout=2;TrustServerCertificate=true";
        run.Producer("tool", Settings(tool.Url, null, new JsonObject { ["catalogConnection"] = Unreachable }));
        var attempt = run.Cell("c0000000308", "tool", "unused\n", variant: "schema")[0];

        // A password is never in a producer file: such a connection string goes through an environment variable.
        var (exit, _, error) = await run.MakeAsync("tool");
        Assert.Equal(2, exit);
        Assert.Contains("holds a password", error);

        Environment.SetEnvironmentVariable("ATTEMPT_TESTS_CATALOG", Unreachable);
        run.Producer("tool", Settings(tool.Url, null, new JsonObject { ["catalogConnectionVariable"] = "ATTEMPT_TESTS_CATALOG" }));
        (exit, _, error) = await run.MakeAsync("tool");

        Assert.Equal(2, exit);
        Assert.Contains("catalog database", error);
        Assert.Empty(tool.Requests);
        Assert.Equal(string.Empty, run.Row(attempt)["status"]);
        Assert.Equal(string.Empty, run.Row(attempt)["startedUtc"]);
        Assert.Equal("kept-1", run.Row(attempt)["extra"]);
    }

    [Fact]
    public async Task A_dry_run_reads_the_input_of_every_cell_and_sends_nothing()
    {
        Input();
        await using var tool = await ToolAsync(catalogState: 0);
        run.Producer("tool", Settings(null, tool.Url));
        run.Cell("c0000000309", "tool", "unused\n", variant: "no-schema");

        var (exit, output, _) = await run.MakeAsync("tool", "--dry-run");
        Assert.Equal(0, exit);
        Assert.Contains("would make c0000000309-tool-1", output);

        // A file that input.json names and the folder lacks is found before anything is sent.
        File.Delete(Path.Combine(run.Root, "inputs", "set", "In", "files", "FindCheapProducts.sql"));
        (exit, _, var error) = await run.MakeAsync("tool", "--dry-run");
        Assert.Equal(2, exit);
        Assert.Contains("FindCheapProducts.sql", error);
        Assert.Empty(tool.Requests);
    }

    [Fact]
    public void A_script_is_split_into_batches_on_lines_that_hold_only_go()
    {
        var batches = Channels.CatalogDatabase.Batches("CREATE TABLE a (GoId int);\r\nGO\r\n  go  \nCREATE TABLE b (Id int)\nGO;\n-- gone\n");

        Assert.Equal(3, batches.Count);
        Assert.Equal("CREATE TABLE a (GoId int);", batches[0].Trim());
        Assert.Equal("CREATE TABLE b (Id int)", batches[1].Trim());
        Assert.Equal("-- gone", batches[2].Trim());
    }
}
