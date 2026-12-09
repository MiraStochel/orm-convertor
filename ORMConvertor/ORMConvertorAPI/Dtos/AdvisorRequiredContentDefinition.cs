using System.Text.Json.Serialization;
using Model;

namespace ORMConvertorAPI.Dtos;

/// <summary>
/// What the Advisor screen collects for one source framework: the units the conversion of
/// every query shares, and the templates of the queries it measures, each of which gets a
/// weight. Two lists because they are two fields of the Advisor's own form - a C# unit
/// declares its language and nothing else since decision 111, so the content type can no
/// longer tell a query template from an entity unit.
/// </summary>
/// <param name="OrmType">The framework as the number of its enum - the value a request to
/// <c>/advisor/run</c> sends as <c>sourceOrm</c>.</param>
/// <param name="Required">The units every query of the run shares: the entity classes and
/// their mapping. A request to <c>/advisor/run</c> sends them as <c>entities</c>.</param>
/// <param name="Queries">The query templates the screen offers, each a unit of its own; empty
/// where the framework has none. A request to <c>/advisor/run</c> sends each as one of its
/// <c>queries</c>.</param>
public record AdvisorRequiredContentDefinition(
    [property: JsonPropertyOrder(-2)] ORMEnum OrmType,
    List<RequiredContentUnit> Required,
    List<RequiredContentUnit> Queries
)
{
    /// <summary>
    /// The name of the framework <c>ormType</c> numbers, so that the response reads without
    /// the table of the enum. It is for the reader only: a request names a framework by its
    /// number, because enums travel as numbers.
    /// </summary>
    [JsonPropertyOrder(-1)]
    public string OrmName => OrmType.ToString();
}
