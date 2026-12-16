using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using Model.QueryInstructions.Conditions;

namespace NHibernateWrappers;

/// <summary>
/// The type NHibernate 5.7.0 hands a projected value of HQL over as, where arithmetic is
/// involved (decision 221). The provider types an arithmetic operation over a decimal whose
/// mapping states a precision or a scale and a whole number as that whole number - the
/// server computes the decimal, and the provider converts it on the client, rounding half to
/// even - while a decimal without them, a floating-point operand or a parameter keep the
/// value. Measured from the provider's own query plan and its conversion
/// (<c>NHibernate/NHibernateHqlProviderTest</c>, <c>TheProviderTypesArithmetic</c>):
/// <list type="table">
/// <item><term>a whole number with a decimal of stated precision</term><description>the whole number (<c>Int16</c>, <c>Int32</c>, <c>Int64</c>), division too</description></item>
/// <item><term>a decimal without precision, on either side</term><description><c>Decimal</c></description></item>
/// <item><term>two decimals of stated precision, a parameter, a negative sign</term><description><c>Decimal</c></description></item>
/// <item><term>a floating-point operand or a literal with a fraction</term><description><c>Double</c></description></item>
/// <item><term><c>abs</c>, <c>round</c>, <c>coalesce</c>, <c>case</c></term><description>the type of the (first) value</description></item>
/// <item><term><c>sum</c> / <c>max</c>, <c>min</c> / <c>avg</c></term><description><c>Int64</c> over a whole number / the type / <c>Double</c></description></item>
/// </list>
/// </summary>
internal static class NHibernateHqlArithmetic
{
    private enum Kind
    {
        Other,
        Whole,
        PreciseDecimal,
        PlainDecimal,
        Double,
    }

    /// <summary>
    /// Whether NHibernate hands the projected value over as a whole number although the server
    /// computes a decimal that may carry a fraction: a decimal of stated precision meets a
    /// whole number in arithmetic, and the whole number the provider types that as reaches the
    /// projection - through further arithmetic with whole numbers, <c>abs</c>, <c>round</c>,
    /// <c>coalesce</c>, <c>case</c>, <c>sum</c>, <c>max</c> or <c>min</c>, not through a cast,
    /// a count, <c>avg</c> or an operand that makes the value a decimal or a double again.
    /// </summary>
    public static bool HandsOverADecimalAsAWholeNumber(QueryOperand projected, Func<QueryOperand, PropertyMap?> mapOf, Func<QueryOperand, bool> statesPrecision)
        => TypeOf(projected, mapOf, statesPrecision) is (Kind.Whole, true);

    private static (Kind Kind, bool Narrowed) TypeOf(QueryOperand operand, Func<QueryOperand, PropertyMap?> mapOf, Func<QueryOperand, bool> statesPrecision)
    {
        var value = operand switch
        {
            { IsColumn: true, Property: "*" } => (Kind.Whole, false),
            { IsColumn: true } => (KindOf(mapOf(operand), statesPrecision(operand)), false),
            { IsConstant: true } => (operand.Constant!.Type switch
            {
                ScalarType.Byte or ScalarType.Short or ScalarType.Int or ScalarType.Long => Kind.Whole,
                ScalarType.Decimal or ScalarType.Double or ScalarType.Float => Kind.Double,
                _ => Kind.Other,
            }, false),
            { IsExpression: true } => TypeOf(operand.Expression!, mapOf, statesPrecision),
            _ => (Kind.Other, false),
        };

        return operand.Function?.ToUpperInvariant() switch
        {
            null => value,
            "COUNT" => (Kind.Whole, false),
            "AVG" => (Kind.Double, false),
            _ => value,
        };
    }

    private static (Kind Kind, bool Narrowed) TypeOf(QueryExpression expression, Func<QueryOperand, PropertyMap?> mapOf, Func<QueryOperand, bool> statesPrecision)
    {
        if (expression.IsBinary && expression.Operator is ExpressionOperator.Add or ExpressionOperator.Subtract
                or ExpressionOperator.Multiply or ExpressionOperator.Divide)
        {
            var left = TypeOf(expression.Left!, mapOf, statesPrecision);
            var right = TypeOf(expression.Right!, mapOf, statesPrecision);
            if (left.Kind is Kind.Double || right.Kind is Kind.Double)
            {
                return (Kind.Double, false);
            }

            if (left.Kind is Kind.PlainDecimal || right.Kind is Kind.PlainDecimal)
            {
                return (Kind.PlainDecimal, false);
            }

            if ((left.Kind, right.Kind) is (Kind.PreciseDecimal, Kind.Whole) or (Kind.Whole, Kind.PreciseDecimal))
            {
                return (Kind.Whole, true);
            }

            return (left.Kind is Kind.Other ? right.Kind : left.Kind, left.Narrowed || right.Narrowed);
        }

        if (expression.IsCall)
        {
            return expression.Function switch
            {
                QueryFunction.Abs or QueryFunction.Round or QueryFunction.Coalesce or QueryFunction.IsNull => TypeOf(expression.Arguments![0], mapOf, statesPrecision),
                QueryFunction.Cast => (expression.CastTo switch
                {
                    ScalarType.Int or ScalarType.Long => Kind.Whole,
                    ScalarType.Double or ScalarType.Float => Kind.Double,
                    _ => Kind.Other,
                }, false),
                QueryFunction.Length => (Kind.Whole, false),
                QueryFunction.Sqrt => (Kind.Double, false),
                _ => (Kind.Other, false),
            };
        }

        if (expression.IsCase && expression.Branches!.Count > 0)
        {
            return TypeOf(expression.Branches[0].Then, mapOf, statesPrecision);
        }

        return (Kind.Other, false);
    }


    private static Kind KindOf(PropertyMap? map, bool statesPrecision) => map?.Property.Type is { Category: LangTypeCategory.Scalar } type
        ? type.ScalarType switch
        {
            ScalarType.Byte or ScalarType.Short or ScalarType.Int or ScalarType.Long => Kind.Whole,
            ScalarType.Decimal => statesPrecision ? Kind.PreciseDecimal : Kind.PlainDecimal,
            ScalarType.Double or ScalarType.Float => Kind.Double,
            _ => Kind.Other,
        }
        : Kind.Other;
}
