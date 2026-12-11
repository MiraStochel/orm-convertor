using Microsoft.EntityFrameworkCore;

namespace Tests.EFCore;

/// <summary>
/// What EF Core 10.0.10 makes of a NULL in a concatenation and in <c>string.Join</c>, measured
/// by its own query pipeline without a connection (the third level of decision 027) - the fact
/// the reading of both from LINQ rests on (decision 228): the provider keeps what C# computes,
/// a NULL as the empty string, by wrapping every operand that may be NULL in
/// <c>COALESCE(…, N'')</c>, the elements of the list and the list itself too; the same text
/// with the <c>?? ""</c> written out is the same SQL.
/// </summary>
public class EFCoreNullConcatenationProviderTest
{
    public class Person
    {
        public int Id { get; set; }

        public int TeamId { get; set; }

        public string First { get; set; } = "";

        public string? Last { get; set; }
    }

    private sealed class PeopleContext(DbContextOptions<PeopleContext> options) : DbContext(options)
    {
        public DbSet<Person> People => Set<Person>();
    }

    private static PeopleContext Context()
        => new(new DbContextOptionsBuilder<PeopleContext>().UseSqlServer().EnableServiceProviderCaching(false).Options);

    [Fact]
    public void AConcatenationTakesANullAsTheEmptyString()
    {
        using var context = Context();

        var sql = context.People.Select(p => p.First + " " + p.Last).ToQueryString();

        Assert.Contains("[p].[First] + N' ' + COALESCE([p].[Last], N'')", sql, StringComparison.Ordinal);
    }

    [Fact]
    public void TheCoalesceWrittenOutIsTheSameSql()
    {
        using var context = Context();

        var sql = context.People.Select(p => p.First + " " + (p.Last ?? "")).ToQueryString();

        Assert.Contains("[p].[First] + N' ' + COALESCE([p].[Last], N'')", sql, StringComparison.Ordinal);
    }

    [Fact]
    public void AListTakesANullElementAsTheEmptyString()
    {
        using var context = Context();

        var sql = context.People.GroupBy(p => p.TeamId).Select(g => new { g.Key, Names = string.Join(", ", g.Select(p => p.Last)) }).ToQueryString();

        Assert.Contains("COALESCE(STRING_AGG(COALESCE([p].[Last], N''), N', '), N'')", sql, StringComparison.Ordinal);
    }

    [Fact]
    public void AListOverTheCoalesceWrittenOutIsTheSameSql()
    {
        using var context = Context();

        var sql = context.People.GroupBy(p => p.TeamId).Select(g => new { g.Key, Names = string.Join(", ", g.Select(p => p.Last ?? "")) }).ToQueryString();

        Assert.Contains("COALESCE(STRING_AGG(COALESCE([p].[Last], N''), N', '), N'')", sql, StringComparison.Ordinal);
    }
}
