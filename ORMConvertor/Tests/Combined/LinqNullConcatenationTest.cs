using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// C# takes a null in a concatenation of text and in <c>string.Join</c> as the empty string,
/// where SQL, HQL and JPQL make the text NULL and leave the element out; EF Core keeps what C#
/// computes (<c>EFCoreNullConcatenationProviderTest</c>). The LINQ reading therefore reads a
/// value that may be NULL as <c>COALESCE(value, '')</c> (decision 228), so every target
/// computes the value of the source and no record about a difference is left: a column that
/// holds no NULL, a literal, a parameter and a value a null guard tests stand as they are, and
/// a column that is not text and may be NULL has no such reading and is not read.
/// </summary>
public class LinqNullConcatenationTest
{
    private const string Model = """
        using System.Collections.Generic;
        using Microsoft.EntityFrameworkCore;

        namespace Shop;

        public class Customer
        {
            public int Id { get; set; }
            public int TeamId { get; set; }
            public string First { get; set; } = "";
            public string? Last { get; set; }
            public int? Rating { get; set; }
        }

        public class ShopContext : DbContext
        {
            public DbSet<Customer> Customers { get; set; } = null!;
        }
        """;

    private static ConversionResult Convert(string query, ORMEnum target = ORMEnum.Dapper)
        => ConversionHandler.Convert(ORMEnum.EFCore, target,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = Model, Name = "Model.cs" },
            new ConversionSource
            {
                ContentType = ConversionContentType.CSharp,
                Name = "Queries.cs",
                Content = $$"""
                    using System.Linq;

                    namespace Shop;

                    public static class Queries
                    {
                        public static object Query(ShopContext ctx, string name) => {{query}};
                    }
                    """,
            },
        ]);

    private static string Sql(ConversionResult result)
        => Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.SqlQuery).Content;

    private static void AssertNothingLostOrRefused(ConversionResult result)
        => Assert.DoesNotContain(result.Records, r => r.Query is not null && r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Loss);

    [Theory]
    [InlineData("ctx.Customers.Select(c => new { c.Id, Name = c.First + \" \" + c.Last }).ToList()", "c.First + ' ' + COALESCE(c.Last, '') AS Name")]
    [InlineData("ctx.Customers.Select(c => new { c.Id, Name = c.First + c.Last }).ToList()", "c.First + COALESCE(c.Last, '') AS Name")]
    [InlineData("ctx.Customers.Select(c => new { c.Id, Name = string.Concat(c.Last, \", \", c.First) }).ToList()", "COALESCE(c.Last, '') + ', ' + c.First AS Name")]
    [InlineData("ctx.Customers.Select(c => new { c.Id, Name = c.First + name }).ToList()", "c.First + @name AS Name")]
    [InlineData("ctx.Customers.Where(c => c.First + \" \" + c.Last == name).Select(c => new { c.Id }).ToList()", "WHERE c.First + ' ' + COALESCE(c.Last, '') = @name")]
    public void AValueThatMayBeNullIsConcatenatedAsTheEmptyString(string query, string hallmark)
    {
        var result = Convert(query);

        AssertNothingLostOrRefused(result);
        Assert.Contains(hallmark, Sql(result), StringComparison.Ordinal);
    }

    [Fact]
    public void AValueANullGuardTestsStandsAsItIs()
    {
        var result = Convert("ctx.Customers.Select(c => new { c.Id, Name = c.Last == null ? null : c.First + \" \" + c.Last }).ToList()");

        AssertNothingLostOrRefused(result);
        Assert.Contains("c.First + ' ' + c.Last AS Name", Sql(result), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("ctx.Customers.GroupBy(c => c.TeamId).Select(g => new { g.Key, Names = string.Join(\", \", g.OrderBy(c => c.Id).Select(c => c.Last)) }).ToList()", "STRING_AGG(COALESCE(c.Last, ''), ', ') WITHIN GROUP (ORDER BY c.Id ASC) AS Names")]
    [InlineData("ctx.Customers.GroupBy(c => c.TeamId).Select(g => new { g.Key, Names = string.Join(\", \", g.Select(c => c.First)) }).ToList()", "STRING_AGG(c.First, ', ') AS Names")]
    public void AListJoinsAnElementThatMayBeNullAsTheEmptyString(string query, string hallmark)
    {
        var result = Convert(query);

        AssertNothingLostOrRefused(result);
        Assert.Contains(hallmark, Sql(result), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("ctx.Customers.Select(c => new { c.Id, Name = c.First + \" \" + c.Last }).ToList()", "c.First + \" \" + (c.Last ?? \"\")")]
    [InlineData("ctx.Customers.Select(c => new { c.Id, Name = c.Last == null ? null : c.First + \" \" + c.Last }).ToList()", "(c.Last == null ? null : c.First + \" \" + c.Last)")]
    [InlineData("ctx.Customers.GroupBy(c => c.TeamId).Select(g => new { g.Key, Names = string.Join(\", \", g.Select(c => c.Last)) }).ToList()", "string.Join(\", \", g.Select(c => (c.Last ?? \"\")))")]
    public void BackIntoLinqTheEmptyStringIsWrittenOut(string query, string hallmark)
    {
        var result = Convert(query, ORMEnum.EFCore);

        AssertNothingLostOrRefused(result);
        Assert.Contains(result.Sources, s => s.Content.Contains(hallmark, StringComparison.Ordinal));
    }

    /// <summary>
    /// The provider of NHibernate computes the projection of the query on the client, as C#
    /// does, and hands a concatenation in a filter to the database as it stands
    /// (<c>NHibernateLinqProviderTest</c>); and what a column holds it reads from the mapping
    /// alone, so a text property the mapping does not declare not-null may hold NULL.
    /// </summary>
    [Fact]
    public void FromNHibernateOnlyTheProjectionConcatenatesAsCSharpDoes()
    {
        const string classes = """
            namespace Shop;

            public class Customer
            {
                public virtual int Id { get; set; }
                public virtual string First { get; set; }
                public virtual string Last { get; set; }
            }
            """;
        const string mapping = """
            <?xml version="1.0" encoding="utf-8" ?>
            <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" assembly="Shop">
              <class name="Customer" table="Customers">
                <id name="Id" type="Int32"><generator class="assigned" /></id>
                <property name="First" type="String" not-null="true" />
                <property name="Last" type="String" />
              </class>
            </hibernate-mapping>
            """;
        const string query = """
            using System.Linq;
            using NHibernate;
            using NHibernate.Linq;

            namespace Shop;

            public static class Queries
            {
                public static object Query(ISession session, string name)
                    => session.Query<Customer>().Where(c => c.First + " " + c.Last == name).Select(c => new { c.Id, Name = c.First + " " + c.Last }).ToList();
            }
            """;

        var result = ConversionHandler.Convert(ORMEnum.NHibernate, ORMEnum.Dapper,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = classes, Name = "Customer.cs" },
            new ConversionSource { ContentType = ConversionContentType.XML, Content = mapping, Name = "Customer.hbm.xml" },
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = query, Name = "Queries.cs" },
        ]);

        AssertNothingLostOrRefused(result);
        var sql = Sql(result);
        Assert.Contains("c.First + ' ' + COALESCE(c.Last, '') AS Name", sql, StringComparison.Ordinal);
        Assert.Contains("WHERE c.First + ' ' + c.Last = @name", sql, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("ctx.Customers.Where(c => c.First + c.Rating == name).Select(c => new { c.Id }).ToList()", "a concatenation of 'c.Rating', which is not text and may be NULL")]
    [InlineData("ctx.Customers.GroupBy(c => c.TeamId).Where(g => string.Join(\",\", g.Select(c => c.Rating)) == name).Select(g => new { g.Key }).ToList()", "which may be NULL and is not text")]
    public void AValueThatIsNotTextAndMayBeNullIsNotRead(string query, string reason)
    {
        var result = Convert(query);

        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Failure && r.Reason.Contains(reason, StringComparison.Ordinal));
        Assert.DoesNotContain(result.Sources, s => s.ContentType == ConversionContentType.SqlQuery);
    }
}
