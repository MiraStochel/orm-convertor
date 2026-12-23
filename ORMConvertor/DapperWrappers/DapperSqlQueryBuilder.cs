using AbstractWrappers;
using AbstractWrappers.Diagnostics;
using Common.Naming;
using AbstractWrappers.Descriptors;
using Model;
using Model.AbstractRepresentation.Enums;
using Model.QueryInstructions.Conditions;
using TransactSql;

namespace DapperWrappers;

/// <summary>
/// Dapper's query builder, which is the whole of what Dapper adds to T-SQL: the descriptor
/// and the wrapping of a finished SELECT into artifacts. Clause order, pagination, set
/// operations and subqueries are properties of the language and live in
/// <see cref="AbstractSqlQueryBuilder"/> (decision 082).
///
/// Two artifacts leave here, because SQL is the only query form Dapper has (decision 022):
/// the runnable C# method and the bare SQL, so that consumers which want the query itself
/// do not have to dig it back out of the generated code (decision 025).
/// </summary>
public class DapperSqlQueryBuilder : AbstractSqlQueryBuilder
{
    public override TargetFrameworkDescriptor Descriptor => DapperDescriptor.Instance;

    protected override IReadOnlyList<string> FileUsings => ["System.Data", "Dapper"];

    protected override List<ConversionSource> Emit(string sql, string? resultEntity)
    {
        var indented = string.Join("\n", sql.Split('\n').Select(line => "        " + line));

        // Dapper binds a DateTime as a datetime, which SQL Server compares with a datetime2 only
        // after rounding the value to three hundredths of a second (decision 238): a moment that
        // stands against columns stated as datetime2 is bound as a DateTime2, and what no binding
        // reaches is refused.
        if (RefusedMoment() is { } refused)
        {
            Report(ConversionRecordKind.Failure, refused, QueryFeature.QueryParameter);
            return [];
        }

        var exact = Parameters.Where(BoundAsDateTime2).ToList();

        // Dapper binds from an anonymous object whose members are the placeholders of the
        // text, so the binding is the parameter list spelled once more (decision 083); where a
        // moment has to name its type, from DynamicParameters, one Add per parameter.
        var declared = exact.Count == 0 ? string.Empty : "var parameters = new DynamicParameters();\n" + string.Concat(Parameters.Select(p =>
        {
            var name = QueryParameterNaming.IdentifierFor(p);
            return exact.Contains(p)
                ? $"        parameters.Add(\"{name}\", {name}, DbType.DateTime2);\n"
                : $"        parameters.Add(\"{name}\", {name});\n";
        })) + "        ";
        var binding = Parameters.Count == 0
            ? string.Empty
            : exact.Count > 0
                ? ", parameters"
                : $", new {{ {string.Join(", ", Parameters.Select(QueryParameterNaming.IdentifierFor))} }}";

        // A query over the whole entity materializes into it; a projection materializes as
        // Dapper's own untyped row - Query without a type parameter, a dynamic per row whose
        // members are the columns the projection named (decision 104). Query<Entity> over a
        // projection would fill none of them and say nothing about it.
        var (returns, call) = resultEntity is null
            ? ("List<dynamic>", "connection.Query(")
            : ($"List<{resultEntity}>", $"connection.Query<{resultEntity}>(");

        var method =
            $$""""
            public static {{returns}} {{MethodName}}(IDbConnection connection{{CSharpParameters()}})
            {
                {{declared}}return {{call}}
                    """
            {{indented}}
                    """{{binding}}).ToList();
            }
            """";

        return
        [
            new() { Content = method, ContentType = ConversionContentType.CSharpQuery },
            new() { Content = sql, ContentType = ConversionContentType.SqlQuery },
        ];
    }

    /// <summary>
    /// Whether the parameter is a moment Dapper binds as a DateTime2 (decisions 238 and 253): a
    /// single one every place of which stands against a column the mapping states as a datetime2,
    /// or against one whose mapping states no type where the source binds a moment whole - the
    /// Java driver, NHibernate, EF Core. Against a datetime the datetime Dapper binds by default is
    /// the comparison the column makes, and a Dapper source keeps its own binding.
    /// </summary>
    private bool BoundAsDateTime2(QueryParameter parameter)
        => parameter is { Type: ScalarType.DateTime, IsCollection: false } && BindsAsDatetime2(parameter);

    /// <summary>
    /// The reason a query with a moment no binding of Dapper reaches is refused, or null: a
    /// collection of moments that has to arrive whole - Dapper binds
    /// its members as a datetime and takes no type for a list (DbType.DateTime2 on it is
    /// "No mapping exists") -, and a moment against a datetime column and another moment at once.
    /// </summary>
    private string? RefusedMoment()
    {
        foreach (var parameter in Parameters.Where(p => p.Type == ScalarType.DateTime))
        {
            var name = QueryParameterNaming.IdentifierFor(parameter);
            var comparison = ComparisonWithDatetime(parameter);
            if (comparison == DatetimeComparison.DatetimeAndAnotherMoment)
            {
                return $"The moment parameter '{name}' is compared with a datetime column, against which Dapper's datetime is exact, and with another moment, against which it is rounded to three hundredths of a second; one binding cannot answer both, so no artifact was generated.";
            }

            if (parameter.IsCollection && BindsAsDatetime2(parameter))
            {
                return $"Dapper binds the members of the collection parameter '{name}' as a datetime, which rounds them to three hundredths of a second where the column - or the source - holds them whole, and takes no type for a list; no artifact was generated.";
            }
        }

        return null;
    }
}
