using System.Text.RegularExpressions;
using Tests.Verification;

namespace Tests.EFCore;

/// <summary>
/// What EF Core 10 makes of the parsed constants the LINQ writer gives a date and time with an
/// offset, a GUID and a duration (decision 233), measured by its own query pipeline without a
/// connection (the third level of decision 027): it evaluates the Parse and writes the value
/// into the SQL as a literal, the offset kept. A duration it writes as SQL Server's time, and a
/// duration of a day or more without its days - the reason the spelling of the model takes a
/// duration only under a day.
/// </summary>
public class EFCoreTypedConstantProviderTest
{
    private const string Entities = """
        namespace Typed;

        public class Customer
        {
            public int Id { get; set; }
            public System.DateTimeOffset Stamp { get; set; }
            public System.TimeSpan Elapsed { get; set; }
            public System.Guid Token { get; set; }
            public System.DateTimeOffset? ClosedStamp { get; set; }
        }
        """;

    [Theory]
    [InlineData("c => c.Stamp > DateTimeOffset.Parse(\"2025-03-31 10:20:30 +01:00\")", "WHERE [c].[Stamp] > '2025-03-31T10:20:30.0000000+01:00'")]
    [InlineData("c => c.Token == Guid.Parse(\"6f9619ff-8b86-d011-b42d-00c04fc964ff\")", "WHERE [c].[Token] = '6f9619ff-8b86-d011-b42d-00c04fc964ff'")]
    [InlineData("c => c.Elapsed > TimeSpan.Parse(\"01:30:00\")", "WHERE [c].[Elapsed] > '01:30:00'")]
    [InlineData("c => (c.ClosedStamp ?? DateTimeOffset.Parse(\"2025-03-31 10:20:30 +01:00\")) > c.Stamp", "COALESCE([c].[ClosedStamp], '2025-03-31T10:20:30.0000000+01:00')")]
    public void TheProviderWritesTheParsedConstantAsALiteral(string predicate, string sql)
    {
        Assert.Contains(sql, Translate(predicate), StringComparison.Ordinal);
    }

    [Fact]
    public void ADurationOfADayLosesItsDays()
    {
        Assert.Contains("WHERE [c].[Elapsed] > '01:30:00'", Translate("c => c.Elapsed > TimeSpan.Parse(\"1.01:30:00\")"), StringComparison.Ordinal);
    }

    private static string Translate(string predicate)
    {
        var method = $$"""
            public static IQueryable Query(DbContext ctx)
            {
                return ctx.Set<Customer>().Where({{predicate}}).Select(c => c.Id);
            }
            """;

        var compiled = GeneratedQueryCompiler.CompileOrFail(
            "EFCoreTypedConstant_" + string.Concat(predicate.Where(char.IsLetterOrDigit)),
            method,
            [Entities],
            GeneratedQueryCompiler.EFCoreConsumerReferences,
            "using System; using Microsoft.EntityFrameworkCore; using Typed;");

        return Regex.Replace(EFCoreQueryAcceptance.Translate(compiled), @"\s+", " ").Trim();
    }
}
