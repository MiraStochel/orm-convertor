using JakartaPersistence;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using Model.QueryInstructions.Conditions;
using Tests.Database;

namespace Tests.Combined;

/// <summary>
/// The precision and scale the conversion of an average takes its scale from (decision 265) are
/// the ones SQL Server computes: each operation is typed by the derivation and by the server
/// itself, over declared variables of the column types.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class SqlDecimalTypeTest(TestSchemaFixture fixture)
{
    private static readonly Dictionary<string, (PropertyMap Map, string Declared)> Columns = new()
    {
        ["Tiny"] = (Column("Tiny", ScalarType.Byte), "tinyint"),
        ["Whole"] = (Column("Whole", ScalarType.Int), "int"),
        ["Big"] = (Column("Big", ScalarType.Long), "bigint"),
        ["Price"] = (Column("Price", ScalarType.Decimal, 18, 2), "decimal(18,2)"),
        ["Fine"] = (Column("Fine", ScalarType.Decimal, 12, 8), "decimal(12,8)"),
        ["Wide"] = (Column("Wide", ScalarType.Decimal, 38, 10), "decimal(38,10)"),
    };

    private static readonly string[] Sides = ["Tiny", "Whole", "Big", "Price", "Fine", "Wide", "0.1234567", "1.0", "3"];

    private static PropertyMap Column(string name, ScalarType scalar, int? precision = null, int? scale = null)
        => new() { Property = new Property { Name = name, Type = LangType.Scalar(scalar) }, ColumnName = name, Precision = precision, Scale = scale };

    private static QueryOperand Of(string text)
        => Columns.ContainsKey(text)
            ? QueryOperand.Column("t", text)
            : QueryOperand.Value(QueryConstant.Of(text, text.Contains('.') ? ScalarType.Decimal : ScalarType.Int));

    private static string Sql(string side) => Columns.ContainsKey(side) ? "@" + side : side;

    [Fact]
    public void AnOperationHasTheTypeTheServerGivesIt()
    {
        fixture.SkipIfUnavailable();
        using var connection = fixture.OpenConnection();
        var declarations = string.Concat(Columns.Select(c => $"DECLARE @{c.Key} {c.Value.Declared} = 2; "));
        var wrong = new List<string>();

        foreach (var left in Sides)
        {
            foreach (var right in Sides)
            {
                // Two whole numbers make a whole number, which is no decimal to type.
                if (new[] { left, right }.All(side => side is "Tiny" or "Whole" or "Big" or "3"))
                {
                    continue;
                }

                foreach (var (op, sign) in new[]
                {
                    (ExpressionOperator.Add, "+"), (ExpressionOperator.Subtract, "-"), (ExpressionOperator.Multiply, "*"), (ExpressionOperator.Divide, "/"),
                })
                {
                    using var command = connection.CreateCommand();
                    command.CommandText = $"{declarations} DECLARE @v sql_variant = {Sql(left)} {sign} {Sql(right)}; "
                        + "SELECT CAST(SQL_VARIANT_PROPERTY(@v, 'Precision') AS int), CAST(SQL_VARIANT_PROPERTY(@v, 'Scale') AS int)";
                    using var reader = command.ExecuteReader();
                    reader.Read();
                    SqlDecimalType? server = new SqlDecimalType(reader.GetInt32(0), reader.GetInt32(1));

                    var derived = SqlDecimalType.Of(
                        QueryOperand.Computed(QueryExpression.Binary(op, Of(left), Of(right))),
                        column => Columns[column.Property!].Map);
                    if (derived != server)
                    {
                        wrong.Add($"{left} {sign} {right}: server {server}, derived {derived}");
                    }
                }
            }
        }

        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
    }

    /// <summary>What whole numbers compute is a whole number of its own type, also inside an operation with a decimal.</summary>
    [Fact]
    public void AWholeNumberInsideAnOperationKeepsItsType()
    {
        fixture.SkipIfUnavailable();
        using var connection = fixture.OpenConnection();
        var declarations = string.Concat(Columns.Select(c => $"DECLARE @{c.Key} {c.Value.Declared} = 2; "));
        var wrong = new List<string>();

        static QueryOperand Binary(ExpressionOperator op, string left, string right) => QueryOperand.Computed(QueryExpression.Binary(op, Of(left), Of(right)));
        static QueryOperand Call(QueryFunction function, params string[] arguments) => QueryOperand.Computed(QueryExpression.Call(function, [.. arguments.Select(Of)]));

        var inner = new (string Sql, QueryOperand Value)[]
        {
            ("(@Whole + 1)", Binary(ExpressionOperator.Add, "Whole", "1")),
            ("(@Whole * @Whole)", Binary(ExpressionOperator.Multiply, "Whole", "Whole")),
            ("(@Whole / 2)", Binary(ExpressionOperator.Divide, "Whole", "2")),
            ("(@Tiny * @Tiny)", Binary(ExpressionOperator.Multiply, "Tiny", "Tiny")),
            ("(@Tiny * @Big)", Binary(ExpressionOperator.Multiply, "Tiny", "Big")),
            ("ABS(@Whole)", Call(QueryFunction.Abs, "Whole")),
            ("ABS(@Tiny)", Call(QueryFunction.Abs, "Tiny")),
            ("ABS(@Big)", Call(QueryFunction.Abs, "Big")),
            ("ROUND(@Whole, 1)", Call(QueryFunction.Round, "Whole", "1")),
            ("ABS(@Price)", Call(QueryFunction.Abs, "Price")),
            ("ROUND(@Fine, 1)", Call(QueryFunction.Round, "Fine", "1")),
        };

        foreach (var (sql, value) in inner)
        {
            foreach (var column in new[] { "Price", "Fine" })
            {
                foreach (var (op, sign) in new[] { (ExpressionOperator.Add, "+"), (ExpressionOperator.Multiply, "*"), (ExpressionOperator.Divide, "/") })
                {
                    using var command = connection.CreateCommand();
                    command.CommandText = $"{declarations} DECLARE @v sql_variant = @{column} {sign} {sql}; "
                        + "SELECT CAST(SQL_VARIANT_PROPERTY(@v, 'Precision') AS int), CAST(SQL_VARIANT_PROPERTY(@v, 'Scale') AS int)";
                    using var reader = command.ExecuteReader();
                    reader.Read();
                    SqlDecimalType? server = new SqlDecimalType(reader.GetInt32(0), reader.GetInt32(1));

                    var derived = SqlDecimalType.Of(QueryOperand.Computed(QueryExpression.Binary(op, Of(column), value)), c => Columns[c.Property!].Map);
                    if (derived != server)
                    {
                        wrong.Add($"{column} {sign} {sql}: server {server}, derived {derived}");
                    }
                }
            }
        }

        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
    }

    /// <summary>A column whose precision nobody states leaves the type of the operation open.</summary>
    [Fact]
    public void AnUnstatedColumnLeavesTheTypeOpen()
        => Assert.Null(SqlDecimalType.Of(
            QueryOperand.Computed(QueryExpression.Binary(ExpressionOperator.Multiply, QueryOperand.Column("t", "Any"), Of("1.0"))),
            _ => Column("Any", ScalarType.Decimal)));
}
