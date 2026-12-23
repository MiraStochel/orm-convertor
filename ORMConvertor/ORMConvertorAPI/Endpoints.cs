using System.IO.Compression;
using AbstractWrappers;
using DatabaseCatalog;
using OrmConvertor;
using ORMConvertorAPI.Data;
using ORMConvertorAPI.Dtos;
using ORMConvertorAPI.Dtos.Advisor;
using ORMConvertorAPI.Services;

namespace ORMConvertorAPI;

public static class Endpoints
{
    public static void Map(WebApplication app)
    {
        var group = app.MapGroup("");

        group.MapGet("/required-content", () => RequiredContent.GetRequiredContent)
            .WithName("RequiredContent")
            .WithTags(OpenApiDescription.Inputs)
            .WithSummary("The frameworks and the input units each one reads")
            .WithDescription(
                "Lists the frameworks the tool reads, each with the number of its enum value (`ormType`), its name (`ormName`) " +
                "and the units an input in it is made of: one unit per language the framework reads. " +
                "It is the legend of the other calls: `ormType` is what `POST /convert` takes as `sourceOrm` and `targetOrm`, " +
                "`contentType` is what a source of `POST /convert` declares, and `id` is the key of the unit's sample in `GET /samples`.")
            .Produces<List<RequiredContentDefinition>>(StatusCodes.Status200OK);

        group.MapGet("/required-content-advisor", () => RequiredContent.GetRequiredContentAdvisor)
            .WithName("RequiredContentAdvisor")
            .WithTags(OpenApiDescription.Advisor)
            .WithSummary("The frameworks and the units the Advisor screen collects")
            .WithDescription(
                "The list of `GET /required-content` for the Advisor: for every framework the screen offers as a source, " +
                "the units every query shares (`required`) and the query templates (`queries`). " +
                "The `id` of a unit is the key of its sample in `GET /samples-advisor`.")
            .Produces<List<AdvisorRequiredContentDefinition>>(StatusCodes.Status200OK);

        group.MapPost("/convert", ConvertHandler)
            .WithName("Convert")
            .WithTags(OpenApiDescription.Conversion)
            .WithSummary("Translate an input from one framework into another")
            .WithDescription(
                "Reads the units of the request as the source framework, completes the mapping from the database catalog " +
                "where the instance has one configured, and generates the artifacts of the target framework. " +
                "The answer carries the artifacts (`sources`), the diagnostic records of what did not travel as the source stated it (`records`), " +
                "one row per mapping fact with its origin and outcome (`facts`), and the record of the run: its identifier, " +
                "the versions of the tool and of both frameworks, the dialects, the state of the catalog and the limits of the instance. " +
                "A conversion that translated a part of the input, or none of it, answers `200` all the same and says so in the records. " +
                "`400` is for a request that cannot be acted on: an unknown framework, a missing `sources` list, a unit that is `null`.")
            .Produces<ConvertResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/samples", () => Samples.GetSamples)
            .WithName("Samples")
            .WithTags(OpenApiDescription.Inputs)
            .WithSummary("A sample for every input unit")
            .WithDescription(
                "An object keyed by the `id` of a unit of `GET /required-content`; the value is a sample of that unit's content. " +
                "The samples of the units of one framework are together one input `POST /convert` accepts.")
            .Produces<Dictionary<int, string>>(StatusCodes.Status200OK);

        group.MapGet("/samples-advisor", () => SamplesAdvisor.GetSamples)
            .WithName("SamplesAdvisor")
            .WithTags(OpenApiDescription.Advisor)
            .WithSummary("A sample for every unit of the Advisor screen")
            .WithDescription(
                "An object keyed by the `id` of a unit of `GET /required-content-advisor`; the value is a sample of that unit's content.")
            .Produces<Dictionary<int, string>>(StatusCodes.Status200OK);

        // Whole conversion inputs for the explanatory page (decision 099): the direction and
        // the named units, which the page sends to /convert unchanged.
        group.MapGet("/examples", () => Examples.GetExamples)
            .WithName("Examples")
            .WithTags(OpenApiDescription.Inputs)
            .WithSummary("Examples as whole conversion inputs")
            .WithDescription(
                "Every example states its direction and its units. " +
                "Sent to `POST /convert` unchanged, as `sourceOrm`, `targetOrm` and `sources`, an example is a complete request.")
            .Produces<List<ExampleDefinition>>(StatusCodes.Status200OK);

        // The LDBC query catalog for its page (decision 110): the entity units over the LDBC
        // tables and the 41 read queries with how much of each the tool translates.
        group.MapGet("/ldbc", () => Ldbc.GetCatalog)
            .WithName("Ldbc")
            .WithTags(OpenApiDescription.Catalogs)
            .WithSummary("The read queries of the LDBC Social Network Benchmark")
            .WithDescription(
                "The entity units over the LDBC tables and every read query of the specification: its T-SQL text, " +
                "its parameters with example values, how much of it the tool translates, the targets that refuse it " +
                "or write it in native SQL, and for a query of the Interactive workload its binding to the validation set. " +
                "A query is converted by sending the entity units and its text as one more unit of content type `SqlQuery` to `POST /convert`.")
            .Produces<LdbcCatalogDefinition>(StatusCodes.Status200OK);

        // The FIBEN query catalog for its page and for the on-demand run of the Java suite
        // (decision 149): the entity units over the FIBEN tables and the 237 queries with
        // their questions, each naming the units it reads.
        group.MapGet("/fiben", () => Fiben.GetCatalog)
            .WithName("Fiben")
            .WithTags(OpenApiDescription.Catalogs)
            .WithSummary("The queries of the FIBEN benchmark")
            .WithDescription(
                "The entity units over the FIBEN tables and every query of the benchmark: the questions it answers, " +
                "the tables it reads, its columns and ordering key, its T-SQL text, the benchmark's own text " +
                "and how much of it the tool translates. " +
                "A query is converted by sending the entity units of its `tables` and its text as one more unit of content type `SqlQuery` to `POST /convert`.")
            .Produces<FibenCatalogDefinition>(StatusCodes.Status200OK);

        // The SEDE query catalog for its page and for the on-demand run of the Java suite
        // (decision 208): the entity units over the SEDE tables and the human-reviewed queries
        // with their titles, parameters and values, each naming the units it reads.
        group.MapGet("/sede", () => Sede.GetCatalog)
            .WithName("Sede")
            .WithTags(OpenApiDescription.Catalogs)
            .WithSummary("The human-reviewed queries of the Stack Exchange Data Explorer set")
            .WithDescription(
                "The entity units over the SEDE tables and every human-reviewed query of the set: its title and description, " +
                "its author's licence and address, its parameters with the values a run binds, the tables it reads, " +
                "its columns and ordering key, its T-SQL text, the author's text and how much of it the tool translates. " +
                "A query is converted by sending the entity units of its `tables` and its text as one more unit of content type `SqlQuery` to `POST /convert`.")
            .Produces<SedeCatalogDefinition>(StatusCodes.Status200OK);

        group.MapPost("/advisor-test", AdvisorTestHandler)
            .WithName("AdvisorTest")
            .WithTags(OpenApiDescription.Advisor)
            .WithSummary("Solve the selection model over given measurements")
            .WithDescription(
                "Runs the ILP solver alone over the costs, the memory and the weights of the request; nothing is translated and nothing is measured. " +
                "The solver is a native library built only in the Docker image; an instance without it answers `400`.")
            .Produces<AdvisorSolveResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapPost("/advisor/run", AdvisorRunHandler)
            .WithName("AdvisorRun")
            .WithTags(OpenApiDescription.Advisor)
            .WithSummary("Measure a workload and recommend frameworks for it")
            .WithDescription(
                "Translates every query of the workload into the candidate frameworks, compiles and runs the translations " +
                "against the Advisor database, and solves the ILP model for the frameworks to use and the framework of every query, " +
                "under the memory budget and the number of frameworks the request allows. " +
                "The answer carries the selection, the assignment, the measurement of every query in every candidate, " +
                "the translations that were measured and the iteration policy. " +
                "The Advisor is outside the guarantees of the tool: it measures Dapper and EF Core only, it compiles and runs the code " +
                "it is sent inside the instance, and it needs the Advisor database and the native solver library of the Docker image.")
            .Produces<AdvisorRunResult>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapPost("/archive", ArchiveHandler)
            .WithName("Archive")
            .WithTags(OpenApiDescription.Conversion)
            .WithSummary("Pack named files into a ZIP archive")
            .WithDescription(
                "Packs the files of the request into one ZIP archive, each under the name the client gave it, and translates nothing; " +
                "it serves the download of a whole conversion output. " +
                "A name that is not a relative path - an absolute one, one with a `..` segment, one with a character a file name cannot carry - " +
                "refuses the request with `400`, which names the entry.")
            .Produces(StatusCodes.Status200OK, contentType: "application/zip")
            .ProducesProblem(StatusCodes.Status400BadRequest);
    }

    /// <summary>
    /// The one shape a failing endpoint answers with: <c>ProblemDetails</c> per RFC 9457,
    /// which is what every endpoint's <c>.ProducesProblem(400)</c> has described all along
    /// (decision 044). The message travels in <c>detail</c>; it is the same text the handlers
    /// used to return as a bare string, so threat 4 of the threat model - a server or instance
    /// name can appear in it - is unchanged and this is not its fix. The credentials of the
    /// instance do not: the message is text the tool did not compose, so it leaves through
    /// the redaction (decision 160). The refusal is logged with the exception (decision 197),
    /// through the same redaction, so that a defect of the tool behind a 400 leaves a trace
    /// on the instance and not only in the client's window.
    /// </summary>
    private static IResult Failure(Exception e, CredentialRedaction redaction, ILogger log, string endpoint)
    {
        log.LogWarning(e, "{Endpoint} refused a request: {Message}", endpoint, e.Message);
        return Results.Problem(detail: redaction.Redact(e.Message), statusCode: StatusCodes.Status400BadRequest);
    }

    /// <summary>
    /// A request refused for what it is, before any work is done on it: the sentence is the
    /// tool's own and names what the client has to change (decision 197).
    /// </summary>
    private static IResult Refused(string reason, ILogger log, string endpoint)
    {
        log.LogWarning("{Endpoint} refused a request: {Reason}", endpoint, reason);
        return Results.Problem(detail: reason, statusCode: StatusCodes.Status400BadRequest);
    }

    private static readonly char[] CharactersNoFileNameMay =
        ['<', '>', ':', '"', '|', '?', '*', .. Enumerable.Range(0, 32).Select(code => (char)code)];

    /// <summary>
    /// Why a client-named entry may not go into the archive, or null where it may (decision
    /// 199): an entry is a relative path under the directory the archive is unpacked into,
    /// so it has a name, starts with no separator, leaves no directory by <c>..</c> and
    /// carries no character a file name cannot. The only client the tool knows, the
    /// frontend, names entries after the artifacts; anything else is a client's mistake and
    /// is told as one, by name, rather than silently rewritten into a path the client did
    /// not ask for.
    /// </summary>
    private static string? EntryNameRefusal(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "A file of the archive has no name; every entry is named by the client (decision 199).";
        }

        if (name[0] is '/' or '\\')
        {
            return $"The file name '{name}' is an absolute path; an entry of the archive is a path relative to the directory it is unpacked into (decision 199).";
        }

        if (name.Split('/', '\\').Any(segment => segment == ".."))
        {
            return $"The file name '{name}' leaves the directory the archive is unpacked into ('..'), which an entry may not (decision 199).";
        }

        if (name.IndexOfAny(CharactersNoFileNameMay) >= 0)
        {
            return $"The file name '{name}' carries a character no file name may ('<', '>', ':', '\"', '|', '?', '*' or a control character; decision 199).";
        }

        return null;
    }

    // Packs client-named files into a ZIP for the complete-output download of S7
    // (decision 033); translates nothing.
    private static IResult ArchiveHandler(ArchiveRequest req, CredentialRedaction redaction, ILoggerFactory loggers)
    {
        var log = loggers.CreateLogger("ORMConvertorAPI.Archive");

        try
        {
            if (req.Files is null)
            {
                return Refused("The request carries no 'files' list.", log, "/archive");
            }

            for (var i = 0; i < req.Files.Count; i++)
            {
                if (req.Files[i] is null)
                {
                    return Refused($"File {i + 1} of the archive is null; a file has a name and a content.", log, "/archive");
                }

                if (EntryNameRefusal(req.Files[i].Name) is { } refusal)
                {
                    return Refused(refusal, log, "/archive");
                }
            }

            using var buffer = new MemoryStream();
            using (var archive = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var file in req.Files)
                {
                    var entry = archive.CreateEntry(file.Name);
                    using var writer = new StreamWriter(entry.Open());
                    writer.Write(file.Content);
                }
            }
            return Results.File(buffer.ToArray(), "application/zip", "conversion.zip");
        }
        catch (Exception e)
        {
            return Failure(e, redaction, log, "/archive");
        }
    }

    private static IResult ConvertHandler(
        ConvertRequest req, IConfiguration configuration, ParseLimits limits, CredentialRedaction redaction, ILoggerFactory loggers)
    {
        var log = loggers.CreateLogger("ORMConvertorAPI.Convert");

        try
        {
            // What the request has to be before any of it is read: a list of units, none of
            // them absent. A unit with blank content is an ordinary input the orchestration
            // leaves out (decision 081); a missing unit is a request nobody can act on.
            if (req.Sources is null)
            {
                return Refused("The request carries no 'sources' list.", log, "/convert");
            }

            var missing = req.Sources.IndexOf(null!);
            if (missing >= 0)
            {
                return Refused($"Source unit {missing + 1} is null; a unit declares a content type and a content.", log, "/convert");
            }

            // The optional input of decision 015: with it the completion phase fills the
            // intermediate representation from the catalog, without it the translation
            // proceeds on conventions and the records say so.
            var catalogConnectionString = configuration.GetConnectionString("CatalogDatabase");

            // The limits come from the container, not from req: an operator's fact, not the
            // sender's (decision 092).
            var converted = ConversionHandler.Convert(
                req.SourceOrm, req.TargetOrm, req.Sources, catalogConnectionString, req.DeclaredSourceDialect, limits, req.WholeFiles);

            // A defect of the tool met during the run is a Failure record for the caller and
            // an exception for whoever runs the instance (decision 197): the record says what
            // was not translated, the log says why, with the stack, through the redaction.
            foreach (var defect in converted.Defects)
            {
                log.LogError(
                    defect.Exception,
                    "Translation defect in run {RunId} ({Source} -> {Target}): unit {Unit}, entity {Entity}, query {Query}",
                    converted.RunId, converted.SourceFramework, converted.TargetFramework, defect.Unit, defect.Entity, defect.Query);
            }

            return Results.Ok(new ConvertResponse(
                converted.RunId,
                converted.ToolVersion,
                converted.SourceFramework,
                converted.SourceFrameworkVersion,
                converted.TargetFramework,
                converted.TargetFrameworkVersion,
                converted.TargetDatabaseDialect,
                converted.Sources,
                converted.Records,
                converted.Facts,
                converted.CatalogState,
                converted.CatalogReadTime?.TotalMilliseconds,
                converted.DeclaredSourceDialect,
                converted.MaxNestingDepth,
                converted.MaxQueryTextLength));
        }
        catch (Exception e)
        {
            return Failure(e, redaction, log, "/convert");
        }
    }

    private static IResult AdvisorTestHandler(AdvisorSolveRequest req, CredentialRedaction redaction, ILoggerFactory loggers)
    {
        try
        {
            int[] selected = new int[req.F];
            int[] assignment = new int[req.Q];
            int status = Advisor.Advisor.Solve(
                req.Memory, req.Cost, req.Z, req.MEM, req.N, req.Q, req.F,
                out int objective, selected, assignment
            );
            var response = new AdvisorSolveResponse(
                status, objective, (int[])selected.Clone(), (int[])assignment.Clone()
            );
            return Results.Ok(response);
        }
        catch (Exception e)
        {
            return Failure(e, redaction, loggers.CreateLogger("ORMConvertorAPI.Advisor"), "/advisor-test");
        }
    }

    private static async Task<IResult> AdvisorRunHandler(
        AdvisorRunRequest req,
        IAdvisorRunCoordinator coordinator,
        CredentialRedaction redaction,
        ILoggerFactory loggers,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await coordinator.RunAsync(req, cancellationToken);
            return Results.Ok(result);
        }
        catch (Exception e)
        {
            return Failure(e, redaction, loggers.CreateLogger("ORMConvertorAPI.Advisor"), "/advisor/run");
        }
    }
}
