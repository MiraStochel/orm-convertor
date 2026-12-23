using System.Text.RegularExpressions;
using Model;
using OrmConvertor;
using Tests.Verification;

namespace Tests.EFCore;

/// <summary>
/// What EF Core 10.0.10 makes of a null test inside a correlated SelectMany - the shape the
/// LINQ writer gives a join whose condition is more than equalities (decision 113) -, measured
/// by its own query pipeline without a connection. A test of the outer value of a comparison is
/// left out of the join, while the comparison still pairs a NULL with a NULL; a test of the
/// joined value and one written as a conditional stay. The writer relies on both
/// (decision 156, <c>LinqQueryVisitor.DropsOuterNullTestOfCorrelatedJoin</c>).
/// </summary>
public class EFCoreCorrelatedJoinNullTestProviderTest
{
    private const string Entities = """
        using System;
        using System.ComponentModel.DataAnnotations;
        using System.ComponentModel.DataAnnotations.Schema;

        namespace Correlated;

        [Table("Lefts")]
        public class Left
        {
            [Key]
            public int Id { get; set; }
            public int? K { get; set; }
            public DateTime D { get; set; }
        }

        [Table("Rights")]
        public class Right
        {
            [Key]
            public int Id { get; set; }
            public int? K { get; set; }
            public DateTime D { get; set; }
        }
        """;

    private static string Chain(string predicate) =>
        $"ctx.Set<Left>().SelectMany(l => ctx.Set<Right>().Where(r => {predicate}).DefaultIfEmpty(), (l, r) => new {{ l, r }}).Select(t => new {{ t.l.Id, Found = (int?)t.r.Id }})";

    [Theory]
    [InlineData("l.K == r.K && l.K != null && l.D > r.D", false)]
    [InlineData("l.K != r.K && l.K != null && r.K != null", false)]
    [InlineData("l.K != r.K && (l.K != null ? true : false) && r.K != null", true)]
    public void ATestOfTheOuterValueStaysOnlyAsAConditional(string predicate, bool stays)
    {
        var sql = Translate(predicate);

        // The compensation of a comparison names the test too, so the lost one is told by the
        // conjunct of its own.
        Assert.Equal(stays, Regex.IsMatch(sql, @"CASE WHEN \[l\]\.\[K\] IS NOT NULL"));
        Assert.Equal(!stays, sql.Contains("LEFT JOIN", StringComparison.Ordinal));
        Assert.DoesNotMatch(@"AND \[l\]\.\[K\] IS NOT NULL( AND|$)", sql);
    }

    [Fact]
    public void ATestOfTheJoinedValueStays()
        => Assert.Matches(@"LEFT JOIN \( SELECT .* WHERE \[r\]\.\[K\] IS NOT NULL \) AS \[r0\] ON", Translate("l.K == r.K && r.K != null && l.D > r.D"));

    [Fact]
    public void TheWriterTestsTheJoinedValueOfAnEquality()
    {
        var chain = Written("=");

        Assert.Contains("t.K == r.K && r.K != null", chain.Replace("l.K", "t.K", StringComparison.Ordinal), StringComparison.Ordinal);
    }

    [Fact]
    public void TheWriterTestsTheOuterValueOfAnInequalityAsAConditional()
        => Assert.Contains("(l.K != null ? true : false) && r.K != null", Written("<>"), StringComparison.Ordinal);

    private static string Written(string op)
    {
        var result = ConversionHandler.Convert(ORMEnum.Dapper, ORMEnum.EFCore,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = "public class Left { public int Id { get; set; } public int? K { get; set; } public DateTime D { get; set; } }" },
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = "public class Right { public int Id { get; set; } public int? K { get; set; } public DateTime D { get; set; } }" },
            new ConversionSource { ContentType = ConversionContentType.SqlQuery, Content = $"SELECT l.Id, r.Id AS Found FROM Lefts l LEFT JOIN Rights r ON l.K {op} r.K AND l.D > r.D" },
        ]);

        return result.Sources.Single(source => source.ContentType == ConversionContentType.CSharpQuery).Content;
    }

    private static string Translate(string predicate)
    {
        var compiled = GeneratedQueryCompiler.CompileOrFail(
            "EFCoreCorrelatedJoin_" + string.Concat(predicate.Where(char.IsLetterOrDigit)),
            $$"""
            public static IQueryable Query(DbContext ctx)
            {
                return {{Chain(predicate)}};
            }
            """,
            [Entities],
            GeneratedQueryCompiler.EFCoreConsumerReferences,
            "using Microsoft.EntityFrameworkCore; using Correlated;");

        return Regex.Replace(EFCoreQueryAcceptance.Translate(compiled), @"\s+", " ").Trim();
    }
}
