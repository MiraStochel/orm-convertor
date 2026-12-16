using System.Globalization;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Common.Naming;
using Model;
using TransactSql;

namespace JakartaPersistence;

/// <summary>
/// The escape path of both JPA targets (decision 113): the query their query language does
/// not speak - an intermediate result in EclipseLink's JPQL, a slice inside a subquery in
/// either -, written whole by the shared T-SQL writer, the text the Dapper target writes,
/// and handed to <c>EntityManager.createNativeQuery</c>, with the entity class where the
/// query materializes the whole entity. The parameters are positional, <c>?1</c>, which is
/// the form the specification gives a native query, numbered in the order of the method's
/// signature and bound by setParameter.
///
/// The method returns Query in every case: Jakarta Persistence 3.2.0 declares
/// createNativeQuery with a result class as returning Query, not TypedQuery (verified
/// against the pinned API when the path was written), so the method says what the call
/// gives. Beside it goes the bare SQL, as Dapper publishes it (decision 025): it is the
/// query, and what the third level of verification reads (decision 113).
/// </summary>
/// <param name="descriptor">The descriptor of the JPA target whose records these are.</param>
/// <param name="profile">The implementation's profile: whether its native query expands a collection, or the method has to (decision 123).</param>
public sealed class JpaNativeSqlQueryBuilder(TargetFrameworkDescriptor descriptor, JpaImplementationProfile profile)
    : AbstractSqlQueryBuilder
{
    public override TargetFrameworkDescriptor Descriptor => descriptor;

    protected override ConversionContentType MethodArtifact => ConversionContentType.JavaQuery;

    /// <summary>Java methods are camelCase, as the JPQL builder names them (decision 081).</summary>
    protected override string MethodName => QueryMethodNaming.CamelCase(QueryName, "query");

    /// <summary>
    /// A native query of JPA binds by position, so a positional parameter of the source stays
    /// what it was and is not reported as renamed; a named one is numbered in the text and
    /// keeps its name in the signature.
    /// </summary>
    protected override bool WritesPositionalParameters => true;

    /// <summary>The Java type the implementation reads the column into (decision 254).</summary>
    protected override Model.AbstractRepresentation.Enums.ScalarType ScalarOverColumn(Model.AbstractRepresentation.Enums.ScalarType scalar, Model.AbstractRepresentation.PropertyMap column)
        => JavaEntityParsing.JavaColumnScalar.Of(scalar, column.Type, profile.GuidAsText);

    protected override List<ConversionSource> Emit(string sql, string? resultEntity)
    {
        if (RefusesAnEntityOverDifferentRows(resultEntity, "createNativeQuery with the entity class"))
        {
            return [];
        }

        // A parameter no spelling of the native SQL reaches, and a time of day the implementation
        // reads at milliseconds without the entity class (decisions 236 and 237).
        if (JpaTemporalParameters.Refused(profile, Parameters, ComparisonWithDatetime) is { } refused)
        {
            Report(ConversionRecordKind.Failure, refused, QueryFeature.QueryParameter);
            return [];
        }

        if (resultEntity is null && profile.NativeSqlReadsTimeOfDayAtMilliseconds
            && JpaTemporalParameters.ProjectedAtMilliseconds(ResultColumns(), _ => true, $"Native SQL of {profile.Implementation} without an entity class") is { } lost)
        {
            Report(ConversionRecordKind.Loss, lost, QueryFeature.Projection);
        }

        // Where the implementation expands a collection itself (Hibernate 7.4.5), every
        // parameter takes the next position in the order of the signature and is bound once.
        // Where it does not (EclipseLink 5.0.0), the method expands the collection (decision
        // 123): the scalars take the positions 1..s, each collection as many positions after
        // them as it has elements, counted when the method runs.
        var expanded = profile.NativeQueryExpandsCollection
            ? []
            : Parameters.Where(p => p.IsCollection).ToList();
        var fixedParameters = Parameters.Where(p => !expanded.Contains(p)).ToList();
        var positions = fixedParameters
            .Select((parameter, index) => (parameter, index))
            .ToDictionary(pair => QueryParameterNaming.IdentifierFor(pair.parameter), pair => pair.index + 1, StringComparer.Ordinal);

        var text = SqlPlaceholders.Respell(sql, Parameters, p =>
        {
            var name = QueryParameterNaming.IdentifierFor(p);
            if (!positions.TryGetValue(name, out var position))
            {
                return $"(?{name})";
            }

            // A temporal value the implementation binds inexactly is bound as its ISO text and
            // converted here, a moment against a datetime column converted into a datetime
            // (decisions 236 and 237).
            return p.IsCollection ? $"(?{position})"
                : JpaTemporalParameters.NativePlaceholder(profile, p, $"?{position}", ComparisonWithDatetime(p));
        });

        // Inside a bracketed identifier - the only delimited form the shared writer writes -
        // an implementation reads characters as its own: a ? as a parameter in both, and
        // Hibernate a colon, a backslash and the two quotes besides (decision 217). Where the
        // implementation has an escape, each goes out behind it and the name reaches the
        // database as it stands; where it has none, the query has no spelling the
        // implementation would run and is refused here rather than when it runs.
        if (SpellBracketedNamesFor(text, profile.NativeSqlReadsInIdentifiers, profile.NativeSqlIdentifierEscape) is not { } spelled)
        {
            return [];
        }

        text = spelled;

        // An implementation that reads a mark of named parameters in the text of a native
        // query wherever it stands - EclipseLink's # inside [#] - is told to read another
        // character, one the text does not hold, so that nothing in it is a named parameter
        // (decision 211).
        var hint = string.Empty;
        if (profile.NativeSqlParameterDelimiterCall is { } delimiterCall && text.Contains('#', StringComparison.Ordinal))
        {
            // Not a line break: javac reads \u000a and \u000d as one even inside a string literal.
            var free = Enumerable.Range(1, 31)
                .Select(code => (char)code)
                .FirstOrDefault(c => c is not ('\n' or '\r') && !text.Contains(c, StringComparison.Ordinal));
            if (free == default)
            {
                Report(
                    ConversionRecordKind.Failure,
                    "The native SQL holds #, which the implementation reads as the mark of a named parameter, and every control character besides, so no other mark can be named; no artifact was generated.",
                    QueryFeature.Projection);
                return [];
            }

            // Written as a Unicode escape of Java, so that the artifact holds no control character.
            hint = "\n        " + string.Format(CultureInfo.InvariantCulture, delimiterCall, $"\\u{(int)free:x4}");
        }

        var resultClass = resultEntity is null ? string.Empty : $", {resultEntity}.class";
        var binding = string.Concat(fixedParameters.Select(p =>
        {
            var name = QueryParameterNaming.IdentifierFor(p);
            return $"\n        .setParameter({positions[name]}, {JpaTemporalParameters.BoundValue(profile, p, name)})";
        }));

        if (expanded.Count == 0)
        {
            var plain =
                $$""""
                public static Query {{MethodName}}(EntityManager em{{JpaQueryMethod.Parameters(Parameters, profile.GuidAsText)}}) {
                    return em.createNativeQuery("""
                {{JpaQueryMethod.TextBlock(text)}}
                        """{{resultClass}}){{hint}}{{binding}};
                }
                """";

            return
            [
                new() { Content = plain, ContentType = ConversionContentType.JavaQuery },
                new() { Content = sql, ContentType = ConversionContentType.SqlQuery },
            ];
        }

        var names = expanded.Select(QueryParameterNaming.IdentifierFor).ToList();
        var placeholders = string.Concat(names.Select(name =>
            $$"""

                var {{name}}Placeholders = new StringBuilder();
                for (var i = 0; i < {{name}}.size(); i++) {
                    {{name}}Placeholders.append(i == 0 ? "?" : ", ?").append(++position);
                }
            """));
        var replacements = string.Concat(names.Select(name => $".replace(\"(?{name})\", \"(\" + {name}Placeholders + \")\")"));
        var elements = string.Concat(names.Select(name =>
            $$"""

                for (var element : {{name}}) {
                    query.setParameter(++position, element);
                }
            """));

        var method =
            $$""""
            public static Query {{MethodName}}(EntityManager em{{JpaQueryMethod.Parameters(Parameters, profile.GuidAsText)}}) {
                var position = {{fixedParameters.Count}};{{placeholders}}
                var query = em.createNativeQuery("""
            {{JpaQueryMethod.TextBlock(text)}}
                    """{{replacements}}{{resultClass}}){{hint}}{{binding}};
                position = {{fixedParameters.Count}};{{elements}}
                return query;
            }
            """";

        return
        [
            new() { Content = method, ContentType = ConversionContentType.JavaQuery },
            new() { Content = sql, ContentType = ConversionContentType.SqlQuery },
        ];
    }
}
