using System.Net;
using System.Text.Json;
using Model;
using ORMConvertorAPI.Data;

namespace Tests.Api;

/// <summary>
/// What the interface answers on the reading endpoints, over HTTP (decision 043). The facts
/// asserted here are the ones that live between the orchestration and the client and that no
/// in-process test can see: the path base, the media type, and the shape the values take on
/// the wire. <c>Combined/ApiContentContractTest</c> binds required units to samples inside the
/// process; this one asserts that the binding survives the trip out.
/// </summary>
[Collection(ApiCollection.Name)]
public class RestContractTest(ApiTestHost host)
{
    private readonly HttpClient client = host.CreateClient();

    public static TheoryData<string> ReadingEndpoints =>
    [
        "/required-content",
        "/required-content-advisor",
        "/samples",
        "/samples-advisor",
        "/examples",
        "/ldbc",
        "/fiben",
        "/sede",
    ];

    [Theory]
    [MemberData(nameof(ReadingEndpoints))]
    public async Task EveryReadingEndpointAnswersJsonUnderThePathBase(string path)
    {
        var response = await client.GetAsync(ApiTestHost.BasePath + path, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    /// <summary>
    /// The units the interface asks for reach the client unchanged. Both halves matter: the
    /// ids and content types are what the frontend keys its input boxes by, and the framework
    /// is named by <see cref="ORMEnum"/>, which decides which side of the conversion the boxes
    /// belong to. The framework arrives by number and, for the reader of the response, by the
    /// name of that number, directly after it.
    /// </summary>
    [Fact]
    public async Task RequiredContentCarriesTheUnitsTheServerDeclares()
    {
        using var wire = await ReadAsync("/required-content");

        var expected = RequiredContent.GetRequiredContent;
        Assert.Equal(expected.Count, wire.RootElement.GetArrayLength());

        foreach (var (definition, element) in expected.Zip(wire.RootElement.EnumerateArray()))
        {
            Assert.Equal((int)definition.OrmType, element.GetProperty("ormType").GetInt32());
            Assert.Equal(definition.OrmType.ToString(), element.GetProperty("ormName").GetString());
            Assert.Equal(["ormType", "ormName", "required"], element.EnumerateObject().Select(property => property.Name));

            var units = element.GetProperty("required").EnumerateArray().ToList();
            Assert.Equal(definition.Required.Count, units.Count);

            foreach (var (unit, serialized) in definition.Required.Zip(units))
            {
                Assert.Equal(unit.Id, serialized.GetProperty("id").GetInt32());
                Assert.Equal((int)unit.ContentType, serialized.GetProperty("contentType").GetInt32());
                Assert.Equal(unit.Description, serialized.GetProperty("description").GetString());
            }
        }
    }

    /// <summary>
    /// The Advisor's list names its frameworks the same way, and carries its two lists.
    /// </summary>
    [Fact]
    public async Task AdvisorRequiredContentNamesTheFrameworkBesideItsNumber()
    {
        using var wire = await ReadAsync("/required-content-advisor");

        var expected = RequiredContent.GetRequiredContentAdvisor;
        Assert.Equal(expected.Count, wire.RootElement.GetArrayLength());

        foreach (var (definition, element) in expected.Zip(wire.RootElement.EnumerateArray()))
        {
            Assert.Equal((int)definition.OrmType, element.GetProperty("ormType").GetInt32());
            Assert.Equal(definition.OrmType.ToString(), element.GetProperty("ormName").GetString());
            Assert.Equal(definition.Required.Select(unit => unit.Id), element.GetProperty("required").EnumerateArray().Select(unit => unit.GetProperty("id").GetInt32()));
            Assert.Equal(definition.Queries.Select(unit => unit.Id), element.GetProperty("queries").EnumerateArray().Select(unit => unit.GetProperty("id").GetInt32()));
        }
    }

    /// <summary>
    /// Enums travel as numbers. It is worth an assertion of its own because the change that
    /// would break it - registering a <c>JsonStringEnumConverter</c> - looks like a formatting
    /// preference and is a break of the contract, which the annotation of the release tag has to
    /// name (decision 098): every client that reads <c>contentType</c> or <c>ormType</c> as a
    /// number would stop.
    /// </summary>
    [Fact]
    public async Task EnumsAreNumbersOnTheWire()
    {
        using var wire = await ReadAsync("/required-content");

        var first = wire.RootElement[0];
        Assert.Equal(JsonValueKind.Number, first.GetProperty("ormType").ValueKind);
        Assert.Equal(JsonValueKind.Number, first.GetProperty("required")[0].GetProperty("contentType").ValueKind);
    }

    /// <summary>
    /// Samples arrive as an object keyed by the id of the unit they fill, not as an array -
    /// that is how the frontend looks a sample up for the box the user is standing in.
    /// </summary>
    [Fact]
    public async Task SamplesAreKeyedByTheUnitTheyFill()
    {
        using var wire = await ReadAsync("/samples");

        Assert.Equal(JsonValueKind.Object, wire.RootElement.ValueKind);

        var keys = wire.RootElement.EnumerateObject().Select(property => int.Parse(property.Name)).ToHashSet();
        Assert.Equal(Samples.GetSamples.Keys.ToHashSet(), keys);

        foreach (var unit in RequiredContent.GetRequiredContent.SelectMany(definition => definition.Required))
        {
            Assert.True(keys.Contains(unit.Id), $"The interface asks for unit {unit.Id} and /samples does not answer with it.");
            Assert.False(
                string.IsNullOrWhiteSpace(wire.RootElement.GetProperty(unit.Id.ToString()).GetString()),
                $"Sample {unit.Id} came over the wire empty.");
        }
    }

    /// <summary>
    /// The examples arrive as whole conversion inputs (decision 099), in the order the pages
    /// show them: the title the translation screen lists them by, the direction as numbers of
    /// the enum, and every unit with the name, content type and content the pages then send to
    /// /convert unchanged. <c>Combined/ExampleCatalogTest</c> asserts that each of them
    /// converts; this asserts that what converts is what the client receives.
    /// </summary>
    [Fact]
    public async Task ExamplesArriveAsWholeConversionInputs()
    {
        using var wire = await ReadAsync("/examples");

        Assert.Equal(JsonValueKind.Array, wire.RootElement.ValueKind);

        var expected = Examples.GetExamples;
        Assert.Equal(expected.Count, wire.RootElement.GetArrayLength());

        foreach (var (example, element) in expected.Zip(wire.RootElement.EnumerateArray()))
        {
            Assert.Equal(example.Key, element.GetProperty("key").GetString());
            Assert.Equal(example.Title, element.GetProperty("title").GetString());
            Assert.Equal((int)example.SourceOrm, element.GetProperty("sourceOrm").GetInt32());
            Assert.Equal((int)example.TargetOrm, element.GetProperty("targetOrm").GetInt32());

            var units = element.GetProperty("units").EnumerateArray().ToList();
            Assert.Equal(example.Units.Count, units.Count);

            foreach (var (unit, serialized) in example.Units.Zip(units))
            {
                Assert.Equal(unit.Name, serialized.GetProperty("name").GetString());
                Assert.Equal((int)unit.ContentType, serialized.GetProperty("contentType").GetInt32());
                Assert.Equal(unit.Content, serialized.GetProperty("content").GetString());
            }
        }
    }

    /// <summary>
    /// The LDBC catalog (decision 110) arrives whole: the source framework and the entity
    /// units the page sends to /convert, and every query with its workload and translation as
    /// numbers of their enums, its text, its example parameters and the targets that refuse it.
    /// <c>Combined/LdbcCatalogTest</c> holds what the catalog claims; this asserts that the
    /// client receives the catalog the claims are about.
    /// </summary>
    [Fact]
    public async Task TheLdbcCatalogArrivesWithEveryQuery()
    {
        using var wire = await ReadAsync("/ldbc");

        var expected = Ldbc.GetCatalog;
        Assert.Equal((int)expected.SourceOrm, wire.RootElement.GetProperty("sourceOrm").GetInt32());

        var entities = wire.RootElement.GetProperty("entities").EnumerateArray().ToList();
        Assert.Equal(expected.Entities.Count, entities.Count);
        foreach (var (unit, serialized) in expected.Entities.Zip(entities))
        {
            Assert.Equal(unit.Name, serialized.GetProperty("name").GetString());
            Assert.Equal((int)unit.ContentType, serialized.GetProperty("contentType").GetInt32());
            Assert.Equal(unit.Content, serialized.GetProperty("content").GetString());
        }

        var queries = wire.RootElement.GetProperty("queries").EnumerateArray().ToList();
        Assert.Equal(expected.Queries.Count, queries.Count);
        foreach (var (query, serialized) in expected.Queries.Zip(queries))
        {
            Assert.Equal(query.Key, serialized.GetProperty("key").GetString());
            Assert.Equal((int)query.Workload, serialized.GetProperty("workload").GetInt32());
            Assert.Equal((int)query.Translation, serialized.GetProperty("translation").GetInt32());
            Assert.Equal(query.Sql, serialized.GetProperty("sql").GetString());
            Assert.Equal(query.Parameters.Count, serialized.GetProperty("parameters").GetArrayLength());
            Assert.Equal(
                query.RefusedBy.Select(refusal => (int)refusal.Target),
                serialized.GetProperty("refusedBy").EnumerateArray().Select(refusal => refusal.GetProperty("target").GetInt32()));
            Assert.Equal(
                query.FallbackBy.Select(fallback => (int)fallback.Target),
                serialized.GetProperty("fallbackBy").EnumerateArray().Select(fallback => fallback.GetProperty("target").GetInt32()));

            // The binding to the judge (decision 117) is what the Java suite replays the
            // validation set by, so it arrives whole: kinds and derivations as numbers.
            var validation = serialized.GetProperty("validation");
            if (query.Validation is null)
            {
                Assert.Equal(JsonValueKind.Null, validation.ValueKind);
                continue;
            }

            Assert.Equal(query.Validation.Operation, validation.GetProperty("operation").GetString());
            Assert.Equal(query.Validation.Ordered, validation.GetProperty("ordered").GetBoolean());
            Assert.Equal(query.Validation.OrderingKey, validation.GetProperty("orderingKey").EnumerateArray().Select(key => key.GetString()!));
            Assert.Equal(
                query.Validation.Arguments.Select(argument => (argument.Parameter, argument.Field, (int)argument.Derivation, argument.Operand)),
                validation.GetProperty("arguments").EnumerateArray().Select(argument => (
                    argument.GetProperty("parameter").GetString()!,
                    argument.GetProperty("field").GetString()!,
                    argument.GetProperty("derivation").GetInt32(),
                    argument.GetProperty("operand").GetString())));
            Assert.Equal(
                query.Validation.Fields.Select(field => (field.Column, field.Field, (int)field.Kind, field.Separator, field.ElementSeparator)),
                validation.GetProperty("fields").EnumerateArray().Select(field => (
                    field.GetProperty("column").GetString()!,
                    field.GetProperty("field").GetString()!,
                    field.GetProperty("kind").GetInt32(),
                    field.GetProperty("separator").GetString(),
                    field.GetProperty("elementSeparator").GetString())));
        }
    }

    /// <summary>
    /// A path nobody mapped answers 404, and not the frontend's entry document: the static
    /// pipeline sits behind the endpoints, so a mistyped route has to fail as a route.
    /// </summary>
    [Fact]
    public async Task AnUnmappedPathIsNotFound()
    {
        var response = await client.GetAsync(ApiTestHost.BasePath + "/no-such-endpoint", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /// <summary>
    /// The path base answers with the frontend's entry document. This is a claim about the
    /// server's static pipeline - <c>UsePathBase</c>, <c>UseDefaultFiles</c> and
    /// <c>MapStaticAssets</c> - and not about the page: decision 032 leaves the frontend
    /// without automated tests and that does not change here.
    /// </summary>
    [Fact]
    public async Task ThePathBaseServesTheFrontendEntryDocument()
    {
        var response = await client.GetAsync(ApiTestHost.BasePath + "/", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
    }

    /// <summary>
    /// The FIBEN catalog (decision 149) arrives with what the Java suite's run compares rows by:
    /// the columns of every query and the ordering key of decision 170, beside the flag that is
    /// read off the key and stays on the wire for the page.
    /// </summary>
    [Fact]
    public async Task TheFibenCatalogArrivesWithTheKeyOfEveryQuery()
    {
        using var wire = await ReadAsync("/fiben");

        var expected = Fiben.GetCatalog;
        var queries = wire.RootElement.GetProperty("queries").EnumerateArray().ToList();
        Assert.Equal(expected.Queries.Count, queries.Count);

        foreach (var (query, serialized) in expected.Queries.Zip(queries))
        {
            Assert.Equal(query.Key, serialized.GetProperty("key").GetString());
            Assert.Equal(query.Columns, serialized.GetProperty("columns").EnumerateArray().Select(column => column.GetString()!));
            Assert.Equal(query.OrderingKey.Count > 0, serialized.GetProperty("ordered").GetBoolean());
            Assert.Equal(query.OrderingKey, serialized.GetProperty("orderingKey").EnumerateArray().Select(key => key.GetString()!));
        }
    }

    /// <summary>
    /// The SEDE catalog (decision 208) arrives the same way, with the parameters and the values
    /// the Java suite's run binds beside the columns and the ordering key.
    /// </summary>
    [Fact]
    public async Task TheSedeCatalogArrivesWithTheKeyAndTheParametersOfEveryQuery()
    {
        using var wire = await ReadAsync("/sede");

        var expected = Sede.GetCatalog;
        var queries = wire.RootElement.GetProperty("queries").EnumerateArray().ToList();
        Assert.Equal(expected.Queries.Count, queries.Count);

        foreach (var (query, serialized) in expected.Queries.Zip(queries))
        {
            Assert.Equal(query.Key, serialized.GetProperty("key").GetString());
            Assert.Equal(query.Columns, serialized.GetProperty("columns").EnumerateArray().Select(column => column.GetString()!));
            Assert.Equal(query.OrderingKey.Count > 0, serialized.GetProperty("ordered").GetBoolean());
            Assert.Equal(query.OrderingKey, serialized.GetProperty("orderingKey").EnumerateArray().Select(key => key.GetString()!));
            Assert.Equal(
                query.Parameters.Select(parameter => $"{parameter.Name} {parameter.SqlType} {parameter.Value}"),
                serialized.GetProperty("parameters").EnumerateArray().Select(parameter => $"{parameter.GetProperty("name").GetString()} {parameter.GetProperty("sqlType").GetString()} {parameter.GetProperty("value").GetString()}"));
        }
    }

    private async Task<JsonDocument> ReadAsync(string path) =>
        JsonDocument.Parse(await client.GetStringAsync(ApiTestHost.BasePath + path, TestContext.Current.CancellationToken));
}
