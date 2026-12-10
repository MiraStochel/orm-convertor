using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace NHibernateWrappers;

/// <summary>
/// Which implicit joins of a filter NHibernate 5.7.0's LINQ provider makes inner (decision
/// 220). The provider joins every navigation left outer and then, for each Where clause,
/// asks of each join what the predicate can evaluate to when the joined row is absent: where
/// it can never be true, the join becomes inner, for the whole query. The values are SQL's
/// three - true, false, null - and the provider's rules for them are measured, not taken
/// from its documentation (<c>NHibernate/NHibernateLinqProviderTest</c>,
/// <c>TheProviderNarrowsAJoinUnderAFilter</c>):
/// <list type="bullet">
/// <item>a value read through the absent row is null, and so is arithmetic, a cast, a
/// negative sign or <c>Length</c> over it, and a comparison of it with anything but the
/// null literal - <c>!=</c> included, although the SQL the provider writes for <c>!=</c>
/// lets a NULL through;</item>
/// <item><c>== null</c> over it is true and <c>!= null</c> false;</item>
/// <item><c>&amp;&amp;</c>, <c>||</c> and <c>!</c> combine the values as SQL does;</item>
/// <item>anything else - a method call (<c>Equals</c>, <c>StartsWith</c>, <c>ToUpper</c>,
/// <c>Contains</c>), <c>??</c>, the conditional operator - may be any of the three.</item>
/// </list>
/// <c>x.CompareTo(y) op 0</c> is the comparison <c>x op y</c>, as the provider rewrites it
/// first.
/// </summary>
internal static class NHibernateFilterJoins
{
    [Flags]
    private enum Value
    {
        True = 1,
        False = 2,
        Null = 4,
        Any = True | False | Null,
    }

    public static IReadOnlyCollection<string> MadeInner(
        ExpressionSyntax predicate,
        Func<ExpressionSyntax, IReadOnlyList<string>> joinsCrossed)
    {
        var joins = predicate.DescendantNodesAndSelf()
            .OfType<ExpressionSyntax>()
            .SelectMany(joinsCrossed)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return joins
            .Where(join => !new Detector(join, joinsCrossed).Evaluate(predicate).HasFlag(Value.True))
            .ToList();
    }

    private sealed class Detector(string join, Func<ExpressionSyntax, IReadOnlyList<string>> joinsCrossed)
    {
        public Value Evaluate(ExpressionSyntax expression)
        {
            expression = Unparenthesized(expression);
            switch (expression)
            {
                case BinaryExpressionSyntax conjunction when conjunction.IsKind(SyntaxKind.LogicalAndExpression):
                    return Combine(Evaluate(conjunction.Left), Evaluate(conjunction.Right), And);

                case BinaryExpressionSyntax disjunction when disjunction.IsKind(SyntaxKind.LogicalOrExpression):
                    return Combine(Evaluate(disjunction.Left), Evaluate(disjunction.Right), Or);

                case PrefixUnaryExpressionSyntax negation when negation.IsKind(SyntaxKind.LogicalNotExpression):
                    return Combine(Evaluate(negation.Operand), Value.True, (value, _) => Not(value));

                case BinaryExpressionSyntax comparison when IsComparison(comparison):
                    return Compare(comparison);

                default:
                    return IsNull(expression) ? Value.Null : Value.Any;
            }
        }

        private Value Compare(BinaryExpressionSyntax comparison)
        {
            var (left, right) = Compared(comparison);
            var nullLiteral = IsNullLiteral(left) ? right : IsNullLiteral(right) ? left : null;
            if (nullLiteral is not null)
            {
                return !IsNull(nullLiteral)
                    ? Value.Any
                    : comparison.IsKind(SyntaxKind.EqualsExpression) ? Value.True : Value.False;
            }

            return IsNull(left) || IsNull(right) ? Value.Null : Value.Any;
        }

        /// <summary>Whether the expression is null whenever the joined row is absent.</summary>
        private bool IsNull(ExpressionSyntax expression)
        {
            expression = Unparenthesized(expression);
            if (joinsCrossed(expression).Contains(join, StringComparer.OrdinalIgnoreCase))
            {
                return true;
            }

            return expression switch
            {
                BinaryExpressionSyntax arithmetic when arithmetic.Kind() is SyntaxKind.AddExpression or SyntaxKind.SubtractExpression
                    or SyntaxKind.MultiplyExpression or SyntaxKind.DivideExpression or SyntaxKind.ModuloExpression
                    => IsNull(arithmetic.Left) || IsNull(arithmetic.Right),
                PrefixUnaryExpressionSyntax sign when sign.Kind() is SyntaxKind.UnaryMinusExpression or SyntaxKind.UnaryPlusExpression
                    => IsNull(sign.Operand),
                CastExpressionSyntax cast => IsNull(cast.Expression),
                MemberAccessExpressionSyntax { Name.Identifier.Text: "Length" } length => IsNull(length.Expression),
                BinaryExpressionSyntax condition when IsComparison(condition)
                    || condition.Kind() is SyntaxKind.LogicalAndExpression or SyntaxKind.LogicalOrExpression
                    => Evaluate(condition) == Value.Null,
                PrefixUnaryExpressionSyntax negation when negation.IsKind(SyntaxKind.LogicalNotExpression)
                    => Evaluate(negation) == Value.Null,
                _ => false,
            };
        }

        /// <summary>The operands a comparison compares, through <c>x.CompareTo(y) op 0</c>.</summary>
        private static (ExpressionSyntax Left, ExpressionSyntax Right) Compared(BinaryExpressionSyntax comparison)
        {
            if (CompareToOperands(comparison.Left) is { } left && IsZero(comparison.Right))
            {
                return left;
            }

            if (CompareToOperands(comparison.Right) is { } right && IsZero(comparison.Left))
            {
                return right;
            }

            return (comparison.Left, comparison.Right);
        }

        private static (ExpressionSyntax, ExpressionSyntax)? CompareToOperands(ExpressionSyntax expression)
            => Unparenthesized(expression) is InvocationExpressionSyntax
            {
                Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "CompareTo" } member,
                ArgumentList.Arguments: [var argument],
            }
                ? (member.Expression, argument.Expression)
                : null;

        private static bool IsZero(ExpressionSyntax expression)
            => Unparenthesized(expression) is LiteralExpressionSyntax { Token.Value: 0 };

        private static bool IsComparison(BinaryExpressionSyntax binary) => binary.Kind() is SyntaxKind.EqualsExpression
            or SyntaxKind.NotEqualsExpression
            or SyntaxKind.LessThanExpression
            or SyntaxKind.LessThanOrEqualExpression
            or SyntaxKind.GreaterThanExpression
            or SyntaxKind.GreaterThanOrEqualExpression;

        private static bool IsNullLiteral(ExpressionSyntax expression)
            => Unparenthesized(expression).IsKind(SyntaxKind.NullLiteralExpression);

        private static ExpressionSyntax Unparenthesized(ExpressionSyntax expression)
        {
            while (expression is ParenthesizedExpressionSyntax parenthesized)
            {
                expression = parenthesized.Expression;
            }

            return expression;
        }

        /// <summary>Every value the operator gives over a value of each set.</summary>
        private static Value Combine(Value left, Value right, Func<Value, Value, Value> op)
        {
            var result = (Value)0;
            foreach (var a in new[] { Value.True, Value.False, Value.Null }.Where(v => left.HasFlag(v)))
            {
                foreach (var b in new[] { Value.True, Value.False, Value.Null }.Where(v => right.HasFlag(v)))
                {
                    result |= op(a, b);
                }
            }

            return result;
        }

        private static Value And(Value a, Value b)
            => a == Value.False || b == Value.False ? Value.False : a == Value.Null || b == Value.Null ? Value.Null : Value.True;

        private static Value Or(Value a, Value b)
            => a == Value.True || b == Value.True ? Value.True : a == Value.Null || b == Value.Null ? Value.Null : Value.False;

        private static Value Not(Value a) => a switch
        {
            Value.True => Value.False,
            Value.False => Value.True,
            _ => Value.Null,
        };
    }
}
