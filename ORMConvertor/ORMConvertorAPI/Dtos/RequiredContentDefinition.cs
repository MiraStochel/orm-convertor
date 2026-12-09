using System.Text.Json.Serialization;
using Model;

namespace ORMConvertorAPI.Dtos;

/// <summary>
/// What the interface collects for one source framework: the framework, by the number of
/// its enum and by its name, and the units a conversion from it is made of - one per
/// language the framework reads (decision 111).
/// </summary>
/// <param name="OrmType">The framework as the number of its enum - the value a request to
/// <c>/convert</c> sends as <c>sourceOrm</c> or <c>targetOrm</c>.</param>
/// <param name="Required">The units of an input in this framework, one per language it
/// reads. All are offered and none is mandatory: a unit left empty is left out of the
/// conversion.</param>
public record RequiredContentDefinition(
    [property: JsonPropertyOrder(-2)] ORMEnum OrmType,
    List<RequiredContentUnit> Required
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
