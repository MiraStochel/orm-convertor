using System.Runtime.CompilerServices;
using AbstractWrappers;

namespace NHibernateWrappers;

/// <summary>
/// What the mapping of one conversion states the way NHibernate reads it and the
/// representation does not keep, shared by the wrapper's parsers as EF Core's are
/// (<c>EFCoreReadingContext</c>, decision 185): the decimal properties whose mapping states a
/// precision or a scale - by attributes, by the type's parameters (<c>Decimal(18,2)</c>) or on
/// the nested column. NHibernate 5.7.0 types arithmetic over such a property and a whole
/// number as the whole number, and one without them as a decimal (decision 221); the
/// representation cannot tell the two apart, because the database catalog completes a
/// precision the mapping left out before any query is read.
/// </summary>
public sealed class NHibernateReadingContext
{
    private static readonly ConditionalWeakTable<AbstractEntityBuilder, NHibernateReadingContext> Contexts = [];

    /// <summary>The context of the conversion the entity builder belongs to; the same instance for every parser of the list.</summary>
    public static NHibernateReadingContext For(AbstractEntityBuilder entityBuilder)
    {
        ArgumentNullException.ThrowIfNull(entityBuilder);
        return Contexts.GetValue(entityBuilder, _ => new NHibernateReadingContext());
    }

    private readonly HashSet<string> statedPrecisions = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Records that the mapping states a precision or a scale for the property.</summary>
    public void StatePrecision(string entity, string property) => statedPrecisions.Add(Key(entity, property));

    /// <summary>Whether the mapping states a precision or a scale for the property.</summary>
    public bool StatesPrecision(string entity, string property) => statedPrecisions.Contains(Key(entity, property));

    private static string Key(string entity, string property) => entity + "\u0000" + property;
}
