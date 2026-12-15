using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Tests.Verification;

namespace Tests.EFCore;

/// <summary>
/// What EF Core 10 has for the quarter, the week and the millisecond of the date functions,
/// measured by its own query pipeline without a connection (the third level of decision 027)
/// - the facts the EF Core visitor rests on (decision 247): <c>EF.Functions.DateDiffWeek</c>
/// and <c>DateDiffMillisecond</c> are DATEDIFF with that unit, <c>AddMilliseconds</c> is
/// DATEADD(millisecond, …); the functions of the provider hold no difference in quarters, and
/// <c>DateTime</c> no method that adds weeks or quarters.
/// </summary>
public class EFCoreDateUnitProviderTest
{
    private const string Entities = """
        using System.ComponentModel.DataAnnotations;
        using System.ComponentModel.DataAnnotations.Schema;

        namespace Dated;

        [Table("Orders")]
        public class Order
        {
            [Key]
            public int OrderId { get; set; }
            public DateTime PlacedAt { get; set; }
            public DateTime ShippedAt { get; set; }
        }
        """;

    /// <summary>The chains and the SQL the provider makes of each, with whitespace collapsed.</summary>
    public static TheoryData<string, string, string> Translated => new()
    {
        { "a difference in weeks", "ctx.Set<Order>().Select(o => new { W = EF.Functions.DateDiffWeek(o.PlacedAt, o.ShippedAt) })", @"^SELECT DATEDIFF\(week, \[o\]\.\[PlacedAt\], \[o\]\.\[ShippedAt\]\) AS \[W\] FROM \[Orders\] AS \[o\]$" },
        { "a difference in milliseconds", "ctx.Set<Order>().Select(o => new { M = EF.Functions.DateDiffMillisecond(o.PlacedAt, o.ShippedAt) })", @"^SELECT DATEDIFF\(millisecond, \[o\]\.\[PlacedAt\], \[o\]\.\[ShippedAt\]\) AS \[M\] FROM \[Orders\] AS \[o\]$" },
        { "an addition of milliseconds", "ctx.Set<Order>().Select(o => new { L = o.PlacedAt.AddMilliseconds(250) })", @"^SELECT DATEADD\(millisecond, CAST\(250\.0E0 AS int\), \[o\]\.\[PlacedAt\]\) AS \[L\] FROM \[Orders\] AS \[o\]$" },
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
            "EFCoreDateUnit_" + string.Concat(shape.Where(char.IsLetterOrDigit)),
            method,
            [Entities],
            GeneratedQueryCompiler.EFCoreConsumerReferences,
            "using Microsoft.EntityFrameworkCore; using Dated;");

        var sql = Regex.Replace(EFCoreQueryAcceptance.Translate(compiled), @"\s+", " ").Trim();

        Assert.Matches(hallmark, sql);
    }

    /// <summary>The functions of the SQL Server provider name a difference in weeks and in milliseconds and none in quarters; a moment of .NET adds milliseconds and neither weeks nor quarters.</summary>
    [Fact]
    public void TheProviderHasNoQuarterAndDotNetAddsNeitherWeeksNorQuarters()
    {
        var functions = typeof(SqlServerDbFunctionsExtensions).GetMethods().Select(method => method.Name).ToHashSet(StringComparer.Ordinal);

        Assert.Contains("DateDiffWeek", functions);
        Assert.Contains("DateDiffMillisecond", functions);
        Assert.DoesNotContain(functions, name => name.Contains("Quarter", StringComparison.OrdinalIgnoreCase));

        var moment = typeof(DateTime).GetMethods().Select(method => method.Name).ToHashSet(StringComparer.Ordinal);

        Assert.Contains("AddMilliseconds", moment);
        Assert.DoesNotContain("AddWeeks", moment);
        Assert.DoesNotContain("AddQuarters", moment);
    }
}
