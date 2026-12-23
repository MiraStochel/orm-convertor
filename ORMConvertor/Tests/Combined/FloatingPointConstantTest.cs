using AbstractWrappers;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// A floating-point constant goes out the way SQL Server reads it as a float (decision 265).
/// C#'s <c>2.0</c> reaches the model as the double <c>2</c>: written bare it is a whole number
/// over which SQL cuts a quotient off, and <c>1.5</c> written bare is a decimal. T-SQL and JPQL
/// write the exponent, HQL of NHibernate, which reads none, a conversion. Reading JPQL, a
/// number with a fraction is what the source's implementation computes it as. What the
/// implementations do is measured by the Java suite's DecimalLiteralClaimsTest and by
/// <c>NHibernateHqlProviderTest</c>.
/// </summary>
public class FloatingPointConstantTest
{
    private const string Entity = """
        [Table("Items")]
        public class Item
        {
            [Key] public int Id { get; set; }
            public int Up { get; set; }
            public decimal Price { get; set; }
            public double Rate { get; set; }
        }
        """;

    private const string JavaEntity = """
        import jakarta.persistence.*;
        import java.math.BigDecimal;

        @Entity
        @Table(name = "Items")
        public class Item {
            @Id @Column(name = "Id") private Integer id;
            @Column(name = "Up") private Integer up;
            @Column(name = "Price") private BigDecimal price;
            @Column(name = "Rate") private Double rate;
        }
        """;

    private static string Query(ORMEnum source, ORMEnum target, ConversionContentType entityType, string entity, ConversionContentType queryType, string query, ConversionContentType artifact)
    {
        var result = ConversionHandler.Convert(source, target,
        [
            new ConversionSource { ContentType = entityType, Content = entity },
            new ConversionSource { ContentType = queryType, Content = query },
        ]);

        Assert.DoesNotContain(result.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback);
        return result.Sources.Single(s => s.ContentType == artifact).Content;
    }

    [Theory]
    [InlineData(ORMEnum.Dapper, ConversionContentType.SqlQuery, "i.Up / 2E0 AS Half", "i.Rate * 1.5E0 > 3")]
    [InlineData(ORMEnum.Hibernate, ConversionContentType.JpqlQuery, "i.Up / 2E0 as Half", "i.Rate * 1.5E0 > 3")]
    [InlineData(ORMEnum.EclipseLink, ConversionContentType.JpqlQuery, "i.Up / 2E0 as Half", "i.Rate * 1.5E0 > 3")]
    [InlineData(ORMEnum.NHibernate, ConversionContentType.HqlQuery, "i.Up / cast(2 as double) as Half", "i.Rate * cast(1.5 as double) > 3")]
    public void ADoubleOfLinqStaysAFloat(ORMEnum target, ConversionContentType artifact, string quotient, string condition)
    {
        var text = Query(ORMEnum.EFCore, target, ConversionContentType.CSharp, Entity, ConversionContentType.CSharp,
            "public static object Q(DbContext ctx) => ctx.Set<Item>().Where(i => i.Rate * 1.5 > 3).Select(i => new { i.Id, Half = i.Up / 2.0 }).ToList();", artifact);

        Assert.Contains(quotient, text, StringComparison.Ordinal);
        Assert.Contains(condition, text, StringComparison.Ordinal);
    }

    /// <summary>Hibernate writes the literal into the SQL, a decimal there; EclipseLink binds it as a float.</summary>
    [Theory]
    [InlineData(ORMEnum.Hibernate, "i.Up * 1.5 AS Grown")]
    [InlineData(ORMEnum.EclipseLink, "i.Up * 1.5E0 AS Grown")]
    public void ANumberWithAFractionIsReadAsTheImplementationComputesIt(ORMEnum source, string written)
    {
        var text = Query(source, ORMEnum.Dapper, ConversionContentType.Java, JavaEntity, ConversionContentType.JpqlQuery,
            "select i.id, i.up * 1.5 as Grown, i.up * 2.5E-1 as Less from Item i", ConversionContentType.SqlQuery);

        Assert.Contains(written, text, StringComparison.Ordinal);
        Assert.Contains("i.Up * 2.5E-1 AS Less", text, StringComparison.Ordinal);
    }

    /// <summary>Beside a decimal the LINQ target writes the constant as one, since C# has no operator over the two.</summary>
    [Fact]
    public void AnEclipseLinkFractionBesideADecimalCompilesInLinq()
        => Assert.Contains("i.price > 1.5m", Query(ORMEnum.EclipseLink, ORMEnum.EFCore, ConversionContentType.Java, JavaEntity, ConversionContentType.JpqlQuery,
            "select i.id from Item i where i.price > 1.5", ConversionContentType.CSharpQuery), StringComparison.Ordinal);

    /// <summary>A number chosen beside a decimal column is one type with it, whatever the implementation binds it as.</summary>
    [Theory]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.EclipseLink)]
    public void AFractionInCoalesceAndCaseBesideADecimalIsADecimal(ORMEnum source)
    {
        var text = Query(source, ORMEnum.EFCore, ConversionContentType.Java, JavaEntity, ConversionContentType.JpqlQuery,
            "select i.id as id, coalesce(i.price, 0.5) as Known, case when i.up > 1 then 0.5 else i.price end as Chosen from Item i where coalesce(i.price, 0.5) > 0.1",
            ConversionContentType.CSharpQuery);

        Assert.Contains("i.price ?? 0.5m", text, StringComparison.Ordinal);
        Assert.Contains("0.5m :", text, StringComparison.Ordinal);
        Assert.DoesNotContain("0.5d", text, StringComparison.Ordinal);
    }

    /// <summary>A number of a value list takes the scalar of the column it is compared with, as one beside an operator does.</summary>
    [Theory]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.EclipseLink)]
    public void AnExponentInAListBesideADecimalIsADecimalInLinq(ORMEnum source)
    {
        var text = Query(source, ORMEnum.EFCore, ConversionContentType.Java, JavaEntity, ConversionContentType.JpqlQuery,
            "select i.id as id from Item i where i.price in (1.5E0, 2) and i.rate in (2.5, 3)", ConversionContentType.CSharpQuery);

        Assert.Contains("{ 1.5E0m, 2 }.Contains(i.price)", text, StringComparison.Ordinal);
        Assert.Contains("{ 2.5d, 3 }.Contains(i.rate)", text, StringComparison.Ordinal);
    }

    /// <summary>The conversion HQL needs reads back as the constant.</summary>
    [Fact]
    public void TheConversionOfHqlReadsBackAsTheConstant()
    {
        const string hbm = """
            <?xml version="1.0" encoding="utf-8" ?>
            <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
              <class name="Item" table="Items">
                <id name="Id" type="Int32"><generator class="assigned" /></id>
                <property name="Up" type="Int32" />
              </class>
            </hibernate-mapping>
            """;
        var result = ConversionHandler.Convert(ORMEnum.NHibernate, ORMEnum.Dapper,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = "public class Item { public virtual int Id { get; set; } public virtual int Up { get; set; } }" },
            new ConversionSource { ContentType = ConversionContentType.XML, Content = hbm },
            new ConversionSource { ContentType = ConversionContentType.HqlQuery, Content = "select i.Id as Id, i.Up / cast(2 as double) as Half from Item i" },
        ]);

        Assert.Contains("i.Up / 2E0 AS Half", result.Sources.Single(s => s.ContentType == ConversionContentType.SqlQuery).Content, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("1.5", "1.5E0")]
    [InlineData("2", "2E0")]
    [InlineData("-.5", "-.5E0")]
    [InlineData("1.5E6", "1.5E6")]
    [InlineData("NaN", "NaN")]
    [InlineData("", "")]
    public void OnlyAPlainNumberTakesTheExponent(string text, string written)
        => Assert.Equal(written, ConstantSpelling.FloatingPoint(text));
}
