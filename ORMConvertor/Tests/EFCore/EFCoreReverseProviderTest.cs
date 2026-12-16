using System.Text.RegularExpressions;
using Tests.Verification;

namespace Tests.EFCore;

/// <summary>
/// What EF Core 10 makes of <c>Reverse()</c>, measured by its own query pipeline without a
/// connection (the third level of decision 027) - the fact the LINQ reading of
/// <c>Reverse()</c> rests on (decision 250). After an ordering the provider inverts every key
/// of it, and a slice after the step takes its rows from the inverted ordering; over rows
/// without an ordering it refuses the query before it runs.
/// </summary>
public class EFCoreReverseProviderTest
{
    private const string Entities = """
        using System.ComponentModel.DataAnnotations;
        using System.ComponentModel.DataAnnotations.Schema;

        namespace Reversed;

        [Table("Products")]
        public class Product
        {
            [Key]
            public int ProductId { get; set; }
            public string Name { get; set; } = "";
            public decimal UnitPrice { get; set; }
        }
        """;

    /// <summary>The chains and the SQL the provider makes of each, with whitespace collapsed.</summary>
    public static TheoryData<string, string, string> Translated => new()
    {
        { "one key", "ctx.Set<Product>().OrderBy(p => p.UnitPrice).Reverse()", @"ORDER BY \[p\]\.\[UnitPrice\] DESC$" },
        { "one key and a slice", "ctx.Set<Product>().OrderBy(p => p.UnitPrice).Reverse().Take(2)", @"SELECT TOP\(@p\) .* ORDER BY \[p\]\.\[UnitPrice\] DESC$" },
        { "two keys", "ctx.Set<Product>().OrderBy(p => p.UnitPrice).ThenByDescending(p => p.Name).Reverse()", @"ORDER BY \[p\]\.\[UnitPrice\] DESC, \[p\]\.\[Name\]$" },
        { "a descending key", "ctx.Set<Product>().OrderByDescending(p => p.UnitPrice).Reverse()", @"ORDER BY \[p\]\.\[UnitPrice\]$" },
        { "twice", "ctx.Set<Product>().OrderBy(p => p.UnitPrice).Reverse().Reverse()", @"ORDER BY \[p\]\.\[UnitPrice\]$" },
        { "a filter after it", "ctx.Set<Product>().OrderBy(p => p.UnitPrice).Reverse().Where(p => p.UnitPrice > 5m)", @"WHERE \[p\]\.\[UnitPrice\] > 5\.0 ORDER BY \[p\]\.\[UnitPrice\] DESC$" },
    };

    [Theory]
    [MemberData(nameof(Translated))]
    public void TheProviderInvertsTheOrdering(string shape, string chain, string hallmark)
    {
        var sql = Regex.Replace(EFCoreQueryAcceptance.Translate(Compile(shape, chain)), @"\s+", " ").Trim();

        Assert.Matches(hallmark, sql);
    }

    /// <summary>The chains the provider refuses before they run, which the reading refuses by name.</summary>
    public static TheoryData<string, string> Refused => new()
    {
        { "without an ordering", "ctx.Set<Product>().Reverse()" },
        { "without an ordering and with a slice", "ctx.Set<Product>().Reverse().Take(2)" },
    };

    [Theory]
    [MemberData(nameof(Refused))]
    public void TheProviderRefuses(string shape, string chain)
    {
        var compiled = Compile(shape, chain);

        Assert.ThrowsAny<Exception>(() => EFCoreQueryAcceptance.Translate(compiled));
    }

    private static byte[] Compile(string shape, string chain)
    {
        var method = $$"""
            public static IQueryable Query(DbContext ctx)
            {
                return {{chain}};
            }
            """;

        return GeneratedQueryCompiler.CompileOrFail(
            "EFCoreReverse_" + string.Concat(shape.Where(char.IsLetterOrDigit)),
            method,
            [Entities],
            GeneratedQueryCompiler.EFCoreConsumerReferences,
            "using Microsoft.EntityFrameworkCore; using Reversed;");
    }
}
