using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using JavaEntityParsing;
using Model.AbstractRepresentation.Enums;
using TransactSql;

namespace MyBatisWrappers;

/// <summary>
/// Turns one MyBatis statement into the plain T-SQL the shared reader takes, in the four
/// steps decision 084 fixed - and refuses it where a step cannot be taken, because the
/// line decision 082 drew is that a foreign language is read by its own tool or not at all,
/// never by a half-written evaluator of our own.
///
/// <list type="number">
/// <item>The static tags expand. &lt;include&gt; inlines the &lt;sql&gt; of the same
/// document with its &lt;property&gt; substitutions, &lt;where&gt; and &lt;set&gt; add
/// their keyword and strip the leading AND/OR or the trailing comma, &lt;trim&gt; does the
/// same by its own attributes. The result is the same text for every set of parameters, so
/// this is an expansion and not a choice.</item>
/// <item>A tag whose expansion an OGNL test decides - &lt;if&gt;, &lt;choose&gt; with its
/// &lt;when&gt; and &lt;otherwise&gt; - makes one statement a family of statements, one
/// member of which has another set of rows than another (decision 053). Where the tag adds
/// a conjunct to the WHERE clause and its test reads only parameters, the family is one
/// statement all the same: the conjunct "the test does not hold, or the condition does"
/// returns the rows of every member (decision 241). Any other use of the tag is a Failure
/// naming it. &lt;bind&gt; branches nothing: the name it binds is a parameter whose value
/// the caller computes, said in a Loss.</item>
/// <item>A &lt;foreach&gt; in the canonical form is one collection parameter: its
/// collection attribute is the parameter's name, its item is used once as #{item}, its
/// open and close are the parentheses and its separator the comma. Any other
/// &lt;foreach&gt; is a Failure saying how it differs.</item>
/// <item>The placeholders are substituted: #{name} becomes @name, which the shared reading
/// has read as a named parameter since decision 083, and ${name} is a Failure, because it
/// substitutes text and not a value.</item>
/// </list>
///
/// One trap is visible only from here and is held as a rule: after the fourth step @name is
/// indistinguishable from an @name that stood in the text before it, which would be a
/// parameter MyBatis never binds translated as one. The check therefore runs over every run
/// of raw text as it arrives, before anything is substituted, because afterwards it cannot
/// be made at all.
/// </summary>
/// <param name="limits">The limits the conversion runs under (decision 194): the statement, with its includes expanded, is held to <see cref="ParseLimits.MaxQueryTextLength"/> while it expands, because a fragment inlined twice doubles with every level of fragments.</param>
internal sealed partial class MyBatisStatementText(
    MyBatisReadingContext context,
    string namespaceName,
    Action<ConversionRecordKind, string, QueryFeature?> report,
    ParseLimits limits)
{
    private static readonly Regex Placeholder = new(@"#\{([^}]*)\}", RegexOptions.CultureInvariant);

    /// <summary>
    /// What the source stated about the statement's parameters, gathered while the text is
    /// read: the scalar from a javaType inside #{}, and the collection flag from a
    /// &lt;foreach&gt;. Handed to <see cref="SqlQueryReader"/> beside the report channel.
    /// </summary>
    public Dictionary<string, SqlParameterFacts> Parameters { get; } = new(StringComparer.Ordinal);

    private bool refused;

    /// <summary>The T-SQL of an XML statement, or null when a step refused it.</summary>
    public string? FromElement(XElement statement)
    {
        ArgumentNullException.ThrowIfNull(statement);

        var sql = new StringBuilder();
        AppendNodes(statement.Nodes(), sql, substitutions: null);

        return Substitute(sql.ToString());
    }

    /// <summary>
    /// The T-SQL of an @Select, or null when it was refused. The annotated form carries no
    /// element to walk: a dynamic tag would have to be wrapped in &lt;script&gt;, which is
    /// XML inside a string inside Java, and that is the form the tool reads out of the
    /// mapper document instead (decision 084).
    /// </summary>
    public string? FromAnnotationText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        if (ScriptTag().Match(text) is { Success: true } script)
        {
            Refuse(
                $"The @Select wraps its statement in '{script.Value}', so its body is a dynamic MyBatis document inside a Java "
                + "string; the tool reads that form out of the XML mapper, not out of an annotation; no artifact was generated.");
            return null;
        }

        CheckForBareParameter(text);

        return Substitute(text);
    }

    /* ---- step 1 to 3: the tags ------------------------------------------------------- */

    private void AppendNodes(IEnumerable<XNode> nodes, StringBuilder sql, IReadOnlyDictionary<string, string>? substitutions)
    {
        foreach (var node in nodes)
        {
            // A refused statement is not expanded further: past the cap of decision 194 every
            // further include would double a text that is already refused.
            if (refused)
            {
                return;
            }

            switch (node)
            {
                case XText text:
                    AppendText(text.Value, sql, substitutions);
                    break;

                case XElement element:
                    AppendElement(element, sql, substitutions);
                    break;
            }
        }
    }

    /// <summary>
    /// A run of the statement's own text. The ${…} of an &lt;include&gt; property is the one
    /// text substitution the tool performs, and it is performed here so that the check for a
    /// bare @parameter sees the text the database would: the fragment's body with the
    /// include's values in it.
    /// </summary>
    private void AppendText(string value, StringBuilder sql, IReadOnlyDictionary<string, string>? substitutions)
    {
        if (substitutions is { Count: > 0 })
        {
            foreach (var (name, replacement) in substitutions)
            {
                value = value.Replace($"${{{name}}}", replacement, StringComparison.Ordinal);
            }
        }

        CheckForBareParameter(value);
        sql.Append(value);
    }

    private void AppendElement(XElement element, StringBuilder sql, IReadOnlyDictionary<string, string>? substitutions)
    {
        switch (element.Name.LocalName)
        {
            case "include":
                AppendInclude(element, sql);
                return;

            case "where":
                AppendTrimmed(element, sql, substitutions, prefix: "WHERE", suffix: null, prefixOverrides: "AND |OR |AND\t|OR\t", suffixOverrides: null, opensWhere: true);
                return;

            case "set":
                AppendTrimmed(element, sql, substitutions, prefix: "SET", suffix: null, prefixOverrides: null, suffixOverrides: ",");
                return;

            case "trim":
                AppendTrimmed(
                    element,
                    sql,
                    substitutions,
                    element.Attribute("prefix")?.Value,
                    element.Attribute("suffix")?.Value,
                    element.Attribute("prefixOverrides")?.Value,
                    element.Attribute("suffixOverrides")?.Value,
                    opensWhere: string.Equals(element.Attribute("prefix")?.Value.Trim(), "WHERE", StringComparison.OrdinalIgnoreCase)
                        && Overrides(element.Attribute("prefixOverrides")?.Value).Any(o => o.TrimEnd().Equals("AND", StringComparison.OrdinalIgnoreCase)));
                return;

            case "foreach":
                AppendForEach(element, sql);
                return;

            // The tags OGNL decides (decision 241). Named one by one rather than caught by a
            // default arm, so that an element nobody has thought about is refused as unknown
            // instead of being taken for one of these.
            case "if":
                AppendIf(element, sql, substitutions);
                return;

            case "choose":
                AppendChoose(element, sql, substitutions);
                return;

            case "bind":
                AppendBind(element);
                return;

            case "when":
            case "otherwise":
                Refuse($"The statement carries <{element.Name.LocalName}> outside a <choose>, where MyBatis reads no such tag; no artifact was generated.");
                return;

            default:
                Refuse(
                    $"The statement carries <{element.Name.LocalName}>, which is no part of the static MyBatis markup the tool expands; "
                    + "no artifact was generated.");
                return;
        }
    }

    private void AppendInclude(XElement include, StringBuilder sql)
    {
        var refId = include.Attribute("refid")?.Value;

        if (string.IsNullOrWhiteSpace(refId))
        {
            Refuse("An <include> states the fragment it inlines in a refid attribute and this one carries none; no artifact was generated.");
            return;
        }

        if (context.FragmentOf(namespaceName, refId) is not { } fragment)
        {
            Refuse(
                $"The <include refid=\"{refId}\"> names a <sql> fragment this document does not declare. The unit of conversion is one "
                + "artifact, so a fragment is looked for nowhere else; no artifact was generated.");
            return;
        }

        // A fragment that includes itself, directly or through others, has no expansion: the
        // text would never end. Held by the fragment rather than by the refid, which may name
        // it qualified or bare.
        if (expanding.Exists(open => ReferenceEquals(open.Fragment, fragment)))
        {
            var cycle = string.Join(" -> ", expanding.SkipWhile(open => !ReferenceEquals(open.Fragment, fragment)).Select(open => open.RefId).Append(refId));
            Refuse($"The <include refid=\"{refId}\"> stands inside the fragment it inlines ({cycle}), so its expansion never ends; no artifact was generated.");
            return;
        }

        var substitutions = include.Elements()
            .Where(e => e.Name.LocalName == "property"
                && e.Attribute("name") is not null
                && e.Attribute("value") is not null)
            .ToDictionary(e => e.Attribute("name")!.Value, e => e.Attribute("value")!.Value, StringComparer.Ordinal);

        expanding.Add((fragment, refId));
        AppendNodes(fragment.Nodes(), sql, substitutions);
        expanding.RemoveAt(expanding.Count - 1);

        // The cap on the text of one query (decision 194), held as the statement expands: a
        // fragment that inlines another twice doubles the text with every level of fragments,
        // and MyBatis itself would expand it to the same length. Checked after every include,
        // so the text is at most one doubling past the cap when it is refused.
        if (!refused && limits.CapsQueryText && sql.Length > limits.MaxQueryTextLength)
        {
            Refuse(QueryTextCap.TextReason($"The statement, with <include refid=\"{refId}\"> expanded,", sql.Length, limits));
        }
    }

    /// <summary>The fragments whose &lt;include&gt; is being expanded, outermost first, each with the refid that named it.</summary>
    private readonly List<(XElement Fragment, string RefId)> expanding = [];

    /// <summary>
    /// &lt;where&gt;, &lt;set&gt; and &lt;trim&gt;, which are one operation with different
    /// attributes. Empty content writes nothing at all, which is what makes the expansion the
    /// same for every set of parameters.
    /// </summary>
    private void AppendTrimmed(
        XElement element,
        StringBuilder sql,
        IReadOnlyDictionary<string, string>? substitutions,
        string? prefix,
        string? suffix,
        string? prefixOverrides,
        string? suffixOverrides,
        bool opensWhere = false)
    {
        var inner = new StringBuilder();
        var enclosingWhere = whereContent;
        whereContent = opensWhere ? inner : null;
        AppendNodes(element.Nodes(), inner, substitutions);
        whereContent = enclosingWhere;

        var body = inner.ToString().Trim();

        foreach (var candidate in Overrides(prefixOverrides))
        {
            if (body.StartsWith(candidate, StringComparison.OrdinalIgnoreCase))
            {
                body = body[candidate.Length..].TrimStart();
                break;
            }
        }

        foreach (var candidate in Overrides(suffixOverrides))
        {
            if (body.EndsWith(candidate, StringComparison.OrdinalIgnoreCase))
            {
                body = body[..^candidate.Length].TrimEnd();
                break;
            }
        }

        if (body.Length == 0)
        {
            return;
        }

        sql.Append('\n');

        if (!string.IsNullOrEmpty(prefix))
        {
            sql.Append(prefix).Append(' ');
        }

        sql.Append(body);

        if (!string.IsNullOrEmpty(suffix))
        {
            sql.Append(' ').Append(suffix);
        }

        sql.Append('\n');
    }

    /* ---- the tags a test decides (decision 241) ---------------------------------------- */

    /// <summary>
    /// The content of the innermost &lt;where&gt; being expanded - or of a &lt;trim&gt; that
    /// writes WHERE and strips a leading AND -, while its direct children are read; null
    /// elsewhere. The first condition there is the one place MyBatis lets a branch begin
    /// without AND.
    /// </summary>
    private StringBuilder? whereContent;

    /// <summary>
    /// &lt;if test&gt; over a condition of the WHERE clause. The statement with the tag is a
    /// family of statements that differ in whether they carry the condition, and the one
    /// statement that returns the rows of every member carries it as "the test does not
    /// hold, or the condition does" - the test read as a condition over the parameters
    /// (<see cref="MyBatisOgnlTest"/>). That is exact for a branch that adds a conjunct:
    /// <c>AND x</c>, where x has no OR outside parentheses, so the parentheses the rewrite
    /// puts around it change no precedence, and without it the text before and after joins
    /// as it does in the member that leaves the branch out. Any other branch - one that
    /// begins with OR, a clause, a column, a join - is refused by name.
    /// </summary>
    private void AppendIf(XElement element, StringBuilder sql, IReadOnlyDictionary<string, string>? substitutions)
    {
        var first = StartsWhere(sql);

        if (ReadBranch(element, substitutions, first) is not { } branch
            || ReadTest(element) is not { } test)
        {
            return;
        }

        sql.Append(branch.Conjoined ? " AND (" : " (").Append(test.Fails).Append(" OR (").Append(branch.Condition).Append("))\n");
    }

    /// <summary>
    /// &lt;choose&gt; over conditions of the WHERE clause: the first &lt;when&gt; whose test
    /// holds contributes its condition, &lt;otherwise&gt; where none does. As one condition
    /// it is the disjunction of the branches, each under its own test and under the failing
    /// of every test before it; without an &lt;otherwise&gt; the last disjunct is the failing
    /// of all, under which MyBatis writes nothing.
    /// </summary>
    private void AppendChoose(XElement element, StringBuilder sql, IReadOnlyDictionary<string, string>? substitutions)
    {
        var first = StartsWhere(sql);

        if (element.Nodes().Any(node => node is XText text && !string.IsNullOrWhiteSpace(text.Value))
            || element.Elements().Any(child => child.Name.LocalName is not ("when" or "otherwise"))
            || !element.Elements().Any(child => child.Name.LocalName == "when")
            || element.Elements().Count(child => child.Name.LocalName == "otherwise") > 1
            || element.Elements().SkipWhile(child => child.Name.LocalName == "when").Skip(1).Any())
        {
            Refuse("The statement carries a <choose> that is not a run of <when> with at most one <otherwise> after them; no artifact was generated.");
            return;
        }

        bool? conjoined = null;
        var before = new List<string>();
        var branches = new List<string>();

        foreach (var child in element.Elements())
        {
            if (ReadBranch(child, substitutions, first) is not { } branch)
            {
                return;
            }

            if (conjoined is { } others && others != branch.Conjoined)
            {
                Refuse("The branches of the <choose> do not all begin alike - some with AND, some without -, so they do not stand for one conjunct of the condition; no artifact was generated.");
                return;
            }

            conjoined = branch.Conjoined;

            if (child.Name.LocalName == "otherwise")
            {
                branches.Add(string.Join(" AND ", before.Append($"({branch.Condition})")));
                before.Clear();
                break;
            }

            if (ReadTest(child) is not { } test)
            {
                return;
            }

            branches.Add(string.Join(" AND ", before.Append(test.Holds).Append($"({branch.Condition})")));
            before.Add(test.Fails);
        }

        if (before.Count > 0)
        {
            branches.Add(string.Join(" AND ", before));
        }

        sql.Append(conjoined == true ? " AND (" : " (").Append(string.Join(" OR ", branches.Select(branch => $"({branch})"))).Append(")\n");
    }

    /// <summary>
    /// &lt;bind name value&gt;: a value MyBatis computes in OGNL before the statement and
    /// binds under the name. It branches nothing - the statement is one - and the name stands
    /// in the text as any placeholder does, so it is read as the parameter it is there; what
    /// is not carried is the computation, which the caller of the generated method takes
    /// over, as the caller of a LINQ query takes over a local the member computed before it.
    /// </summary>
    private void AppendBind(XElement element)
    {
        var name = element.Attribute("name")?.Value.Trim();
        var value = element.Attribute("value")?.Value.Trim();

        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(value))
        {
            Refuse("The statement carries a <bind> without the name or the value it binds; no artifact was generated.");
            return;
        }

        // What the source stated about a parameter of the same name does not hold for the
        // value bound over it.
        Parameters.Remove(name);

        report(
            ConversionRecordKind.Loss,
            $"The statement binds '{name}' to the value of the OGNL expression '{value}', which MyBatis computes before the statement; "
            + "the generated method takes it as a parameter, so its caller computes the value.",
            QueryFeature.QueryParameter);
    }

    private bool StartsWhere(StringBuilder sql)
        => ReferenceEquals(sql, whereContent) && sql.ToString().Trim().Length == 0;

    private MyBatisOgnlTest.Condition? ReadTest(XElement element)
    {
        var tag = element.Name.LocalName;
        var test = element.Attribute("test")?.Value;

        if (string.IsNullOrWhiteSpace(test))
        {
            Refuse($"The statement carries <{tag}> without the test that decides it; no artifact was generated.");
            return null;
        }

        if (MyBatisOgnlTest.Read(test, Parameters, out var unread) is { } condition)
        {
            return condition;
        }

        Refuse(
            $"The statement carries <{tag} test=\"{test}\">, whose test {unread}; the branch could not be written as a condition of "
            + "one statement, and a single member of the family would return other rows; no artifact was generated.");
        return null;
    }

    /// <summary>
    /// The text of a branch as the conjunct it adds: with the AND it begins with, or without
    /// one where it is the first condition of a &lt;where&gt;. Null, refused by name, for a
    /// branch that is anything else.
    /// </summary>
    private (bool Conjoined, string Condition)? ReadBranch(XElement element, IReadOnlyDictionary<string, string>? substitutions, bool startsWhere)
    {
        var tag = element.Name.LocalName;
        var inner = new StringBuilder();
        var enclosingWhere = whereContent;
        whereContent = null;
        AppendNodes(element.Nodes(), inner, substitutions);
        whereContent = enclosingWhere;

        if (refused)
        {
            return null;
        }

        var text = inner.ToString().Trim();
        var leading = LeadingJunction().Match(text);
        var conjoined = leading.Success && leading.Groups[1].Value.Equals("AND", StringComparison.OrdinalIgnoreCase);
        var condition = leading.Success ? text[leading.Length..].Trim() : text;

        string? why = null;
        if (leading.Success && !conjoined)
        {
            why = "begins with OR: without the branch the condition after it joins what stands before it, which no single condition repeats";
        }
        else if (!leading.Success && !startsWhere)
        {
            why = "does not begin with AND and is not the first condition of a <where>, so it stands for a part of the statement that a condition cannot stand for";
        }
        else if (condition.Length == 0)
        {
            why = "carries no condition";
        }
        else if (!IsOneConjunct(condition))
        {
            why = "carries an OR outside parentheses, or parentheses that do not pair, so it is not one conjunct the rest of the condition could take or leave";
        }

        if (why is not null)
        {
            Refuse(
                $"The statement carries <{tag}>, whose branch '{Shortened(text)}' {why}; the statement is a family of statements "
                + "and a single member of it would return other rows; no artifact was generated.");
            return null;
        }

        return (conjoined, condition);
    }

    private static string Shortened(string text)
    {
        var line = WhiteSpace().Replace(text, " ");
        return line.Length <= 60 ? line : line[..57] + "...";
    }

    /// <summary>
    /// Whether the text pairs its parentheses and carries no OR outside them and outside its
    /// string literals - so that, in parentheses of its own, it is the same condition it is
    /// as the tail of a conjunction. Whether it is a condition at all is the shared reader's
    /// to say, over the whole statement.
    /// </summary>
    private static bool IsOneConjunct(string condition)
    {
        var depth = 0;
        var inText = false;

        for (var i = 0; i < condition.Length; i++)
        {
            var c = condition[i];
            if (c == '\'')
            {
                inText = !inText;
            }
            else if (inText)
            {
                continue;
            }
            else if (c == '(')
            {
                depth++;
            }
            else if (c == ')')
            {
                if (--depth < 0)
                {
                    return false;
                }
            }
            else if (depth == 0
                && (c is 'O' or 'o')
                && i + 1 < condition.Length
                && condition[i + 1] is 'R' or 'r'
                && (i == 0 || !IsWordCharacter(condition[i - 1]))
                && (i + 2 == condition.Length || !IsWordCharacter(condition[i + 2])))
            {
                return false;
            }
        }

        return depth == 0 && !inText;
    }

    private static bool IsWordCharacter(char c) => char.IsLetterOrDigit(c) || c is '_' or '@' or '#' or '$';

    [GeneratedRegex(@"^(AND|OR)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex LeadingJunction();

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant)]
    private static partial Regex WhiteSpace();

    /// <summary>
    /// The overrides of a trim, which MyBatis writes pipe-separated. A trailing space in one
    /// of them is meaningful - "AND " must not strip the AND of ANDROID - so only the empty
    /// entries are dropped.
    /// </summary>
    private static IEnumerable<string> Overrides(string? overrides)
        => string.IsNullOrEmpty(overrides)
            ? []
            : overrides.Split('|').Where(o => o.Length > 0);

    /// <summary>
    /// A &lt;foreach&gt; in the canonical form is one collection parameter (decisions 074
    /// and 083) and the whole tag is replaced by it. Canonical means: the collection names
    /// the parameter, the item is used exactly once as #{item}, the parentheses are the open
    /// and close, and the separator is the comma. Anything else is refused saying what
    /// differs, because MyBatis would then write a text the representation cannot state.
    /// </summary>
    private void AppendForEach(XElement element, StringBuilder sql)
    {
        var collection = element.Attribute("collection")?.Value?.Trim();
        var item = element.Attribute("item")?.Value?.Trim();
        var open = element.Attribute("open")?.Value?.Trim();
        var close = element.Attribute("close")?.Value?.Trim();
        var separator = element.Attribute("separator")?.Value?.Trim();
        var body = string.Concat(element.Nodes().OfType<XText>().Select(t => t.Value)).Trim();

        string? differs = null;

        if (string.IsNullOrEmpty(collection))
        {
            differs = "it states no collection, so the parameter it binds has no name";
        }
        else if (string.IsNullOrEmpty(item))
        {
            differs = "it states no item";
        }
        else if (element.Elements().Any())
        {
            differs = $"its body carries <{element.Elements().First().Name.LocalName}> rather than the item alone";
        }
        else if (body != $"#{{{item}}}")
        {
            differs = $"its body is '{body}' rather than the item alone, '#{{{item}}}'";
        }
        else if (open != "(" || close != ")")
        {
            differs = $"it opens with '{open}' and closes with '{close}' rather than with parentheses";
        }
        else if (separator != ",")
        {
            differs = $"it separates the items with '{separator}' rather than with a comma";
        }
        else if (element.Attribute("index") is not null)
        {
            differs = "it states an index, whose value the representation does not carry";
        }

        if (differs is not null)
        {
            Refuse(
                $"The <foreach> is not the canonical list of bound values - {differs} - so it is not a collection parameter and its "
                + "text cannot be stated; no artifact was generated.",
                QueryFeature.QueryParameter);
            return;
        }

        // The whole tag becomes the one parameter. Its collectionness is a fact of the source
        // that the grammar could not see - to T-SQL this is a one-element list of values - so
        // it travels to the shared reader beside the text (decision 084).
        Parameters[collection!] = Parameters.TryGetValue(collection!, out var stated)
            ? stated with { IsCollection = true }
            : new SqlParameterFacts(IsCollection: true);

        // Written with the parentheses the tag itself opens and closes, because T-SQL has no
        // syntax for a bare parameter after IN: to the grammar this is a one-element list of
        // values, and that it is a whole list is what the facts above say (decision 084).
        sql.Append("(@").Append(collection).Append(')');
    }

    /* ---- step 4: the placeholders ---------------------------------------------------- */

    private string? Substitute(string text)
    {
        // JDBC's escape for a procedure call, the form a CALLABLE statement is written in. It
        // is not T-SQL and the grammar must not be taught it (decision 082), so it is refused
        // by name rather than failing as a syntax error at its first character - the same
        // courtesy NHibernate's {alias} placeholders get.
        if (JdbcCall().Match(text) is { Success: true } call)
        {
            Refuse(
                $"The statement is written in JDBC's call escape '{call.Value.Trim()} …}}', a call of a stored procedure rather "
                + "than a query that reads; the tool translates queries that read, so no artifact was generated.");
            return null;
        }

        if (text.Contains("${", StringComparison.Ordinal))
        {
            Refuse(
                "The statement carries a ${…} placeholder, which substitutes text into the query rather than binding a value, so it "
                + "can change the tables, the columns or whole clauses the query names; no artifact was generated.",
                QueryFeature.QueryParameter);
        }

        // A dotted alias in quotes - AS "product.productId" - is MyBatis's instruction to its
        // auto-mapping to fill the nested property product.productId of the result. The query
        // representation carries the name alone, a SQL target writes it delimited and a
        // target over members refuses it; the nesting is what is lost, and it is said here,
        // where the name is still MyBatis's.
        foreach (Match nested in NestedAlias().Matches(text))
        {
            report(
                ConversionRecordKind.Loss,
                $"The alias \"{nested.Groups[1].Value}\" tells MyBatis to map the column into the nested property '{nested.Groups[1].Value}' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
                QueryFeature.Projection);
        }

        var substituted = Placeholder.Replace(text, match => ReadPlaceholder(match.Groups[1].Value) ?? match.Value);

        return refused ? null : substituted;
    }

    [GeneratedRegex(@"\bAS\s+""([^""]+\.[^""]+)""", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex NestedAlias();

    /// <summary>
    /// One #{…}: the property it binds, and the attributes beside it. javaType is the stated
    /// scalar of the parameter, the one branch decision 083 described and nobody filled; the
    /// rest - jdbcType, typeHandler, mode - have no place in the representation and are
    /// dropped with a record.
    /// </summary>
    private string? ReadPlaceholder(string content)
    {
        var parts = content.Split(',');
        var property = parts[0].Trim();

        if (property.Length == 0)
        {
            Refuse("The statement carries an empty #{} placeholder; no artifact was generated.", QueryFeature.QueryParameter);
            return null;
        }

        if (property.Contains('.', StringComparison.Ordinal))
        {
            Refuse(
                $"The placeholder '#{{{property}}}' is a path into a parameter object, and the representation carries neither the "
                + "object nor what the path means; no artifact was generated.",
                QueryFeature.QueryParameter);
            return null;
        }

        ScalarType? scalar = null;

        foreach (var attribute in parts.Skip(1))
        {
            var pair = attribute.Split('=', 2);
            if (pair.Length != 2)
            {
                continue;
            }

            var key = pair[0].Trim();
            var value = pair[1].Trim();

            if (key == "javaType")
            {
                var langType = JavaTypeConvertor.FromString(value);
                if (langType.Category == LangTypeCategory.Scalar)
                {
                    scalar = langType.ScalarType;
                }
                else
                {
                    report(
                        ConversionRecordKind.Loss,
                        $"The placeholder '#{{{property}}}' states javaType '{value}', which is no scalar of the type vocabulary; "
                        + "the scalar of the parameter is derived from what it is compared against instead.",
                        QueryFeature.QueryParameter);
                }

                continue;
            }

            report(
                ConversionRecordKind.Loss,
                $"The placeholder '#{{{property}}}' states {key} '{value}', which is how MyBatis binds the value rather than what the "
                + "value is; the representation has no place for it and it was dropped.",
                QueryFeature.QueryParameter);
        }

        if (scalar is not null)
        {
            Parameters[property] = Parameters.TryGetValue(property, out var stated)
                ? stated with { Scalar = scalar }
                : new SqlParameterFacts(scalar);
        }

        return $"@{property}";
    }

    /* ---- the trap ------------------------------------------------------------------- */

    /// <summary>
    /// An identifier introduced by @ in the source text. After the substitution of step four
    /// it would be indistinguishable from a MyBatis placeholder, so the source is refused
    /// naming it - MyBatis binds nothing of the kind, and translating it as a parameter would
    /// put a value into the query the source never left open.
    /// </summary>
    private void CheckForBareParameter(string text)
    {
        foreach (Match match in BareParameter().Matches(text))
        {
            if (InsideStringLiteral(text, match.Index))
            {
                continue;
            }

            Refuse(
                $"The statement's SQL already contains '{match.Value}', an identifier introduced by @, which MyBatis binds to nothing "
                + "and which the placeholders of the mapper become; no artifact was generated.",
                QueryFeature.QueryParameter);
            return;
        }
    }

    /// <summary>
    /// Whether the position falls inside a single-quoted literal of the run. Approximate by
    /// construction - a literal that a tag interrupts is two runs - and deliberately so: the
    /// check exists to spare an ordinary string that happens to hold an @, not to parse SQL,
    /// which is the shared reader's work.
    /// </summary>
    private static bool InsideStringLiteral(string text, int position)
    {
        var inside = false;

        for (var i = 0; i < position && i < text.Length; i++)
        {
            if (text[i] == '\'')
            {
                inside = !inside;
            }
        }

        return inside;
    }

    private void Refuse(string reason, QueryFeature? feature = null)
    {
        refused = true;
        report(ConversionRecordKind.Failure, reason, feature);
    }

    [GeneratedRegex(@"@[A-Za-z_][A-Za-z0-9_]*", RegexOptions.CultureInvariant)]
    private static partial Regex BareParameter();

    [GeneratedRegex(@"<\s*script\b[^>]*>", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
    private static partial Regex ScriptTag();

    [GeneratedRegex(@"^\s*\{\s*(\?\s*=\s*)?call\b", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
    private static partial Regex JdbcCall();
}
