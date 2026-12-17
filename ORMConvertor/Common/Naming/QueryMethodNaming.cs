using System.Text;

namespace Common.Naming;

/// <summary>
/// The name of the method a translated query is emitted as (decisions 081 and 258). A source
/// that names its queries writes the name in its own vocabulary - <c>&lt;query name="findById"&gt;</c>,
/// <c>@NamedQuery(name = "Customer.findAll")</c>, <c>&lt;select id="find-by-id"&gt;</c> - and the
/// target's language decides how that name is spelled: PascalCase for the .NET targets,
/// camelCase for the Java ones. A query the source did not name takes the name of the method
/// of code it is handed over in (<see cref="InCode"/>) or of the bare query unit it is the text
/// of, and only where neither has one the fixed fallback; several queries under one name are
/// numbered by their position - <see cref="Positional(string, int)"/>, Query01 and query01.
///
/// Lives in Common for the same reason <see cref="EntityTableNaming"/> does: every builder
/// needs it and none may reach into another's project (S1).
/// </summary>
public static class QueryMethodNaming
{
    /// <summary>
    /// The name of an unnamed query that shares its unit with others (decisions 108 and 109): the
    /// fixed fallback with the query's 1-based position in the text, in two digits so that
    /// ordering by name gives the order of the text up to ninety-nine queries. Beyond that
    /// the number simply grows a digit - the name stays unique and only the ordering stops
    /// matching. The position is a fact of the text the user wrote, so the name invents
    /// nothing (decision 028).
    /// </summary>
    public static string Positional(int position) => Positional("Query", position);

    /// <summary>
    /// A name shared by several queries, with the 1-based position of each among them
    /// (decision 258): the queries of one method of code (<c>FindOrders01</c>), of one script
    /// whose unit has a name (<c>Report01</c>), or a name the output already holds.
    /// </summary>
    public static string Positional(string name, int position)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfLessThan(position, 1);

        return $"{name}{position:00}";
    }

    /// <summary>
    /// The names of the queries of one unit of code, in the order of the text, from the method
    /// each is handed over in (decision 258; null where it stands in none). A query in a method
    /// takes the method's name, and the queries of a method that hands over more than one are
    /// numbered by their order in it. A query outside every method keeps the rule of decisions
    /// 108 and 109: no name where it is the unit's only query, its position in the unit where
    /// there are more. Every name is given before the reading, so that a refused query renames
    /// no neighbour.
    /// </summary>
    public static IReadOnlyList<string?> InCode(IReadOnlyList<string?> methods)
    {
        ArgumentNullException.ThrowIfNull(methods);

        var perMethod = methods.OfType<string>().GroupBy(method => method, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);
        var numbered = new Dictionary<string, int>(StringComparer.Ordinal);
        var names = new string?[methods.Count];

        for (var i = 0; i < methods.Count; i++)
        {
            if (methods[i] is { } method)
            {
                names[i] = perMethod[method] > 1
                    ? Positional(method, numbered[method] = numbered.GetValueOrDefault(method) + 1)
                    : method;
            }
            else if (methods.Count > 1)
            {
                names[i] = Positional(i + 1);
            }
        }

        return names;
    }

    /// <summary>The method name for a .NET target, where methods are PascalCase.</summary>
    public static string PascalCase(string? queryName, string fallback)
        => Spell(queryName, fallback, firstUpper: true);

    /// <summary>The method name for a Java target, where methods are camelCase.</summary>
    public static string CamelCase(string? queryName, string fallback)
        => Spell(queryName, fallback, firstUpper: false);

    /// <summary>
    /// Words of the source name joined into one identifier. Anything that cannot stand in
    /// an identifier separates words rather than vanishing, so "Customer.findAll" comes out
    /// as CustomerFindAll and not as CustomerfindAll, and a leading digit is separated from
    /// the front the same way, because an identifier may not begin with one. Word breaks
    /// the source wrote in case - findById - are kept, so a name already spelled as an
    /// identifier comes back as itself.
    ///
    /// A name that yields no identifier character at all falls back to the fixed name: an
    /// empty method name is not an answer. A name that collides with a keyword of the
    /// target language is not renamed, the same as an entity or a property name, whose
    /// legality the tool takes from the source.
    /// </summary>
    private static string Spell(string? queryName, string fallback, bool firstUpper)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fallback);

        if (string.IsNullOrWhiteSpace(queryName))
        {
            return fallback;
        }

        var spelled = new StringBuilder();
        var upperNext = firstUpper;

        foreach (var character in queryName)
        {
            if (char.IsLetter(character) || (character == '_' && spelled.Length > 0))
            {
                spelled.Append(upperNext ? char.ToUpperInvariant(character) : character);
                upperNext = false;
                continue;
            }

            // A digit may follow an identifier character but never open one, so before the
            // first letter it counts as a separator like any other.
            if (char.IsDigit(character) && spelled.Length > 0)
            {
                spelled.Append(character);
                continue;
            }

            upperNext = true;
        }

        if (spelled.Length == 0)
        {
            return fallback;
        }

        if (!firstUpper)
        {
            spelled[0] = char.ToLowerInvariant(spelled[0]);
        }

        return spelled.ToString();
    }
}
