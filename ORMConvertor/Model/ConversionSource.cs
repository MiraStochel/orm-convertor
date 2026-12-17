namespace Model;

/// <summary>
/// One text of a conversion with the language it is written in: an input unit on the way in,
/// a generated artifact on the way out.
/// </summary>
public class ConversionSource
{
    /// <summary>
    /// The language of the content, as the number of its enum. An input unit declares its
    /// language only; a generated artifact also names its role - an entity class or a query
    /// (decision 111).
    /// </summary>
    public required ConversionContentType ContentType { get; init; }

    /// <summary>The text itself: the source of the unit, or the generated artifact.</summary>
    public required string Content { get; init; }

    /// <summary>
    /// Optional label of an input unit as the client knows it - typically the file name.
    /// Records reference the unit by it (decision 066), and the queries of a bare query unit
    /// are named after it where it is an identifier without its folder and extension
    /// (decision 258); nothing else is derived from it.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// On a generated artifact: the simple name of the entity it was generated for; null on
    /// an input unit and on a query artifact, which belongs to no entity (decision 124).
    /// </summary>
    public string? Entity { get; init; }

    /// <summary>
    /// On a generated artifact: the input units it came from, referenced as records reference
    /// units (decision 066) - the units that declared or enriched the entity, or the one unit
    /// a query was read from. Empty for an entity no unit declared, such as a synthesized
    /// junction entity; null on an input unit. Stated by the orchestration and the builder
    /// base, never guessed from names (decision 124).
    /// </summary>
    public IReadOnlyList<string>? Units { get; init; }
}
