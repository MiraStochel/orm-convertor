using System.Text.RegularExpressions;
using Tests.Verification;

namespace Tests.EFCore;

/// <summary>
/// What EF Core 10 makes of an aggregate over a whole result written as a query, measured by
/// its own query pipeline without a connection (the third level of decision 027) - the facts
/// the hook <c>WritesAggregateOverWholeResult</c> of the LINQ writer rests on (decision 246).
/// A grouping by a constant alone is GROUP BY over a derived table, which has no row over no
/// rows; followed by <c>DefaultIfEmpty()</c> it is that query left-joined to a source of one
/// row, <c>( SELECT 1 AS empty ) … LEFT JOIN … ON 1 = 1</c>, which has exactly one row
/// whatever the table holds; a member read off the row after it is the column of the joined
/// side, NULL over no rows, and <c>?? 0</c> over it is ISNULL. The aggregates inside are the
/// ones the provider writes over any group (decision 155).
/// </summary>
public class EFCoreWholeResultAggregateProviderTest
{
    private const string Entities = """
        using System.ComponentModel.DataAnnotations;
        using System.ComponentModel.DataAnnotations.Schema;

        namespace Counted;

        [Table("Orders")]
        public class Order
        {
            [Key]
            public int OrderId { get; set; }
            public int CustomerId { get; set; }
            public int? Rating { get; set; }
            public decimal Total { get; set; }
        }
        """;

    private const string Filtered = "ctx.Set<Order>().Where(o => o.CustomerId > 3)";

    private const string OneRow = @"FROM \( SELECT 1 AS empty \) AS \[e\] LEFT JOIN \( SELECT .* GROUP BY \[o0\]\.\[Key\] \) AS \[o1\] ON 1 = 1$";

    /// <summary>The chains and the SQL the provider makes of each, with whitespace collapsed.</summary>
    public static TheoryData<string, string, string> Translated => new()
    {
        { "one group alone", $"{Filtered}.GroupBy(o => 1).Select(g => new {{ N = g.Count() }})", @"^SELECT COUNT\(\*\) AS \[N\] FROM \( SELECT 1 AS \[Key\] FROM \[Orders\] AS \[o\] WHERE \[o\]\.\[CustomerId\] > 3 \) AS \[o0\] GROUP BY \[o0\]\.\[Key\]$" },
        { "one group completed", $"{Filtered}.GroupBy(o => 1).Select(g => new {{ N = (int?)(g.Count()) }}).DefaultIfEmpty().Select(r => new {{ N = r.N ?? 0 }})", @"^SELECT ISNULL\(\[o1\]\.\[N\], 0\) AS \[N\] " + OneRow },
        { "several aggregates", $"{Filtered}.GroupBy(o => 1).Select(g => new {{ N = (int?)(g.Count()), S = (decimal?)g.Sum(o => o.Total), M = (int?)(g.Max(o => o.Rating)) }}).DefaultIfEmpty().Select(r => new {{ N = r.N ?? 0, S = r.S, M = r.M }})", @"^SELECT ISNULL\(\[o1\]\.\[N\], 0\) AS \[N\], \[o1\]\.\[S\], \[o1\]\.\[M\] " + OneRow },
        { "the aggregates inside", $"{Filtered}.GroupBy(o => 1).Select(g => new {{ N = (int?)(g.Count()), S = (decimal?)g.Sum(o => o.Total), M = (int?)(g.Max(o => o.Rating)) }}).DefaultIfEmpty().Select(r => new {{ N = r.N ?? 0, S = r.S, M = r.M }})", @"LEFT JOIN \( SELECT COUNT\(\*\) AS \[N\], COALESCE\(SUM\(\[o0\]\.\[Total\]\), 0\.0\) AS \[S\], MAX\(\[o0\]\.\[Rating\]\) AS \[M\] FROM" },
    };

    [Theory]
    [MemberData(nameof(Translated))]
    public void TheProviderTranslates(string shape, string chain, string hallmark)
    {
        var method = $$"""
            public static IQueryable Query(DbContext ctx)
            {
                return {{chain}};
            }
            """;

        var compiled = GeneratedQueryCompiler.CompileOrFail(
            "EFCoreWholeResult_" + string.Concat(shape.Where(char.IsLetterOrDigit)),
            method,
            [Entities],
            GeneratedQueryCompiler.EFCoreConsumerReferences,
            "using Microsoft.EntityFrameworkCore; using Counted;");

        var sql = Regex.Replace(EFCoreQueryAcceptance.Translate(compiled), @"\s+", " ").Trim();

        Assert.Matches(hallmark, sql);
    }
}
