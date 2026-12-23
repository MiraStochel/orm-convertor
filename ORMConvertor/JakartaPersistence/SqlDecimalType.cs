using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using Model.QueryInstructions.Conditions;

namespace JakartaPersistence;

/// <summary>
/// The precision and scale T-SQL gives a decimal value (decision 265), by the rules SQL Server
/// documents for decimal arithmetic, measured over the server by
/// <c>Combined/SqlDecimalTypeTest</c>: a column's as the mapping states them, a literal's from
/// its spelling, a whole number's of its type, and of an operation from both sides. It is what
/// the conversion of an average into SQL's decimal takes its scale from. Null where a part has
/// no precision and scale anybody states.
/// </summary>
public readonly record struct SqlDecimalType(int Precision, int Scale)
{
    private const int Maximum = 38;

    /// <summary>The type of the value; the resolver answers for a column.</summary>
    public static SqlDecimalType? Of(QueryOperand value, Func<QueryOperand, PropertyMap?> column)
    {
        if (value.IsAggregate)
        {
            return null;
        }

        if (value.IsConstant)
        {
            return value.Constant is { Type: ScalarType.Decimal or ScalarType.Byte or ScalarType.Short or ScalarType.Int or ScalarType.Long } constant
                && JpaDecimalLiteral.TypeOf(constant.Text) is { } own
                    ? new SqlDecimalType(own.Precision, own.Scale)
                    : null;
        }

        if (value.IsColumn)
        {
            return column(value) is { } map ? Of(map) : null;
        }

        if (!value.IsExpression)
        {
            return null;
        }

        // Whole numbers compute a whole number, of the type T-SQL gives it.
        if (Whole(value, column) is { } whole)
        {
            return Of(whole);
        }

        var expression = value.Expression!;
        if (expression.IsBinary)
        {
            return Of(expression.Left!, column) is { } left && Of(expression.Right!, column) is { } right
                ? Of(expression.Operator!.Value, left, right)
                : null;
        }

        if (expression is { IsCall: true, Function: QueryFunction.Abs or QueryFunction.Round })
        {
            // Both answer in the precision and the scale of the value.
            return Of(expression.Arguments![0], column);
        }

        return null;
    }

    private static SqlDecimalType? Of(PropertyMap map) => map.Property.Type is { Category: LangTypeCategory.Scalar } type
        ? type.ScalarType is ScalarType.Decimal
            ? map is { Precision: { } precision, Scale: { } scale } ? new SqlDecimalType(precision, scale) : null
            : type.ScalarType is { } scalar ? Of(scalar) : null
        : null;

    /// <summary>The precision of a whole number type; null for any other.</summary>
    private static SqlDecimalType? Of(ScalarType scalar) => scalar switch
    {
        ScalarType.Byte => new SqlDecimalType(3, 0),
        ScalarType.Short => new SqlDecimalType(5, 0),
        ScalarType.Int => new SqlDecimalType(10, 0),
        ScalarType.Long => new SqlDecimalType(19, 0),
        _ => null,
    };

    /// <summary>
    /// The whole number type of a value T-SQL computes in whole numbers: the wider of the two
    /// sides of an operation, and at least int for ABS and ROUND. Null where a part of the
    /// value is no whole number.
    /// </summary>
    private static ScalarType? Whole(QueryOperand value, Func<QueryOperand, PropertyMap?> column)
    {
        if (value.IsAggregate)
        {
            return null;
        }

        if (value.IsConstant)
        {
            return Integral(value.Constant!.Type);
        }

        if (value.IsColumn)
        {
            return column(value)?.Property.Type is { Category: LangTypeCategory.Scalar } type ? Integral(type.ScalarType) : null;
        }

        if (!value.IsExpression)
        {
            return null;
        }

        var expression = value.Expression!;
        if (expression.IsBinary)
        {
            return Whole(expression.Left!, column) is { } left && Whole(expression.Right!, column) is { } right ? Wider(left, right) : null;
        }

        return expression is { IsCall: true, Function: QueryFunction.Abs or QueryFunction.Round } && Whole(expression.Arguments![0], column) is { } argument
            ? Wider(argument, ScalarType.Int)
            : null;
    }

    private static ScalarType? Integral(ScalarType? scalar) => scalar is { } type && Of(type) is not null ? type : null;

    private static ScalarType Wider(ScalarType left, ScalarType right) => Of(left)!.Value.Precision >= Of(right)!.Value.Precision ? left : right;

    private static SqlDecimalType? Of(ExpressionOperator op, SqlDecimalType left, SqlDecimalType right)
    {
        var whole = Math.Max(left.Precision - left.Scale, right.Precision - right.Scale);
        var scale = Math.Max(left.Scale, right.Scale);

        return op switch
        {
            ExpressionOperator.Add or ExpressionOperator.Subtract => whole + scale + 1 <= Maximum
                ? new SqlDecimalType(whole + scale + 1, scale)
                : new SqlDecimalType(Maximum, Math.Min(scale, Maximum - whole)),
            ExpressionOperator.Multiply => Fitted(left.Precision + right.Precision + 1, left.Scale + right.Scale),
            ExpressionOperator.Divide => Quotient(left, right),
            _ => null,
        };
    }

    private static SqlDecimalType Quotient(SqlDecimalType left, SqlDecimalType right)
    {
        var scale = Math.Max(6, left.Scale + right.Precision + 1);
        return Fitted(left.Precision - left.Scale + right.Scale + scale, scale);
    }

    /// <summary>A product or a quotient over the largest precision gives up scale for its whole part, down to six places.</summary>
    private static SqlDecimalType Fitted(int precision, int scale)
        => precision <= Maximum
            ? new SqlDecimalType(precision, scale)
            : new SqlDecimalType(Maximum, precision - scale < 32 ? Math.Min(scale, Maximum - (precision - scale)) : Math.Min(scale, 6));
}
