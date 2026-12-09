using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using OrmConvertor;

namespace ORMConvertorAPI;

/// <summary>
/// What the OpenAPI document says beyond the shapes the framework reads off the endpoints:
/// the text about the interface as a whole, the groups the operations stand in, and for
/// every enum the legend of its values. The descriptions of the schemas and of their
/// properties are not here - they are the XML documentation comments of the types, which
/// the source generator of Microsoft.AspNetCore.OpenApi puts into the document - and the
/// summary and description of an operation stand beside its route in <see cref="Endpoints"/>.
/// </summary>
public static partial class OpenApiDescription
{
    /// <summary>The translation itself and the download of its output.</summary>
    public const string Conversion = "Conversion";

    /// <summary>What a framework reads, the samples and the examples.</summary>
    public const string Inputs = "Inputs and examples";

    /// <summary>The query sets behind the catalog pages.</summary>
    public const string Catalogs = "Query catalogs";

    /// <summary>The Advisor, outside the guarantees.</summary>
    public const string Advisor = "Advisor";

    /// <summary>The groups in the order the document lists them, each with its sentence.</summary>
    private static readonly (string Name, string Description)[] Tags =
    [
        (Conversion, "The translation itself and the download of its output."),
        (Inputs, "Which units each framework reads, a sample for every unit, and examples as whole inputs."),
        (Catalogs, "The query sets the tool is verified over, each as entity units and queries ready for `/convert`."),
        (Advisor, "The recommendation of a framework from measured cost. It is outside the guarantees of the tool."),
    ];

    private const string About =
        "The REST interface of ORMConvertor, a tool that translates entities, mappings and queries " +
        "between Dapper, NHibernate, EF Core, Hibernate, EclipseLink and MyBatis.\n\n" +
        "Paths are relative to the path base `/orm`. " +
        "Enums travel as numbers, in requests and in responses; the schema of every enum lists its values with their names, " +
        "and `GET /required-content` names every framework beside its number. " +
        "A request the tool refuses answers `400` with RFC 9457 problem details whose `detail` says what to change; " +
        "a body that is not JSON of the request's shape gets an empty `400` from the framework.";

    private const string Refusal =
        "The answer to a request the tool refuses, as RFC 9457 problem details: " +
        "`detail` says what the client has to change and `status` repeats the HTTP status.";

    private const string RefusalDetail =
        "The sentence that says why the request was refused and what to change in it.";

    public static void Configure(OpenApiOptions options)
    {
        options.AddDocumentTransformer((document, _, _) =>
        {
            // Without this the document would state a version of its own, which is exactly
            // the second place decision 034 exists to prevent. The number comes from the
            // assembly, so the contract cannot claim a version the build did not produce.
            document.Info.Title = "ORMConvertor";
            document.Info.Version = ToolRelease.Version;
            document.Info.Description = About;

            // The groups in the order written above rather than in the order the routes
            // happen to be mapped in; a tag no entry names keeps its place after them.
            var written = document.Tags ?? new HashSet<OpenApiTag>();
            var ordered = new HashSet<OpenApiTag>();
            foreach (var (name, description) in Tags)
            {
                var tag = written.FirstOrDefault(candidate => candidate.Name == name) ?? new OpenApiTag { Name = name };
                tag.Description = description;
                ordered.Add(tag);
            }

            foreach (var tag in written)
            {
                ordered.Add(tag);
            }

            document.Tags = ordered;

            foreach (var schema in document.Components?.Schemas?.Values ?? [])
            {
                TidyDescriptions(schema);
            }

            return Task.CompletedTask;
        });

        options.AddSchemaTransformer((schema, context, _) =>
        {
            // The one schema of the contract that is the framework's type and has no
            // documentation comment of ours to take a description from.
            if (context.JsonTypeInfo.Type == typeof(ProblemDetails) && context.JsonPropertyInfo is null)
            {
                schema.Description = Refusal;
                if (schema.Properties?.TryGetValue("detail", out var detail) == true)
                {
                    detail.Description = RefusalDetail;
                }
            }

            // A property the server computes - a getter with no setter - is typed as
            // nullable whatever its annotation says, because the generator reads the
            // nullability of the setter. Where the getter cannot return null the schema
            // says so.
            if (context.JsonPropertyInfo is { Set: null, IsGetNullable: false } && schema.Type is { } stated)
            {
                schema.Type = stated & ~JsonSchemaType.Null;
            }

            // An enum is a number on the wire and the generated schema says no more than
            // that, so a reader of the document could not tell 10 from 20. The legend is
            // read off the enum itself, which keeps it true to the build. The schema of an
            // enum is reached once per property that carries it, hence the check that the
            // legend is not there yet.
            var type = Nullable.GetUnderlyingType(context.JsonTypeInfo.Type) ?? context.JsonTypeInfo.Type;
            if (type.IsEnum && schema.Enum is not { Count: > 0 })
            {
                var members = Enum.GetValues(type).Cast<object>()
                    .Select(value => (Number: Convert.ToInt64(value), Name: value.ToString()!))
                    .ToList();

                schema.Enum = [.. members.Select(member => (JsonNode)JsonValue.Create(member.Number))];

                var legend = "Values: " + string.Join(", ", members.Select(member => $"{member.Number} = {member.Name}")) + ".";
                schema.Description = string.IsNullOrEmpty(schema.Description) ? legend : $"{schema.Description}\n\n{legend}";
            }

            return Task.CompletedTask;
        });
    }

    /// <summary>
    /// Tidies every description of a schema of the document: its own, those of its
    /// properties and of what they are made of. A property that refers to another schema
    /// keeps its description on the reference, which no schema transformer sees, so this
    /// runs over the finished document; the schema referred to is visited as a schema of
    /// its own and is not followed from here.
    /// </summary>
    private static void TidyDescriptions(IOpenApiSchema schema)
    {
        if (schema is OpenApiSchemaReference reference)
        {
            if (reference.Reference.Description is { } stated)
            {
                reference.Reference.Description = Tidy(stated);
            }

            return;
        }

        schema.Description = Tidy(schema.Description);

        IEnumerable<IOpenApiSchema?> parts =
        [
            .. schema.Properties?.Values ?? [],
            .. schema.OneOf ?? [],
            .. schema.AnyOf ?? [],
            .. schema.AllOf ?? [],
            schema.Items,
            schema.AdditionalProperties,
        ];

        foreach (var part in parts)
        {
            if (part is not null)
            {
                TidyDescriptions(part);
            }
        }
    }

    /// <summary>
    /// A documentation comment as one line per paragraph: the comment arrives with the line
    /// breaks and the indentation of the source file, which mean nothing to the reader of
    /// the document.
    /// </summary>
    private static string? Tidy(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return description;
        }

        var paragraphs = ParagraphBreak().Split(description.Trim())
            .Select(paragraph => Whitespace().Replace(paragraph, " ").Trim())
            .Where(paragraph => paragraph.Length > 0);

        return string.Join("\n\n", paragraphs);
    }

    [GeneratedRegex(@"\r?\n[ \t]*\r?\n")]
    private static partial Regex ParagraphBreak();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
