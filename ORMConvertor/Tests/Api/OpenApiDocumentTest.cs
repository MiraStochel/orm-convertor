using System.Net;
using System.Text.Json;
using Model;
using OrmConvertor;

namespace Tests.Api;

/// <summary>
/// The OpenAPI document as decision 041 argued for it, under decision 098: the REST contract is
/// one of the public surfaces whose changes the annotation of a release names, so the
/// description of that contract has to be readable wherever the tool runs - not only on a
/// development machine.
/// <para>
/// The committed <c>ORMConvertorAPI/openapi.json</c> is deliberately not compared against:
/// <c>architecture.md</c> §6.5 makes it a derived reading artifact whose authority is the
/// running document, and a test over it would grade the shape of generated schemas instead of
/// the behaviour of the interface (decision 043).
/// </para>
/// </summary>
[Collection(ApiCollection.Name)]
public class OpenApiDocumentTest(ApiTestHost host)
{
    private const string DocumentPath = ApiTestHost.BasePath + "/openapi/v1.json";

    /// <summary>
    /// The published set of routes. Written out rather than read back from the endpoint table
    /// on purpose: the document is generated from what the application maps, so comparing the
    /// two would be a tautology. Against a written list, adding, renaming or dropping a route
    /// has to be an edit here as well - which is what makes it the visible, deliberate change
    /// the annotation of the next release names (decision 098).
    /// </summary>
    private static readonly string[] MappedPaths =
    [
        "/required-content",
        "/required-content-advisor",
        "/convert",
        "/samples",
        "/samples-advisor",
        "/examples",
        "/ldbc",
        "/fiben",
        "/sede",
        "/advisor-test",
        "/advisor/run",
        "/archive",
    ];

    private readonly HttpClient client = host.CreateClient();

    /// <summary>
    /// Production is the environment the deployment assumes, and the document answers there.
    /// This is the whole point of taking <c>MapOpenApi()</c> out of <c>IsDevelopment()</c>: a
    /// contract nobody can read where the tool actually runs does not protect anything.
    /// </summary>
    [Fact]
    public async Task TheDocumentIsServedOutsideDevelopment()
    {
        var response = await client.GetAsync(DocumentPath, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    /// <summary>
    /// The document names the version the build produced, not one of its own - the same number
    /// the run record reports (S6, decisions 034 and 098).
    /// </summary>
    [Fact]
    public async Task TheDocumentCarriesTheVersionOfTheBuild()
    {
        using var document = await ReadDocumentAsync();

        var info = document.RootElement.GetProperty("info");
        Assert.Equal("ORMConvertor", info.GetProperty("title").GetString());
        Assert.Equal(ToolRelease.Version, info.GetProperty("version").GetString());
    }

    /// <summary>
    /// The document describes exactly the published set of routes - no more, because an
    /// endpoint excluded from the description would be a route no client can discover, and no
    /// fewer, because a route that quietly disappeared would break every client that used it.
    /// </summary>
    [Fact]
    public async Task TheDocumentDescribesEveryMappedRoute()
    {
        using var document = await ReadDocumentAsync();

        var described = document.RootElement.GetProperty("paths")
            .EnumerateObject()
            .Select(path => path.Name)
            .ToHashSet();

        Assert.Equal(MappedPaths.ToHashSet(), described);
    }

    /// <summary>
    /// Every operation says what it does: a summary for the list, a description of what is
    /// sent and what comes back, and a group. A route mapped without them would be a line of
    /// the document with a path and nothing to read, which is what the document was before
    /// the operations were described.
    /// </summary>
    [Fact]
    public async Task EveryOperationSaysWhatItDoes()
    {
        using var document = await ReadDocumentAsync();

        var groups = document.RootElement.GetProperty("tags")
            .EnumerateArray()
            .ToDictionary(tag => tag.GetProperty("name").GetString()!, tag => tag.GetProperty("description").GetString());
        Assert.All(groups.Values, description => Assert.False(string.IsNullOrWhiteSpace(description)));

        foreach (var path in document.RootElement.GetProperty("paths").EnumerateObject())
        {
            foreach (var operation in path.Value.EnumerateObject())
            {
                var name = $"{operation.Name.ToUpperInvariant()} {path.Name}";

                Assert.True(
                    operation.Value.TryGetProperty("summary", out var summary) && !string.IsNullOrWhiteSpace(summary.GetString()),
                    $"{name} has no summary.");
                Assert.True(
                    operation.Value.TryGetProperty("description", out var description) && !string.IsNullOrWhiteSpace(description.GetString()),
                    $"{name} has no description.");
                Assert.True(
                    operation.Value.TryGetProperty("operationId", out var id) && !string.IsNullOrWhiteSpace(id.GetString()),
                    $"{name} has no operation id.");

                var tags = operation.Value.GetProperty("tags").EnumerateArray().Select(tag => tag.GetString()!).ToList();
                Assert.True(
                    tags.Count == 1 && groups.ContainsKey(tags[0]),
                    $"{name} stands in '{string.Join(", ", tags)}', which is not one group the document describes.");
            }
        }
    }

    /// <summary>
    /// Enums travel as numbers (<c>RestContractTest.EnumsAreNumbersOnTheWire</c>), so the
    /// document is where a reader learns which number is which: the schema of every enum
    /// lists its values and names each of them. Asserted on the two enums every request
    /// carries, against the enums themselves, and on every other one by its shape - no
    /// schema of the document is a bare integer.
    /// </summary>
    [Fact]
    public async Task EveryEnumListsItsValuesWithTheirNames()
    {
        using var document = await ReadDocumentAsync();
        var schemas = document.RootElement.GetProperty("components").GetProperty("schemas");

        AssertLegend(schemas.GetProperty(nameof(ORMEnum)), Enum.GetValues<ORMEnum>().Select(value => ((int)value, value.ToString())));
        AssertLegend(
            schemas.GetProperty(nameof(ConversionContentType)),
            Enum.GetValues<ConversionContentType>().Select(value => ((int)value, value.ToString())));

        foreach (var schema in schemas.EnumerateObject())
        {
            if (schema.Value.TryGetProperty("type", out var type) && type.ValueKind == JsonValueKind.String && type.GetString() == "integer")
            {
                Assert.True(
                    schema.Value.TryGetProperty("enum", out var values) && values.GetArrayLength() > 0,
                    $"The schema {schema.Name} is a number with no list of its values.");
                Assert.Contains("Values: ", schema.Value.GetProperty("description").GetString());
            }
        }

        static void AssertLegend(JsonElement schema, IEnumerable<(int Number, string Name)> members)
        {
            var expected = members.ToList();

            Assert.Equal(expected.Select(member => member.Number), schema.GetProperty("enum").EnumerateArray().Select(value => value.GetInt32()));

            var description = schema.GetProperty("description").GetString()!;
            Assert.All(expected, member => Assert.Contains($"{member.Number} = {member.Name}", description));
        }
    }

    /// <summary>
    /// The schemas are described by the XML documentation comments of their types, which the
    /// source generator of the OpenAPI package carries into the document. Two things can
    /// silently stop that and both leave a document that is valid and says nothing: the
    /// registration in <c>Program</c> written so that the generator does not intercept it,
    /// and a referenced project that no longer writes its documentation file. One schema of
    /// the interface's own project and one of <c>Model</c> hold the two.
    /// </summary>
    [Fact]
    public async Task TheSchemasCarryTheDocumentationComments()
    {
        using var document = await ReadDocumentAsync();
        var schemas = document.RootElement.GetProperty("components").GetProperty("schemas");

        var definition = schemas.GetProperty("RequiredContentDefinition");
        Assert.False(string.IsNullOrWhiteSpace(definition.GetProperty("description").GetString()));
        Assert.All(
            definition.GetProperty("properties").EnumerateObject(),
            property => Assert.False(
                string.IsNullOrWhiteSpace(property.Value.GetProperty("description").GetString()),
                $"RequiredContentDefinition.{property.Name} has no description."));

        var unit = schemas.GetProperty("ConversionSource");
        Assert.False(string.IsNullOrWhiteSpace(unit.GetProperty("description").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(unit.GetProperty("properties").GetProperty("content").GetProperty("description").GetString()));

        // A comment arrives with the line breaks and the indentation of its source file;
        // the document carries it as running text.
        Assert.DoesNotContain("\r", definition.GetProperty("properties").GetProperty("ormType").GetProperty("description").GetString());
    }

    /// <summary>
    /// The server the document names carries the path base, so a client generated from it asks
    /// under <c>/orm</c> rather than at the root.
    /// </summary>
    [Fact]
    public async Task TheDocumentNamesTheServerUnderThePathBase()
    {
        using var document = await ReadDocumentAsync();

        var servers = document.RootElement.GetProperty("servers").EnumerateArray().ToList();
        Assert.NotEmpty(servers);
        Assert.All(servers, server =>
            Assert.EndsWith(ApiTestHost.BasePath, server.GetProperty("url").GetString()!, StringComparison.Ordinal));
    }

    /// <summary>
    /// Swagger UI is the development convenience the document is not: it answers in
    /// Development and is absent in Production (§6.5). Both halves are asserted, because a UI
    /// that quietly appeared in Production would put a second, interactive surface in front of
    /// endpoints the deployment assumes nobody browses to.
    /// </summary>
    [Fact]
    public async Task SwaggerUiIsDevelopmentOnly()
    {
        var inProduction = await client.GetAsync(ApiTestHost.BasePath + "/swagger/index.html", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, inProduction.StatusCode);

        using var development = new DevelopmentApiTestHost();
        var developmentClient = development.CreateClient();

        var inDevelopment = await developmentClient.GetAsync(ApiTestHost.BasePath + "/swagger/index.html", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, inDevelopment.StatusCode);

        var documentInDevelopment = await developmentClient.GetAsync(DocumentPath, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, documentInDevelopment.StatusCode);
    }

    private async Task<JsonDocument> ReadDocumentAsync() =>
        JsonDocument.Parse(await client.GetStringAsync(DocumentPath, TestContext.Current.CancellationToken));
}
