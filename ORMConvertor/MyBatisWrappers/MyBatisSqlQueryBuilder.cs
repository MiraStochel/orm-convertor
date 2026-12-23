using System.Text;
using AbstractWrappers;
using AbstractWrappers.Descriptors;
using Common.Naming;
using Common.Xml;
using JavaEntityParsing;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;

namespace MyBatisWrappers;

/// <summary>
/// MyBatis's query builder, which is the whole of what MyBatis adds to T-SQL: the
/// descriptor and the wrapping of a finished SELECT into artifacts. Clause order,
/// pagination, set operations and subqueries are properties of the language and live in
/// <see cref="TransactSql.AbstractSqlQueryBuilder"/> (decision 082).
///
/// Two artifacts leave here, and they do not overlap: the declaration of the mapper
/// method, which carries the parameters and no @Select, and the mapper document, which
/// carries the SQL and nothing else. Emitting both forms of the same statement is exactly
/// the input the reading side refuses (decision 068) - MyBatis would not build a factory
/// from it - so the tool must not write it either.
///
/// The method is a fragment without its interface, the way Dapper's method and both JPA
/// methods are emitted without their class (decision 022).
/// </summary>
public class MyBatisSqlQueryBuilder : TransactSql.AbstractSqlQueryBuilder
{
    public override TargetFrameworkDescriptor Descriptor => MyBatisDescriptor.Instance;

    /// <summary>The runnable half is Java, so the records of the template name that artifact.</summary>
    protected override ConversionContentType MethodArtifact => ConversionContentType.JavaQuery;

    /// <summary>Java methods are camelCase, so the name of a statement is spelled that way (decision 081).</summary>
    protected override string MethodName => QueryMethodNaming.CamelCase(QueryName, "query");

    /// <summary>
    /// The declaration in its mapper interface (decision 267). Its name is no choice: the
    /// namespace of the mapper document names it, and that is what MyBatis binds the two by.
    /// </summary>
    public override string AsFile(ConversionSource artifact)
    {
        if (artifact.ContentType != ConversionContentType.JavaQuery || document is not { } mapper)
        {
            return base.AsFile(artifact);
        }

        var dot = mapper.LastIndexOf('.');
        var package = dot < 0 ? null : mapper[..dot];
        return QueryFile.Java(
            artifact.Content,
            "public interface",
            mapper[(dot + 1)..],
            package,
            [
                "org.apache.ibatis.annotations.Param",
                .. QueryFile.JavaTypes,
            ],
            [.. EntityMaps.Select(map => string.IsNullOrEmpty(map.Entity.Namespace) ? map.Entity.Name : $"{map.Entity.Namespace}.{map.Entity.Name}")]);
    }

    /// <summary>The namespace of the mapper document of the last build.</summary>
    private string? document;

    /// <summary>
    /// The Java type MyBatis reads the column into (decision 254). A GUID stays a UUID here: the
    /// driver takes a bound UUID, and only the property of the class is a String (decision 210).
    /// </summary>
    protected override ScalarType ScalarOverColumn(ScalarType scalar, PropertyMap column)
        => JavaColumnScalar.Of(scalar, column.Type, guidAsText: false);

    protected override List<ConversionSource> Emit(string sql, string? resultEntity)
    {
        // A moment compared with a datetime column and with another moment at once: the driver's
        // datetime2 has to be converted into a datetime against the one and must not be against
        // the other, which one placeholder cannot answer (decision 237).
        if (Parameters.FirstOrDefault(p => ComparisonWithDatetime(p) == AbstractWrappers.DatetimeComparison.DatetimeAndAnotherMoment) is { } mixed)
        {
            Report(
                AbstractWrappers.Diagnostics.ConversionRecordKind.Failure,
                $"The moment parameter '{QueryParameterNaming.IdentifierFor(mixed)}' is compared with a datetime column, against which the driver's datetime2 has to be converted into a datetime, and with another moment, against which it must not be; one binding cannot answer both, so no artifact was generated.",
                QueryFeature.QueryParameter);
            return [];
        }

        // The package the artifacts go into is the entities' - the one of the materialized
        // entity, or of any entity of the conversion where the query materializes none.
        var materialized = EntityMaps.FirstOrDefault(m => m.Entity.Name == resultEntity);
        var package = (materialized ?? EntityMaps.FirstOrDefault())?.Entity.Namespace;

        // A query over the whole entity materializes into it; a projection materializes as
        // MyBatis's own untyped row - resultType="map", a Map per row keyed by the columns the
        // projection named (decision 104). An entity resultType over a projection would leave
        // every projected value out of the instance without a word. An entity of the
        // conversion is materialized by the <resultMap> its own mapper carries, which names
        // every column: under a resultType MyBatis maps a column only onto a property of its
        // name and leaves a property whose column is named otherwise null without a word
        // (decision 212). A type derived from the table has no mapper of the conversion to
        // point at, and keeps the resultType.
        // MyBatis reads the name of a column as a path when it fills a map: at a dot it nests a
        // map, so the row carries no value under the name, and at a bracket it looks for a list
        // and fails (mybatis/ResultMappingClaimsTest). No row can carry such a name, so the
        // query is refused as EF Core refuses a name no property can have; where the source is
        // MyBatis, the nesting is what its own row had (decision 266).
        if (resultEntity is null && !AliasesAreNestedPaths
            && ResultColumns().FirstOrDefault(column => column.Name?.IndexOfAny(['.', '[']) >= 0) is { Name: { } path })
        {
            Report(
                AbstractWrappers.Diagnostics.ConversionRecordKind.Failure,
                $"MyBatis reads the name of the column '{path}' as a path into a nested value and not as a name, so no row can carry the column under it; no artifact was generated.",
                QueryFeature.Projection);
            return [];
        }

        // MyBatis hands a row whose every column is NULL over as null in its place in the list,
        // under a map, a result map and a row class alike, unless the configuration of the
        // consumer sets returnInstanceForEmptyRow (mybatis/ColumnTypeClaimsTest, decision 255).
        // No form of the statement keeps the row, so where a row of the projection may be all
        // NULLs the null that stands for it is recorded.
        if (resultEntity is null && RowMayBeAllNull())
        {
            Report(
                AbstractWrappers.Diagnostics.ConversionRecordKind.Convention,
                "A row of the result may hold NULL in every column, and MyBatis hands such a row over as null in its place in the list unless the configuration sets returnInstanceForEmptyRow; the null element stands for the row of NULLs.",
                QueryFeature.Projection);
        }

        var (resultAttribute, resultValue, returns) = resultEntity is null
            ? ("resultType", "map", "List<Map<String, Object>>")
            : materialized is not null
                ? ("resultMap", $"{MyBatisEntityBuilder.MapperNamespace(package, resultEntity)}.{resultEntity}", $"List<{resultEntity}>")
                : ("resultType", string.IsNullOrEmpty(package) ? resultEntity : $"{package}.{resultEntity}", $"List<{resultEntity}>");

        // The document's own name, which the tool invents the way it invents the name of a
        // generated method: our artifact's identity, made the same way at every conversion,
        // so it is deterministic (S2) and carries no record (decisions 010 and 028). It has to
        // be unique: MyBatis reads two documents of one namespace, but refuses one id in both
        // (mybatis/StatementNamespaceClaimsTest). The names of the queries are unique in the
        // output - a statement id two namespaces of the source share is qualified by its
        // namespace (decisions 258 and 263) -, but a query may be named like an entity - a unit Product.jpql, a
        // method Product - whose own mapper is <package>.<Entity>Mapper: such a name takes the
        // lowest free number from 02 on, the way decision 258 numbers a name the output holds.
        var mapperNamespace = MapperNamespace(package, $"{JavaClass.Capitalize(MethodName)}Mapper");
        document = mapperNamespace;

        var method = $"{returns} {MethodName}({JavaParameters()});";

        var text = new StringBuilder();
        XmlEmitter.Prolog(text);
        text.AppendLine("<!DOCTYPE mapper PUBLIC \"-//mybatis.org//DTD Mapper 3.0//EN\"");
        text.AppendLine("        \"https://mybatis.org/dtd/mybatis-3-mapper.dtd\">");
        XmlEmitter.Open(text, 0, "mapper", [new XmlAttribute("namespace", mapperNamespace)]);
        XmlEmitter.Open(text, 1, "select",
        [
            new XmlAttribute("id", MethodName),

            // Neither MyBatis nor Dapper states the materialized type in the query, so the
            // shared builder derives it from the table (decision 082); the entity's own
            // <resultMap> where the conversion has its mapper, a resultType otherwise.
            new XmlAttribute(resultAttribute, resultValue),
        ]);

        foreach (var line in Placeholders(XmlEmitter.EscapeText(sql)).Split('\n'))
        {
            text.AppendLine($"        {line.TrimEnd()}");
        }

        XmlEmitter.Close(text, 1, "select");
        XmlEmitter.Close(text, 0, "mapper", appendLine: false);

        return
        [
            new() { Content = method, ContentType = ConversionContentType.JavaQuery },
            new() { Content = text.ToString(), ContentType = ConversionContentType.XML },
        ];
    }

    /// <summary>
    /// The namespace of the query's mapper document: &lt;package&gt;.&lt;mapper&gt;, unless an
    /// entity of the output has its own mapper there (<see cref="MyBatisEntityBuilder.MapperNamespace"/>,
    /// compared without regard to case), in which case the mapper takes the lowest free number
    /// from 02 on (<c>ProductMapper02</c>).
    /// </summary>
    private string MapperNamespace(string? package, string mapper)
    {
        var entityMappers = EntityMaps
            .Select(map => MyBatisEntityBuilder.MapperNamespace(map.Entity.Namespace, map.Entity.Name))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        string Qualified(string name) => string.IsNullOrEmpty(package) ? name : $"{package}.{name}";

        var candidate = Qualified(mapper);
        for (var number = 2; entityMappers.Contains(candidate); number++)
        {
            candidate = Qualified(QueryMethodNaming.Positional(mapper, number));
        }

        return candidate;
    }

    /// <summary>
    /// The parameters as the declaration of a mapper method: @Param on every one of them,
    /// because MyBatis derives a name from the declaration only where there is a single
    /// parameter and would otherwise know them as arg0, arg1 - names the statement does not
    /// write. A collection parameter is declared as the Collection it binds, which is what
    /// the &lt;foreach&gt; below iterates.
    /// </summary>
    private string JavaParameters()
        => string.Join(", ", Parameters.Select(p =>
        {
            var name = QueryParameterNaming.IdentifierFor(p);
            var element = LangType.Scalar(JavaColumnScalar.Of(p.Type!.Value, null, guidAsText: false));
            var type = p.IsCollection
                ? $"Collection<{JavaTypeConvertor.ToString(element, forceWrapper: true)}>"
                : JavaTypeConvertor.ToString(element, forceWrapper: p.MayBeNull);

            return $"@Param(\"{name}\") {type} {name}";
        }));

    /// <summary>
    /// The placeholder of the target (decision 083). The shared T-SQL visitor writes @name,
    /// which is what Dapper and the server want; MyBatis writes #{name}, and a collection
    /// parameter is a &lt;foreach&gt; in the canonical form - exactly the one the parser
    /// reads back - because MyBatis does not expand a list behind #{}. It is also the only
    /// dynamic tag this builder ever writes: the representation carries no dynamic statement,
    /// so &lt;if&gt;, &lt;choose&gt;, &lt;trim&gt; and &lt;set&gt; have nothing to come from,
    /// and even &lt;where&gt; is not written - the condition tree is complete and a plain
    /// WHERE is exact, whereas &lt;where&gt; would leave the shape of the result to how the
    /// target trims its connectives.
    ///
    /// Substituted with the string literals of the SQL skipped, so that a value holding an @
    /// is not read as a name (<see cref="TransactSql.SqlPlaceholders"/>); run after the
    /// escaping, so that the markup written here is the only markup in the element. A moment
    /// compared with a datetime column is converted into a datetime, inside the &lt;foreach&gt; as
    /// well: the driver binds it as a datetime2, which SQL Server compares with a datetime only
    /// after converting the column (decision 237).
    /// </summary>
    private string Placeholders(string sql)
        => TransactSql.SqlPlaceholders.Respell(sql, Parameters, parameter =>
        {
            var name = QueryParameterNaming.IdentifierFor(parameter);
            var datetime = ComparisonWithDatetime(parameter) == AbstractWrappers.DatetimeComparison.Datetime;
            var item = datetime ? "CAST(#{item} AS datetime)" : "#{item}";

            // A parameter the query tests for NULL may be bound to none (decision 241), and
            // MyBatis hands a null over without a type, which SQL Server takes for a
            // varbinary - an error beside a text (measured by MyBatisDynamicStatementClaimsTest).
            // The placeholder states the JDBC type of the scalar, so the null is typed.
            var bound = parameter is { MayBeNull: true, IsCollection: false } && JdbcTypeOf(parameter.Type) is { } jdbcType
                ? $"#{{{name},jdbcType={jdbcType}}}"
                : $"#{{{name}}}";
            return parameter.IsCollection
                ? $"<foreach item=\"item\" collection=\"{name}\" open=\"(\" separator=\",\" close=\")\">{item}</foreach>"
                : datetime ? $"CAST({bound} AS datetime)" : bound;
        });

    /// <summary>The JDBC type MyBatis sets a null of the scalar with, or null for a scalar that has no one type there.</summary>
    private static string? JdbcTypeOf(ScalarType? scalar) => scalar switch
    {
        ScalarType.Bool => "BOOLEAN",
        ScalarType.Byte => "TINYINT",
        ScalarType.Short => "SMALLINT",
        ScalarType.Int => "INTEGER",
        ScalarType.Long => "BIGINT",
        ScalarType.Decimal => "DECIMAL",
        ScalarType.Float => "REAL",
        ScalarType.Double => "DOUBLE",
        ScalarType.String or ScalarType.Char => "NVARCHAR",
        ScalarType.DateTime => "TIMESTAMP",
        ScalarType.Date => "DATE",
        ScalarType.TimeOfDay => "TIME",
        _ => null,
    };
}
