using Model;

namespace ORMConvertorAPI.Dtos;

/// <summary>
/// One unit of an input: one file in one language, with whatever it holds (decision 111).
/// </summary>
/// <param name="Id">The number of the unit, unique across the frameworks. It is the key of
/// the unit's sample in the answer of <c>/samples</c> and is not sent to <c>/convert</c>.</param>
/// <param name="ContentType">The language of the unit as the number of its enum - the value
/// a source of a request to <c>/convert</c> sends as <c>contentType</c>.</param>
/// <param name="Description">The label the interface shows over the unit's editor, such as
/// "C# source" or "XML Mapping".</param>
public record RequiredContentUnit(
    int Id,
    ConversionContentType ContentType,
    string Description
);
