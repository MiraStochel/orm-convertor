using System.Globalization;
using System.Text;
using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using Model.AbstractRepresentation.Enums;
using OrmConvertor;
using OrmConvertor.Factories;
using Tests.Foreign;

namespace Tests.Experiment;

/// <summary>
/// What the measure of the completeness of transferred mapping facts found for one artifact
/// (decision 173, the last metric of T3): how many facts the reference holds that the target
/// can express, how many of them the tool's ledger says the artifact carries, how many the
/// parser of the target reads back out of the artifact with the same value, and how many facts
/// the artifact states that the reference does not hold. One line of <c>mapping-rows.tsv</c>.
/// The four sums are split by the category of the fact in <see cref="Categories"/>, the column
/// <c>categories</c>; the sums stay beside it, so that the summary reads the rows of a run written
/// before the column as well.
/// </summary>
internal sealed record MappingMeasure(
    string Artifact,
    string Answers,
    string Source,
    string Target,
    string Producer,
    int Expressible,
    int Carried,
    int ReadBack,
    int Invented,
    IReadOnlyList<MappingCategoryCount> Categories,
    string Detail,
    string Metadata)
{
    public const string CategoriesColumn = "categories";

    public const string Header = "artifact\tanswers\tsource\ttarget\tproducer\texpressible\tcarried\treadBack\tinvented\t" + CategoriesColumn + "\tdetail\tmetadata";

    /// <summary>The share of expressible facts the artifact states, or null where the target expresses none of the reference's facts.</summary>
    public double? Share => Expressible == 0 ? null : (double)ReadBack / Expressible;

    public string Row()
        => string.Join('\t',
            Artifact, Answers, Source, Target, Producer,
            Expressible.ToString(CultureInfo.InvariantCulture),
            Carried.ToString(CultureInfo.InvariantCulture),
            ReadBack.ToString(CultureInfo.InvariantCulture),
            Invented.ToString(CultureInfo.InvariantCulture),
            MappingCategoryCount.Format(Categories),
            Clean(Detail),
            Clean(Metadata));

    public string Describe()
        => $"{Artifact} ({Answers}, {Source} -> {Target}, {Producer}): {ReadBack} of {Expressible} expressible facts read back ({Carried} carried by the ledger), {Invented} invented"
           + (Detail.Length > 0 ? ": " + Detail : string.Empty);

    private static string Clean(string text)
        => text.Replace('\t', ' ').Replace("\r", string.Empty).Replace('\n', ' ');

    /// <summary>The file of mapping rows: one line per artifact under the header, rewritten whole on every change.</summary>
    public static void Write(string directory, string fileName, IEnumerable<MappingMeasure> measures)
    {
        Directory.CreateDirectory(directory);

        var text = new StringBuilder();
        text.Append(Header).Append('\n');
        foreach (var measure in measures.OrderBy(measure => measure.Artifact, StringComparer.Ordinal))
        {
            text.Append(measure.Row()).Append('\n');
        }

        File.WriteAllText(Path.Combine(directory, fileName), text.ToString(), new UTF8Encoding(false));
    }
}

/// <summary>
/// The four sums of a <see cref="MappingMeasure"/> over the facts of one category
/// (<see cref="MappingFactCategory"/>, by its name). In the column <c>categories</c> a count is
/// written as <c>category=expressible/carried/readBack/invented</c>, the counts of a row are
/// separated by a comma without spaces, in the order of the categories' values, and a category
/// whose four numbers are all zero is left out. A category is the name of a member of the
/// enumeration, an identifier, so it holds none of <c>=</c>, <c>/</c> and <c>,</c>; a row with no
/// expressible and no invented fact has an empty column.
/// </summary>
internal readonly record struct MappingCategoryCount(string Category, int Expressible, int Carried, int ReadBack, int Invented)
{
    public const char Separator = ',';

    public bool IsZero => Expressible == 0 && Carried == 0 && ReadBack == 0 && Invented == 0;

    public override string ToString()
        => string.Create(CultureInfo.InvariantCulture, $"{Category}={Expressible}/{Carried}/{ReadBack}/{Invented}");

    public static string Format(IEnumerable<MappingCategoryCount> counts)
        => string.Join(Separator, counts.Where(count => !count.IsZero).Select(count => count.ToString()));

    /// <summary>The counts of a column as <see cref="Format"/> writes it; an empty column has none.</summary>
    public static List<MappingCategoryCount> Parse(string column)
    {
        var counts = new List<MappingCategoryCount>();
        foreach (var entry in column.Split(Separator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var equals = entry.IndexOf('=');
            var numbers = equals > 0 ? entry[(equals + 1)..].Split('/') : [];
            if (numbers.Length != 4 || !numbers.All(number => int.TryParse(number, NumberStyles.None, CultureInfo.InvariantCulture, out _)))
            {
                throw new FormatException($"'{entry}' is not a count of a category in the form category=expressible/carried/readBack/invented.");
            }

            int At(int index) => int.Parse(numbers[index], NumberStyles.None, CultureInfo.InvariantCulture);
            counts.Add(new MappingCategoryCount(entry[..equals], At(0), At(1), At(2), At(3)));
        }

        return counts;
    }

    /// <summary>The position of a category among the categories: its value, or after all of them for a name the enumeration no longer has.</summary>
    public static int OrderOf(string category)
        => Enum.TryParse<MappingFactCategory>(category, ignoreCase: false, out var known) ? (int)known : int.MaxValue;
}

/// <summary>The four sums of <see cref="MappingMeasure"/> gathered per category while <see cref="MappingCompleteness.Measure"/> walks the facts.</summary>
internal sealed class MappingCategoryTally
{
    private readonly SortedDictionary<MappingFactCategory, int[]> counts = new();

    public void Expressible(MappingFactCategory category, bool carried)
    {
        var count = Of(category);
        count[0]++;
        if (carried)
        {
            count[1]++;
        }
    }

    public void ReadBack(MappingFactCategory category) => Of(category)[2]++;

    public void Invented(MappingFactCategory category) => Of(category)[3]++;

    public IReadOnlyList<MappingCategoryCount> Counts()
        => [.. counts.Select(pair => new MappingCategoryCount(pair.Key.ToString(), pair.Value[0], pair.Value[1], pair.Value[2], pair.Value[3]))];

    private int[] Of(MappingFactCategory category)
    {
        if (!counts.TryGetValue(category, out var count))
        {
            count = new int[4];
            counts[category] = count;
        }

        return count;
    }
}

/// <summary>
/// The completeness of transferred mapping facts (decision 173): the artifact's entity and
/// mapping units are read back into the intermediate representation by the parser of the
/// target framework - the parsers are C# for every framework (decision 076), so the .NET suite
/// measures every target -, and the facts the representation then holds are compared with the
/// reference: the ledger of the tool's conversion of the same input into the same target
/// (decision 124), which lists every fact the representation held at generation time, with its
/// value. A fact counts as transferred when the read-back holds the same subject and category
/// with the same value, or with a value that states it (<see cref="Transferred"/>, decision
/// 188); the denominator is the reference facts whose category the target's descriptor can
/// express, so that a target that cannot state a fact is not charged with it (decision 009).
/// The ledger's own verdict - carried or dropped - is written beside, so that what the tool
/// claims and what the artifact states are two columns and not one. A fact the artifact states
/// only in a form the representation has no place for - the result identity of a MyBatis
/// <c>&lt;id&gt;</c>, the database type a JPA artifact leaves to its Java type - is not read
/// back: the measure reads the artifact through the parser alone and states that limit
/// instead of reading the framework a second time (decision 188).
///
/// For a foreign artifact the reference is the same: the tool's conversion of the input the
/// artifact answers, because the facts the tool had are the facts a translation of that input
/// could transfer, whoever wrote it.
/// </summary>
internal static class MappingCompleteness
{
    public static MappingMeasure Measure(ForeignArtifact artifact, ConversionResult reference)
    {
        var descriptor = DescriptorFactory.Create(artifact.Target);

        var expressible = reference.Facts
            .Where(fact => fact.Outcome != FactOutcome.NotGenerated && descriptor.SupportOf(fact.Category) != FactSupport.NotExpressible)
            .ToList();

        var carried = expressible.Count(fact => fact.Outcome == FactOutcome.Carried);

        var tally = new MappingCategoryTally();
        foreach (var fact in expressible)
        {
            tally.Expressible(fact.Category, fact.Outcome == FactOutcome.Carried);
        }

        Dictionary<FactSubject, string?> readBack;
        try
        {
            readBack = ReadBack(artifact);
        }
        catch (Exception exception)
        {
            return new MappingMeasure(
                artifact.Id, artifact.Key.ToString(), artifact.Source.ToString(), artifact.Target.ToString(), artifact.Producer,
                expressible.Count, carried, 0, 0, tally.Counts(),
                "the parser of the target threw: " + exception.GetBaseException().Message, artifact.Metadata);
        }

        var missing = new List<string>();
        var transferred = 0;
        foreach (var fact in expressible)
        {
            var subject = new FactSubject(fact.Entity, fact.Property, fact.Category);
            if (Transferred(subject, fact.Value, readBack))
            {
                transferred++;
                tally.ReadBack(fact.Category);
            }
            else
            {
                missing.Add($"{subject}: expected {Quote(fact.Value)}, read {(readBack.TryGetValue(subject, out var value) ? Quote(value) : "nothing")}{(fact.Outcome == FactOutcome.Dropped ? " (dropped by the ledger)" : string.Empty)}");
            }
        }

        var known = expressible.Select(fact => new FactSubject(fact.Entity, fact.Property, fact.Category)).ToHashSet();
        var invented = readBack.Keys.Where(subject => !known.Contains(subject)).OrderBy(subject => subject.ToString(), StringComparer.Ordinal).ToList();
        foreach (var subject in invented)
        {
            tally.Invented(subject.Category);
        }

        var detail = string.Join("; ", missing.Concat(invented.Select(subject => $"{subject}: stated by the artifact, {Quote(readBack[subject])}, not by the reference")));

        return new MappingMeasure(
            artifact.Id, artifact.Key.ToString(), artifact.Source.ToString(), artifact.Target.ToString(), artifact.Producer,
            expressible.Count, carried, transferred, invented.Count, tally.Counts(), detail, artifact.Metadata);
    }

    /// <summary>
    /// The facts the artifact states, read by the entity parsers of its target over its entity
    /// and mapping units - each under the language its role names, because an input unit declares
    /// a language and an artifact a role (decision 111) - in the vocabulary of the ledger.
    /// </summary>
    internal static Dictionary<FactSubject, string?> ReadBack(ForeignArtifact artifact)
    {
        var builder = EntityBuilderFactory.Create(artifact.Target)
            ?? throw new InvalidOperationException($"{artifact.Target} has no entity builder.");

        var parsers = ParserFactory.Create(artifact.Target, builder, qb: null).OfType<IEntityParser>().ToList();

        foreach (var parser in parsers)
        {
            foreach (var unit in artifact.Units.Where(unit => parser.CanParse(unit.ContentType.LanguageOf())))
            {
                parser.Parse(unit.Content);
            }
        }

        var facts = new Dictionary<FactSubject, string?>();
        foreach (var entityMap in builder.EntityMaps)
        {
            foreach (var (property, category, value) in AbstractEntityBuilder.MappingFactsOf(entityMap))
            {
                facts[new FactSubject(entityMap.Entity.Name, property, category)] = value;
            }
        }

        return facts;
    }

    /// <summary>
    /// Whether the read-back states the reference's fact: the subject read back with a value
    /// <see cref="SameValue"/> accepts - or, for the NOT NULL of a key column, nothing read of
    /// the column's nullability where the read-back holds the property as a part of the key
    /// (decision 188). Every target that expresses a key makes its columns NOT NULL whether or
    /// not the mapping says so, over a type that is nullable by itself as well (measured,
    /// <c>KeyColumnNullabilityProviderTest</c> and the Java suite's
    /// <c>KeyColumnNullabilityClaimsTest</c>), which is why both builders leave the claim off a
    /// key column. A nullability the read-back does state stays its statement, even on a key.
    /// </summary>
    internal static bool Transferred(FactSubject subject, string? expected, IReadOnlyDictionary<FactSubject, string?> readBack)
    {
        if (readBack.TryGetValue(subject, out var value))
        {
            return SameValue(subject.Category, expected, value);
        }

        // The ledger's spelling of a NOT NULL column (AbstractEntityBuilder.MappingFactsOf).
        return subject.Category == MappingFactCategory.Nullability
            && expected == "not null"
            && readBack.ContainsKey(subject with { Category = MappingFactCategory.PrimaryKey });
    }

    /// <summary>
    /// Whether the value read back states the fact the reference states. Values are compared as
    /// the ledger spells them, with three allowances. A database type is compared by its family
    /// and facets only where the reference spells a literal type of the source's dialect that
    /// the target writes in its own vocabulary - the reading of the target's spelling is the
    /// target's statement of the same type (decision 019), and the literal spelling is kept
    /// beside it where the target carries it (decision 086). The columns of a foreign key and
    /// of a unique constraint compare as a set. And a key strategy read back as
    /// <c>Identity</c> states the reference's <c>Auto</c> (decision 188): on the one dialect
    /// (decision 129) <c>Auto</c> is the identity column the source left unpinned and
    /// <c>Identity</c> the same column pinned (decision 187), so the artifact says what the
    /// reference says and more; the converse loses the pin and stays a fact not transferred.
    /// </summary>
    internal static bool SameValue(MappingFactCategory category, string? expected, string? actual)
    {
        if (string.Equals(expected, actual, StringComparison.Ordinal))
        {
            return true;
        }

        if (expected is null || actual is null)
        {
            return false;
        }

        return category switch
        {
            MappingFactCategory.DatabaseType => string.Equals(Normalize(expected), Normalize(actual), StringComparison.OrdinalIgnoreCase),
            MappingFactCategory.ForeignKeyColumns or MappingFactCategory.UniqueConstraint => SameSet(expected, actual),
            MappingFactCategory.PrimaryKeyStrategy => expected == nameof(PrimaryKeyStrategy.Auto) && actual == nameof(PrimaryKeyStrategy.Identity),
            _ => false,
        };
    }

    /// <summary>A type spelling without its length or precision and without whitespace, so that <c>nvarchar(50)</c> and <c>NVARCHAR</c> name the same family.</summary>
    private static string Normalize(string type)
    {
        var bare = type.IndexOf('(') is var open and >= 0 ? type[..open] : type;
        return bare.Trim();
    }

    private static bool SameSet(string expected, string actual)
        => expected.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToHashSet(StringComparer.OrdinalIgnoreCase)
            .SetEquals(actual.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));

    private static string Quote(string? value) => value is null ? "(stated)" : $"'{value}'";
}

/// <summary>The subject of one mapping fact: the entity by its simple name, the property or null for the entity itself, and the category.</summary>
internal readonly record struct FactSubject(string Entity, string? Property, MappingFactCategory Category)
{
    public override string ToString() => Property is null ? $"{Entity} {Category}" : $"{Entity}.{Property} {Category}";
}
