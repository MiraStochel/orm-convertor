using System.Globalization;
using Model.AbstractRepresentation.Enums;
using TransactSql;

namespace MyBatisWrappers;

/// <summary>
/// The test of an &lt;if&gt; or a &lt;when&gt; as a condition of SQL over the parameters of the
/// statement (decision 241). MyBatis decides the test in OGNL before the statement is sent,
/// in two values; the condition is written into the one statement that stands for the whole
/// family, where SQL has three. So the reading yields the test twice - the text that is true
/// exactly where the test holds, and the text that is true exactly where it does not -, each
/// comparison with its own test for NULL, and a negation is taken by switching between the
/// two, never by writing NOT.
///
/// What is read is the part of OGNL whose value SQL repeats exactly over a bound value, which
/// the claims test <c>MyBatisDynamicStatementClaimsTest</c> holds against MyBatis itself:
/// <list type="bullet">
/// <item>a test for null, <c>x == null</c> and <c>x != null</c>;</item>
/// <item>a text against the empty text, <c>x == ''</c> and <c>x != ''</c>, where the source
/// states that the parameter is a text - OGNL takes the number 0 for equal to <c>''</c>, and
/// SQL pads a text of spaces to the empty one, so the comparison is written with a character
/// after the value, which neither blurs;</item>
/// <item>a whole number against a number, <c>x == 1</c> and <c>x != 1</c>, where the source
/// states that the parameter is one;</item>
/// <item>a flag, <c>x</c>, <c>x == true</c>, <c>x == false</c>, where the source states that
/// the parameter is a boolean; a null flag is not set;</item>
/// <item><c>and</c>, <c>or</c>, <c>not</c> in both spellings, and parentheses.</item>
/// </list>
/// A text against another text is not read: OGNL compares by <c>equals</c> and the database
/// by its collation. Neither is an ordering comparison, a call (<c>list.size()</c>,
/// <c>isEmpty()</c>), a path into an object, or a test of a collection - a list bound by
/// &lt;foreach&gt; has no value SQL could test.
/// </summary>
internal sealed class MyBatisOgnlTest
{
    private readonly List<(TokenKind Kind, string Text)> tokens = [];
    private readonly IReadOnlyDictionary<string, SqlParameterFacts> parameters;
    private int position;
    private string? unread;

    private MyBatisOgnlTest(IReadOnlyDictionary<string, SqlParameterFacts> parameters) => this.parameters = parameters;

    private enum TokenKind
    {
        Name,
        Number,
        Text,
        Symbol,
        End,
    }

    /// <summary>The test as the two texts, with #{name} for a parameter.</summary>
    /// <param name="Holds">True exactly where the test holds.</param>
    /// <param name="Fails">True exactly where the test does not hold.</param>
    public readonly record struct Condition(string Holds, string Fails);

    /// <summary>
    /// Reads the test, or says in <paramref name="unread"/> - the rest of a sentence about
    /// the test - what in it is no condition over the parameters.
    /// </summary>
    public static Condition? Read(string test, IReadOnlyDictionary<string, SqlParameterFacts> parameters, out string? unread)
    {
        var reading = new MyBatisOgnlTest(parameters);
        Node? node = null;

        if (reading.Tokenize(test))
        {
            node = reading.ParseOr();
            if (node is not null && reading.Current.Kind != TokenKind.End)
            {
                reading.unread ??= $"goes on with '{reading.Current.Text}', which is no part of a condition over the parameters";
                node = null;
            }
        }

        unread = node is null ? reading.unread ?? "is no condition over the parameters" : null;
        return node is null ? null : new Condition(node.Written(holds: true), node.Written(holds: false));
    }

    private (TokenKind Kind, string Text) Current => tokens[position];

    private bool Tokenize(string test)
    {
        var i = 0;
        while (i < test.Length)
        {
            var c = test[i];
            if (char.IsWhiteSpace(c))
            {
                i++;
            }
            else if (char.IsLetter(c) || c == '_')
            {
                var start = i;
                while (i < test.Length && (char.IsLetterOrDigit(test[i]) || test[i] == '_'))
                {
                    i++;
                }

                tokens.Add((TokenKind.Name, test[start..i]));
            }
            else if (char.IsDigit(c))
            {
                var start = i;
                while (i < test.Length && char.IsDigit(test[i]))
                {
                    i++;
                }

                if (i < test.Length && (test[i] == '.' || char.IsLetter(test[i])))
                {
                    unread = $"carries the number that starts with '{test[start..i]}', which is no whole number";
                    return false;
                }

                tokens.Add((TokenKind.Number, test[start..i]));
            }
            else if (c is '\'' or '"')
            {
                var end = test.IndexOf(c, i + 1);
                if (end < 0)
                {
                    unread = "carries a text that does not end";
                    return false;
                }

                tokens.Add((TokenKind.Text, test[(i + 1)..end]));
                i = end + 1;
            }
            else
            {
                var two = i + 1 < test.Length ? test.Substring(i, 2) : string.Empty;
                if (two is "==" or "!=" or "&&" or "||" or ">=" or "<=")
                {
                    tokens.Add((TokenKind.Symbol, two));
                    i += 2;
                }
                else
                {
                    tokens.Add((TokenKind.Symbol, c.ToString()));
                    i++;
                }
            }
        }

        tokens.Add((TokenKind.End, string.Empty));
        return true;
    }

    private bool TakeWord(params string[] words)
    {
        if ((Current.Kind is TokenKind.Name or TokenKind.Symbol) && words.Contains(Current.Text, StringComparer.Ordinal))
        {
            position++;
            return true;
        }

        return false;
    }

    private Node? ParseOr()
    {
        var left = ParseAnd();
        while (left is not null && TakeWord("or", "||"))
        {
            var right = ParseAnd();
            left = right is null ? null : new Junction(left, right, And: false);
        }

        return left;
    }

    private Node? ParseAnd()
    {
        var left = ParseComparison();
        while (left is not null && TakeWord("and", "&&"))
        {
            var right = ParseComparison();
            left = right is null ? null : new Junction(left, right, And: true);
        }

        return left;
    }

    /// <summary>
    /// A comparison of a parameter with a literal, in either order, a negation, a group in
    /// parentheses, or a parameter alone, which is a flag.
    /// </summary>
    private Node? ParseComparison()
    {
        if (TakeWord("not", "!"))
        {
            var negated = ParseComparison();
            return negated is null ? null : new Negation(negated);
        }

        if (TakeWord("("))
        {
            var inner = ParseOr();
            if (inner is not null && !TakeWord(")"))
            {
                unread ??= "has a parenthesis that does not close";
                return null;
            }

            return inner;
        }

        var left = Current;
        if (left.Kind is TokenKind.End or TokenKind.Symbol)
        {
            unread ??= left.Kind == TokenKind.End ? "ends where a value is expected" : $"carries '{left.Text}' where a value is expected";
            return null;
        }

        position++;

        if (Current is (TokenKind.Symbol, "." or "(" or "["))
        {
            unread ??= $"reads '{left.Text}{Current.Text}…', a call or a path into an object, whose value no condition of SQL over a bound value repeats";
            return null;
        }

        bool? equal = TakeWord("==", "eq") ? true : TakeWord("!=", "neq", "ne") ? false : null;
        if (equal is null)
        {
            if (Current is (TokenKind.Symbol, "<" or ">" or "<=" or ">=") or (TokenKind.Name, "lt" or "gt" or "lte" or "gte" or "in"))
            {
                unread ??= $"compares by '{Current.Text}', and only a test for equality is read: how OGNL orders a null or a value of another type is not what SQL does";
                return null;
            }

            // A value alone is a flag.
            return left.Kind == TokenKind.Name && !IsLiteralName(left.Text) ? Flag(left.Text, set: true) : NotAParameter(left);
        }

        var right = Current;
        if (right.Kind is TokenKind.End or TokenKind.Symbol)
        {
            unread ??= "ends its comparison where a value is expected";
            return null;
        }

        position++;

        if (Current is (TokenKind.Symbol, "." or "(" or "["))
        {
            unread ??= $"reads '{right.Text}{Current.Text}…', a call or a path into an object, whose value no condition of SQL over a bound value repeats";
            return null;
        }

        var leftIsParameter = left.Kind == TokenKind.Name && !IsLiteralName(left.Text);
        var rightIsParameter = right.Kind == TokenKind.Name && !IsLiteralName(right.Text);
        if (leftIsParameter == rightIsParameter)
        {
            unread ??= leftIsParameter
                ? $"compares the parameters '{left.Text}' and '{right.Text}' with each other, and only a parameter against a literal is read"
                : "compares two literals";
            return null;
        }

        var (name, literal) = leftIsParameter ? (left.Text, right) : (right.Text, left);
        var compared = Compared(name, literal);
        return compared is null || equal.Value ? compared : new Negation(compared);
    }

    private static bool IsLiteralName(string name) => name is "null" or "true" or "false";

    private Node? NotAParameter((TokenKind Kind, string Text) token)
    {
        unread ??= $"carries the literal '{token.Text}' where a condition is expected";
        return null;
    }

    /// <summary>The parameter equal to the literal, by the kind of the literal and what the source states about the parameter.</summary>
    private Node? Compared(string name, (TokenKind Kind, string Text) literal)
    {
        if (!IsBound(name))
        {
            return null;
        }

        switch (literal)
        {
            case (TokenKind.Name, "null"):
                return new NullTest(name);

            case (TokenKind.Name, "true"):
                return Flag(name, set: true);

            case (TokenKind.Name, "false"):
                return Flag(name, set: false);

            case (TokenKind.Text, ""):
                if (ScalarOf(name) is not (ScalarType.String or ScalarType.Char))
                {
                    unread ??= $"compares '{name}' with the empty text, and nothing in the source states that the parameter is a text: OGNL takes the number 0 for equal to '', which no comparison of SQL repeats";
                    return null;
                }

                return new Comparison(name, "+ 'x' = 'x'", "+ 'x' <> 'x'");

            case (TokenKind.Text, _):
                unread ??= $"compares '{name}' with the text '{literal.Text}', which OGNL decides by equals and the database by its collation";
                return null;

            case (TokenKind.Number, _):
                if (ScalarOf(name) is not (ScalarType.Int or ScalarType.Long or ScalarType.Short or ScalarType.Byte))
                {
                    unread ??= $"compares '{name}' with the number {literal.Text}, and nothing in the source states that the parameter is a whole number";
                    return null;
                }

                var number = long.Parse(literal.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
                return new Comparison(name, $"= {number}", $"<> {number}");

            default:
                return NotAParameter(literal);
        }
    }

    private Node? Flag(string name, bool set)
    {
        if (!IsBound(name))
        {
            return null;
        }

        if (ScalarOf(name) is not ScalarType.Bool)
        {
            unread ??= $"reads '{name}' as a flag, and nothing in the source states that the parameter is a boolean: OGNL takes any value for true or false by rules of its own";
            return null;
        }

        return new Comparison(name, set ? "= 1" : "= 0", set ? "<> 1" : "<> 0");
    }

    /// <summary>
    /// Whether the name is a value MyBatis binds to the statement as one value: a plain
    /// name, not MyBatis's own <c>_parameter</c> and <c>_databaseId</c>, and no list a
    /// &lt;foreach&gt; iterates.
    /// </summary>
    private bool IsBound(string name)
    {
        if (name.StartsWith('_'))
        {
            unread ??= $"reads '{name}', a name of MyBatis's own and no parameter of the statement";
            return false;
        }

        if (parameters.TryGetValue(name, out var facts) && facts.IsCollection)
        {
            unread ??= $"tests '{name}', the list a <foreach> binds, which has no single value a condition of SQL could test";
            return false;
        }

        return true;
    }

    private ScalarType? ScalarOf(string name) => parameters.TryGetValue(name, out var facts) ? facts.Scalar : null;

    private abstract record Node
    {
        public abstract string Written(bool holds);
    }

    private sealed record Junction(Node Left, Node Right, bool And) : Node
    {
        public override string Written(bool holds)
            => $"({Left.Written(holds)} {(And == holds ? "AND" : "OR")} {Right.Written(holds)})";
    }

    private sealed record Negation(Node Operand) : Node
    {
        public override string Written(bool holds) => Operand.Written(!holds);
    }

    private sealed record NullTest(string Name) : Node
    {
        public override string Written(bool holds) => $"#{{{Name}}} IS {(holds ? string.Empty : "NOT ")}NULL";
    }

    /// <summary>A comparison OGNL decides false over a null: it holds where the value is there and compares so, and fails where it is null or compares otherwise.</summary>
    private sealed record Comparison(string Name, string Holding, string Failing) : Node
    {
        public override string Written(bool holds)
            => holds
                ? $"(#{{{Name}}} IS NOT NULL AND #{{{Name}}} {Holding})"
                : $"(#{{{Name}}} IS NULL OR #{{{Name}}} {Failing})";
    }
}
