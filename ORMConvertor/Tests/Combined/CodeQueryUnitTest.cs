using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// A query unit in code carries a query for every place where the source hands the framework
/// a query, not for the first one alone (decision 109): every call of Dapper that sends SQL,
/// every createQuery of JPA, every LINQ chain over a query root. Each is read into a builder
/// of its own, so one that the reading refuses refuses itself alone, and each query is named
/// after the method it is handed over in, numbered within a method that hands over several,
/// and by its position in the unit only outside every method (decisions 108, 109 and 258). The unit used to yield its first query and say nothing of the rest.
///
/// What one query is in LINQ is the tree the provider gets. A chain the code keeps in a
/// variable assigned once and continues in another statement is one query with its
/// continuation, read as if written in one expression; a variable assigned more than once
/// makes a query composed at run time, refused by name; and what the code does with rows it
/// has already loaded is no query at all.
/// </summary>
public class CodeQueryUnitTest
{
    private const string Unit = "queries";

    private const string RichSql = "SELECT c.CustomerName FROM Sales.Customers AS c WHERE c.CreditLimit > 2000";
    private const string OrderedSql = "SELECT c.CustomerName FROM Sales.Customers AS c ORDER BY c.CustomerName ASC";

    private static ConversionResult Convert(ORMEnum source, ORMEnum target, ConversionContentType type, string content) =>
        ConversionHandler.Convert(
            source,
            target,
            [
                .. CrossFrameworkInputs.MappingUnits(source),
                new() { ContentType = type, Content = content, Name = Unit },
            ]);

    private static List<string> Methods(ConversionResult result, ConversionContentType artifact) =>
        [.. result.Sources.Where(s => s.ContentType == artifact).Select(s => s.Content)];

    /// <summary>
    /// The records of the query unit alone: without a catalog a Java target refuses the
    /// entity of a Dapper source for want of a key, which is the entity's story.
    /// </summary>
    private static List<ConversionRecord> Failures(ConversionResult result) =>
        [.. result.Records.Where(r => r.Kind == ConversionRecordKind.Failure && r.Unit == Unit)];

    private static string DapperCall(string method, string sql) =>
        $"public object {method}(IDbConnection connection) => connection.Query<Customer>(\"{sql}\").ToList();";

    [Theory]
    [InlineData(ORMEnum.Dapper, ConversionContentType.CSharpQuery, " Rich(IDbConnection connection)", " Ordered(IDbConnection connection)")]
    [InlineData(ORMEnum.EFCore, ConversionContentType.CSharpQuery, " Rich(DbContext ctx)", " Ordered(DbContext ctx)")]
    [InlineData(ORMEnum.Hibernate, ConversionContentType.JavaQuery, " rich(EntityManager em)", " ordered(EntityManager em)")]
    public void EveryDapperCallIsAQueryNamedByItsMethod(ORMEnum target, ConversionContentType artifact, string first, string second)
    {
        var result = Convert(
            ORMEnum.Dapper,
            target,
            ConversionContentType.CSharp,
            DapperCall("Rich", RichSql) + "\n" + DapperCall("Ordered", OrderedSql));

        var methods = Methods(result, artifact);

        Assert.Equal(2, methods.Count);
        Assert.Contains(methods, m => m.Contains(first, StringComparison.Ordinal) && m.Contains("2000", StringComparison.Ordinal));
        Assert.Contains(methods, m => m.Contains(second, StringComparison.Ordinal) && !m.Contains("2000", StringComparison.Ordinal));
        Assert.Empty(Failures(result));
    }

    /// <summary>
    /// The name is given before the reading, to every call: in a method that hands over three,
    /// a call whose SQL is composed at run time keeps its place, the call after it stays the
    /// third, and the record names the query by the name it would have stood under.
    /// </summary>
    [Fact]
    public void ACallThatCannotBeReadKeepsItsNumber()
    {
        var result = Convert(
            ORMEnum.Dapper,
            ORMEnum.Dapper,
            ConversionContentType.CSharp,
            $$"""
            public void Load(IDbConnection connection, string sql)
            {
                var rich = connection.Query<Customer>("{{RichSql}}").ToList();
                var built = connection.Query<Customer>(sql).ToList();
                var ordered = connection.Query<Customer>("{{OrderedSql}}").ToList();
            }
            """);

        var methods = Methods(result, ConversionContentType.CSharpQuery);

        Assert.Equal(2, methods.Count);
        Assert.Contains(methods, m => m.Contains("Load01(IDbConnection connection)", StringComparison.Ordinal));
        Assert.Contains(methods, m => m.Contains("Load03(IDbConnection connection)", StringComparison.Ordinal));

        var unread = Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Incompleteness && r.Unit == Unit);
        Assert.Equal("Load02", unread.Query);
        Assert.Contains("does not pass the SQL as a string literal", unread.Reason, StringComparison.Ordinal);
    }

    /// <summary>
    /// QueryMultiple maps every result set of its text, so the text is a script and each of its
    /// SELECTs is a query, numbered in the order of its method with the calls around it. It used
    /// to be no Dapper call at all: alone in a unit it drew the record that no query was found.
    /// </summary>
    [Fact]
    public void EverySelectOfQueryMultipleIsAQuery()
    {
        var result = Convert(
            ORMEnum.Dapper,
            ORMEnum.Dapper,
            ConversionContentType.CSharp,
            $$"""
            public void Load(IDbConnection connection)
            {
                using var grid = connection.QueryMultiple("{{RichSql}}; {{OrderedSql}}");
                var rich = grid.Read<Customer>().ToList();
                var ordered = grid.Read<Customer>().ToList();
                var all = connection.Query<Customer>("SELECT c.CustomerName FROM Sales.Customers AS c").ToList();
            }
            """);

        var methods = Methods(result, ConversionContentType.CSharpQuery);

        Assert.Equal(3, methods.Count);
        Assert.Contains(methods, m => m.Contains("Load01(", StringComparison.Ordinal) && m.Contains("2000", StringComparison.Ordinal));
        Assert.Contains(methods, m => m.Contains("Load02(", StringComparison.Ordinal) && m.Contains("ORDER BY", StringComparison.Ordinal));
        Assert.Contains(methods, m => m.Contains("Load03(", StringComparison.Ordinal));
        Assert.Empty(Failures(result));
    }

    /// <summary>
    /// Execute is Dapper's call for a command that writes, and the line that refuses a write in
    /// a bare unit refuses it here by name, instead of passing it over. A call is one exchange
    /// with the server, so the write does not refuse the query beside it, as it would in a
    /// script: the translated query carries only its own text.
    /// </summary>
    [Fact]
    public void AWriteBesideAQueryIsRefusedByNameAndAloneRefused()
    {
        var result = Convert(
            ORMEnum.Dapper,
            ORMEnum.Dapper,
            ConversionContentType.CSharp,
            """
            public object Purge(IDbConnection connection)
            {
                connection.Execute("DELETE FROM Sales.Customers WHERE CreditLimit < 0");
                return connection.Query<Customer>("SELECT c.CustomerName FROM Sales.Customers AS c").ToList();
            }
            """);

        var method = Assert.Single(Methods(result, ConversionContentType.CSharpQuery));
        Assert.Contains("Purge02(IDbConnection connection)", method, StringComparison.Ordinal);

        var refused = Assert.Single(Failures(result));
        Assert.Equal("Purge01", refused.Query);
        Assert.Contains("DELETE", refused.Reason, StringComparison.Ordinal);
    }

    /// <summary>
    /// A unit of one call outside every method is neither named nor numbered: nothing names its
    /// query and nothing is to be told from it, so it keeps the fixed name (decision 258).
    /// </summary>
    [Fact]
    public void ASingleCallOutsideAMethodKeepsTheFixedName()
    {
        var result = Convert(ORMEnum.Dapper, ORMEnum.Dapper, ConversionContentType.CSharp, $"var rows = connection.Query<Customer>(\"{RichSql}\").ToList();");

        var method = Assert.Single(Methods(result, ConversionContentType.CSharpQuery));

        Assert.Contains(" Query(IDbConnection connection)", method, StringComparison.Ordinal);
        Assert.All(result.Records, r => Assert.Null(r.Query));
    }

    [Theory]
    [InlineData(ORMEnum.EFCore, "ctx.Customers")]
    [InlineData(ORMEnum.NHibernate, "session.Query<Customer>()")]
    public void EveryLinqChainIsAQueryNamedByItsMethod(ORMEnum source, string queryRoot)
    {
        var result = Convert(
            source,
            ORMEnum.Dapper,
            ConversionContentType.CSharp,
            $$"""
            public object Rich() => {{queryRoot}}.Where(c => c.CreditLimit > 2000).ToList();

            public object Ordered() => {{queryRoot}}.OrderBy(c => c.CustomerName).ToList();
            """);

        var methods = Methods(result, ConversionContentType.CSharpQuery);

        Assert.Equal(2, methods.Count);
        Assert.Contains(methods, m => m.Contains(" Rich(IDbConnection connection)", StringComparison.Ordinal) && m.Contains("2000", StringComparison.Ordinal));
        Assert.Contains(methods, m => m.Contains(" Ordered(IDbConnection connection)", StringComparison.Ordinal) && m.Contains("ORDER BY", StringComparison.Ordinal));
        Assert.Empty(Failures(result));
    }

    /// <summary>A chain in a lambda of another is its subquery, not a query of the unit.</summary>
    [Fact]
    public void ASubqueryIsNoQueryOfTheUnit()
    {
        var result = Convert(
            ORMEnum.EFCore,
            ORMEnum.Dapper,
            ConversionContentType.CSharp,
            "public object AboveAverage() => ctx.Customers.Where(c => c.CreditLimit > ctx.Customers.Average(x => x.CreditLimit)).ToList();");

        var method = Assert.Single(Methods(result, ConversionContentType.CSharpQuery));

        Assert.Contains(" AboveAverage(IDbConnection connection)", method, StringComparison.Ordinal);
        Assert.Contains("AVG(", method, StringComparison.Ordinal);
    }

    /// <summary>
    /// The provider gets one tree from a query kept in a variable and continued in another
    /// statement, so the tool reads that tree: the same artifact as the chain written in one
    /// expression. Until then the kept part went out as the query and the continuation - here
    /// the ordering and the projection - was dropped without a word.
    /// </summary>
    [Theory]
    [InlineData(ORMEnum.EFCore, "ctx.Customers")]
    [InlineData(ORMEnum.NHibernate, "session.Query<Customer>()")]
    public void AQueryContinuedThroughAVariableAssignedOnceIsReadWhole(ORMEnum source, string queryRoot)
    {
        var continued = Convert(
            source,
            ORMEnum.Dapper,
            ConversionContentType.CSharp,
            $$"""
            public object Names()
            {
                var rich = {{queryRoot}}.Where(c => c.CreditLimit > 2000);
                return rich.OrderBy(c => c.CustomerName).Select(c => c.CustomerName).ToList();
            }
            """);

        var written = Convert(
            source,
            ORMEnum.Dapper,
            ConversionContentType.CSharp,
            $"public object Names() => {queryRoot}.Where(c => c.CreditLimit > 2000).OrderBy(c => c.CustomerName).Select(c => c.CustomerName).ToList();");

        var method = Assert.Single(Methods(continued, ConversionContentType.CSharpQuery));

        Assert.Equal(Assert.Single(Methods(written, ConversionContentType.CSharpQuery)), method);
        Assert.Contains("ORDER BY", method, StringComparison.Ordinal);
        Assert.Empty(Failures(continued));
    }

    /// <summary>
    /// A variable continued twice holds the beginning of two queries; one also returned is a
    /// query of its own besides.
    /// </summary>
    [Fact]
    public void EveryContinuationIsAQueryAndAVariableUsedOtherwiseIsOneToo()
    {
        var result = Convert(
            ORMEnum.EFCore,
            ORMEnum.Dapper,
            ConversionContentType.CSharp,
            """
            public object Load()
            {
                var rich = ctx.Customers.Where(c => c.CreditLimit > 2000);
                var ordered = rich.OrderBy(c => c.CustomerName).ToList();
                var named = rich.Select(c => c.CustomerName).ToList();
                return rich;
            }
            """);

        var methods = Methods(result, ConversionContentType.CSharpQuery);

        Assert.Equal(3, methods.Count);
        Assert.All(methods, m => Assert.Contains("2000", m, StringComparison.Ordinal));
        Assert.Contains(methods, m => m.Contains("Load01(", StringComparison.Ordinal) && !m.Contains("ORDER BY", StringComparison.Ordinal));
        Assert.Contains(methods, m => m.Contains("Load02(", StringComparison.Ordinal) && m.Contains("ORDER BY", StringComparison.Ordinal));
        Assert.Empty(Failures(result));
    }

    /// <summary>
    /// After ToList the variable holds rows, and what the code does with them is C# over
    /// objects in memory: the query is the chain that loaded them, and the Select after it is
    /// no part of it.
    /// </summary>
    [Fact]
    public void AVariableThatHoldsLoadedRowsTakesNoContinuation()
    {
        var result = Convert(
            ORMEnum.EFCore,
            ORMEnum.Dapper,
            ConversionContentType.CSharp,
            """
            public object Names()
            {
                var rich = ctx.Customers.Where(c => c.CreditLimit > 2000).ToList();
                return rich.Select(c => c.CustomerName).ToList();
            }
            """);

        var loaded = Convert(
            ORMEnum.EFCore,
            ORMEnum.Dapper,
            ConversionContentType.CSharp,
            "public object Names() => ctx.Customers.Where(c => c.CreditLimit > 2000).ToList();");

        Assert.Equal(
            Assert.Single(Methods(loaded, ConversionContentType.CSharpQuery)),
            Assert.Single(Methods(result, ConversionContentType.CSharpQuery)));
    }

    /// <summary>
    /// A variable whose value a condition chooses between two queries, or that the code
    /// rewrites in a way no filter under a condition stands for, hands the provider a tree
    /// the text does not fix, so the query in it is refused naming the variable, where the
    /// first chain used to go out without the filter. What the text does fix is the next test.
    /// </summary>
    [Theory]
    [InlineData("""
        public object Filtered(bool onlyRich)
        {
            var q = onlyRich ? ctx.Customers.Where(c => c.CreditLimit > 2000) : ctx.Customers.AsQueryable();
            return q.OrderBy(c => c.CustomerName).ToList();
        }
        """)]
    [InlineData("""
        public object Filtered(bool onlyRich)
        {
            var q = ctx.Customers.AsQueryable();
            if (onlyRich) q = q.OrderBy(c => c.CustomerName);
            return q.ToList();
        }
        """)]
    [InlineData("""
        public object Filtered(bool onlyRich)
        {
            var q = ctx.Customers.AsQueryable();
            if (onlyRich) q = q.Where(c => c.CreditLimit > 2000); else q = q.Where(c => c.CreditLimit < 10);
            return q.ToList();
        }
        """)]
    [InlineData("""
        public object Filtered(bool onlyRich)
        {
            var q = ctx.Customers.AsQueryable();
            while (onlyRich) q = q.Where(c => c.CreditLimit > 2000);
            return q.ToList();
        }
        """)]
    public void AQueryComposedAtRunTimeIsRefusedNamingTheVariable(string unit)
    {
        var result = Convert(ORMEnum.EFCore, ORMEnum.Dapper, ConversionContentType.CSharp, unit);

        Assert.Empty(Methods(result, ConversionContentType.CSharpQuery));

        var failures = Failures(result);
        Assert.NotEmpty(failures);
        Assert.All(failures, f => Assert.Contains("variable 'q'", f.Reason, StringComparison.Ordinal));
    }

    /// <summary>
    /// A query composed in a variable by filters under conditions over values (decision 241):
    /// the provider gets one of a family of trees that differ only in which filters they
    /// carry, and the one query that returns the rows of every member carries each filter as
    /// "its condition does not hold, or the predicate does". A value the condition asks for
    /// null is declared nullable; a flag the unit declares as bool needs no test for null.
    /// </summary>
    [Fact]
    public void AQueryComposedByFiltersUnderConditionsIsOneQuery()
    {
        var result = Convert(
            ORMEnum.EFCore,
            ORMEnum.Dapper,
            ConversionContentType.CSharp,
            """
            public object Filtered(decimal? atLeast, bool named, string prefix)
            {
                IQueryable<Customer> q = ctx.Customers;
                if (atLeast != null)
                    q = q.Where(c => c.CreditLimit >= atLeast);
                if (named)
                {
                    q = q.Where(c => c.CustomerName != null);
                }
                if (!string.IsNullOrEmpty(prefix))
                    q = q.Where(c => c.CustomerName.StartsWith(prefix));
                q = q.Where(c => c.CustomerID > 0);
                return q.OrderBy(c => c.CustomerName).ToList();
            }
            """);

        Assert.Empty(Failures(result));

        var method = Assert.Single(Methods(result, ConversionContentType.CSharpQuery));
        Assert.Contains("decimal? atLeast, bool named, string? prefix", method, StringComparison.Ordinal);
        Assert.Contains("(@atLeast IS NULL OR c.CreditLimit >= @atLeast)", method, StringComparison.Ordinal);
        Assert.Contains("(@named <> 1 OR c.CustomerName IS NOT NULL)", method, StringComparison.Ordinal);
        Assert.Contains("(@prefix IS NULL OR @prefix + 'x' = 'x' OR c.CustomerName LIKE", method, StringComparison.Ordinal);
        Assert.Contains("c.CustomerID > 0", method, StringComparison.Ordinal);
        Assert.Contains("ORDER BY c.CustomerName ASC", method, StringComparison.Ordinal);
    }

    /// <summary>
    /// The condition of the if is read only where it is one over the values the caller
    /// supplies that SQL repeats exactly (decision 241). A text compared with a text - C#
    /// by ordinal, the database by its collation -, a call, a value of the row are not, and
    /// the query is then composed at run time as far as the tool can say.
    /// </summary>
    [Theory]
    [InlineData("kind == \"rich\"")]
    [InlineData("Allowed(kind)")]
    [InlineData("kind.StartsWith(\"r\")")]
    public void AConditionThatIsNotOneOverSuppliedValuesRefusesTheQuery(string condition)
    {
        var result = Convert(
            ORMEnum.EFCore,
            ORMEnum.Dapper,
            ConversionContentType.CSharp,
            $$"""
            public object Filtered(string kind)
            {
                IQueryable<Customer> q = ctx.Customers;
                if ({{condition}})
                    q = q.Where(c => c.CreditLimit > 2000);
                return q.ToList();
            }
            """);

        Assert.Empty(Methods(result, ConversionContentType.CSharpQuery));
        var failure = Assert.Single(Failures(result));
        Assert.Contains("is added to the query only if", failure.Reason, StringComparison.Ordinal);
    }

    private static ConversionResult ConvertClass(string content) =>
        ConversionHandler.Convert(ORMEnum.EFCore, ORMEnum.Dapper, [new() { ContentType = ConversionContentType.CSharp, Content = content, Name = Unit }]);

    /// <summary>
    /// A query with no call in it - a root alone, or a variable holding one - kept in such a
    /// variable begins the same query composed at run time and is refused the same way, once
    /// for every value the variable is given. It used to be no place at all: the query vanished
    /// without a word and the class around it came out as an entity.
    /// </summary>
    [Theory]
    [InlineData("IQueryable<Customer> q = ctx.Customers; if (onlyRich) q = q.OrderBy(c => c.CreditLimit); return q.ToList();", 1)]
    [InlineData("IQueryable<Customer> q = (IQueryable<Customer>)ctx.Customers; if (onlyRich) q = q.Take(5); return q.ToList();", 1)]
    [InlineData("IQueryable<Customer> q = onlyRich ? ctx.Customers.Where(c => c.CreditLimit > 2000) : ctx.Customers; return q.OrderBy(c => c.CustomerName).ToList();", 2)]
    [InlineData("var all = ctx.Customers; IQueryable<Customer> q = all; if (onlyRich) q = q.Where(c => c.CreditLimit > 2000); else q = q.Where(c => c.CreditLimit < 5); return q.ToList();", 1)]
    public void ARootAloneComposedAtRunTimeIsRefusedNamingTheVariable(string body, int refusals)
    {
        var result = ConvertClass($$"""
            public class Report(ShopContext ctx)
            {
                public List<Customer> Filtered(bool onlyRich)
                {
                    {{body}}
                }
            }
            """);

        Assert.Empty(Methods(result, ConversionContentType.CSharpQuery));
        Assert.Empty(Methods(result, ConversionContentType.CSharpEntity));

        var failures = Failures(result);
        Assert.Equal(refusals, failures.Count);
        Assert.All(failures, f => Assert.Contains("variable 'q'", f.Reason, StringComparison.Ordinal));
    }

    /// <summary>
    /// A member of a name the unit says nothing of, kept in a variable the code reassigns and
    /// continues by a call that is no step of LINQ, is a list in memory as far as the text
    /// says: no place, no record, and the class around it stays an entity.
    /// </summary>
    [Fact]
    public void ARootKnownByItsPositionContinuedByNoQueryStepIsNoPlace()
    {
        var result = ConvertClass("""
            public class Basket
            {
                public int BasketID { get; set; }

                public List<string> Merge(Request request, List<string> other, bool flag)
                {
                    var items = request.Items;
                    if (flag) items = other;
                    items.Add("x");
                    return items;
                }
            }
            """);

        Assert.Empty(Methods(result, ConversionContentType.CSharpQuery));
        Assert.Contains("class Basket", Assert.Single(Methods(result, ConversionContentType.CSharpEntity)), StringComparison.Ordinal);
        Assert.Empty(Failures(result));
    }

    /// <summary>
    /// A query expression refused for its let clause refuses itself alone, whether the rewrite
    /// stopped inside a chain that is a query of the unit or before the chain began.
    /// </summary>
    [Theory]
    [InlineData("public object Named() => (from c in ctx.Customers let n = c.CustomerName select n).ToList();")]
    [InlineData("public object Named() { var names = from c in ctx.Customers let n = c.CustomerName select n; return names; }")]
    public void AQueryExpressionRefusedForLetRefusesItselfAlone(string refused)
    {
        var result = Convert(
            ORMEnum.EFCore,
            ORMEnum.Dapper,
            ConversionContentType.CSharp,
            "public object Rich() => ctx.Customers.Where(c => c.CreditLimit > 2000).ToList();\n" + refused);

        var method = Assert.Single(Methods(result, ConversionContentType.CSharpQuery));
        Assert.Contains(" Rich(IDbConnection connection)", method, StringComparison.Ordinal);

        var failure = Assert.Single(Failures(result));
        Assert.Equal("Named", failure.Query);
        Assert.Contains("let n", failure.Reason, StringComparison.Ordinal);
    }

    /// <summary>
    /// A member of an element - a lambda parameter, a foreach variable - is a navigation over
    /// objects the code loaded, not a DbSet, even though EF Core's root is recognized by its
    /// shape: read as a query of its own it would claim a query over a table named Lines.
    /// </summary>
    [Theory]
    [InlineData("return rich.Sum(c => c.Lines.Count());")]
    [InlineData("var total = 0; foreach (var c in rich) { total += c.Lines.Count(); } return total;")]
    public void ANavigationOverLoadedRowsIsNoQuery(string walk)
    {
        var result = Convert(
            ORMEnum.EFCore,
            ORMEnum.Dapper,
            ConversionContentType.CSharp,
            $$"""
            public int Lines()
            {
                var rich = ctx.Customers.Where(c => c.CreditLimit > 2000).ToList();
                {{walk}}
            }
            """);

        var method = Assert.Single(Methods(result, ConversionContentType.CSharpQuery));

        Assert.Contains(" Lines(IDbConnection connection)", method, StringComparison.Ordinal);
        Assert.Empty(Failures(result));
    }

    [Theory]
    [InlineData(ORMEnum.EFCore, ConversionContentType.CSharpQuery, " Rich(DbContext ctx)", " Ordered(DbContext ctx)")]
    [InlineData(ORMEnum.Hibernate, ConversionContentType.JavaQuery, " rich(EntityManager em)", " ordered(EntityManager em)")]
    public void EveryCreateQueryIsAQueryNamedByItsMethod(ORMEnum target, ConversionContentType artifact, string first, string second)
    {
        var result = Convert(
            ORMEnum.Hibernate,
            target,
            ConversionContentType.Java,
            """
            public List<Customer> rich(EntityManager em) {
                return em.createQuery("select c from Customer c where c.CreditLimit > 2000", Customer.class).getResultList();
            }

            public List<Customer> ordered(EntityManager em) {
                return em.createQuery("select c from Customer c order by c.CustomerName asc", Customer.class).getResultList();
            }
            """);

        var methods = Methods(result, artifact);

        Assert.Equal(2, methods.Count);
        Assert.Contains(methods, m => m.Contains(first, StringComparison.Ordinal) && m.Contains("2000", StringComparison.Ordinal));
        Assert.Contains(methods, m => m.Contains(second, StringComparison.Ordinal) && !m.Contains("2000", StringComparison.Ordinal));
        Assert.Empty(Failures(result));
    }

    /// <summary>A createQuery composed at run time refuses itself alone and keeps its name.</summary>
    [Fact]
    public void ACreateQueryComposedAtRunTimeKeepsItsName()
    {
        var result = Convert(
            ORMEnum.Hibernate,
            ORMEnum.EFCore,
            ConversionContentType.Java,
            """
            public List<Customer> rich(EntityManager em) {
                return em.createQuery("select c from Customer c where c.CreditLimit > 2000", Customer.class).getResultList();
            }

            public List<Customer> above(EntityManager em, String floor) {
                return em.createQuery("select c from Customer c where c.CreditLimit > " + floor, Customer.class).getResultList();
            }

            public List<Customer> ordered(EntityManager em) {
                return em.createQuery("select c from Customer c order by c.CustomerName asc", Customer.class).getResultList();
            }
            """);

        var methods = Methods(result, ConversionContentType.CSharpQuery);

        Assert.Equal(2, methods.Count);
        Assert.Contains(methods, m => m.Contains(" Rich(DbContext ctx)", StringComparison.Ordinal));
        Assert.Contains(methods, m => m.Contains(" Ordered(DbContext ctx)", StringComparison.Ordinal));

        var unread = Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Incompleteness && r.Unit == Unit);
        Assert.Equal("above", unread.Query);
    }
}
