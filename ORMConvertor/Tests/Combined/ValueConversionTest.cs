using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// A property whose value code converts between the column and the object (decision 223) -
/// EF Core's <c>HasConversion</c>, JPA's <c>@Convert</c>, NHibernate's <c>YesNo</c> and a user
/// type - is a fact of its map, and a query that reads it - compares, orders, returns it, or
/// hands over the whole entity - is refused by name: without the conversion it works with the
/// stored value, not the source's. A query that never reads the property is translated.
/// </summary>
public class ValueConversionTest
{
    private static ConversionSource Unit(ConversionContentType type, string name, string content)
        => new() { ContentType = type, Content = content, Name = name };

    private static bool RefusesTheConversion(ConversionRecord record, string property)
        => record.Kind == ConversionRecordKind.Failure
           && record.Feature == QueryFeature.Expression
           && record.Reason.Contains($"reads the property '{property}', whose value", StringComparison.Ordinal);

    private static List<string> Queries(ConversionResult result, ConversionContentType type)
        => [.. result.Sources.Where(s => s.ContentType == type).Select(s => s.Content)];

    // ---- EF Core: HasConversion ----------------------------------------------------------

    private const string EFCoreModel = """
        public class Product
        {
            public int ProductId { get; set; }

            public string Name { get; set; } = "";

            public decimal Price { get; set; }
        }

        public class ShopContext : DbContext
        {
            public DbSet<Product> Products { get; set; } = null!;

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Product>().Property(p => p.Price).HasConversion(v => (long)(v * 100), v => v / 100m);
            }
        }


        """;

    [Theory]
    [InlineData("public static List<int> Query(ShopContext ctx) => ctx.Products.Where(p => p.Price > 10m).Select(p => p.ProductId).ToList();", true)]
    [InlineData("public static List<decimal> Query(ShopContext ctx) => ctx.Products.Select(p => p.Price).ToList();", true)]
    [InlineData("public static List<Product> Query(ShopContext ctx) => ctx.Products.Where(p => p.ProductId > 1).ToList();", true)]
    [InlineData("public static List<string> Query(ShopContext ctx) => ctx.Products.Where(p => p.ProductId > 1).Select(p => p.Name).ToList();", false)]
    public void HasConversionRefusesAQueryThatReadsTheProperty(string query, bool refused)
    {
        var result = ConversionHandler.Convert(ORMEnum.EFCore, ORMEnum.Dapper,
        [
            Unit(ConversionContentType.CSharp, "Model.cs", EFCoreModel),
            Unit(ConversionContentType.CSharp, "Queries.cs", "public static class Queries\n{\n    " + query + "\n}\n"),
        ]);

        Assert.Equal(refused, result.Records.Any(r => RefusesTheConversion(r, "Product.Price")));
        Assert.Equal(refused ? 0 : 1, Queries(result, ConversionContentType.SqlQuery).Count);
    }

    // ---- NHibernate: YesNo and a user type -----------------------------------------------

    private const string NHibernateEntity = """
        namespace Shop;

        public class Customer
        {
            public virtual int CustomerId { get; set; }
            public virtual string Name { get; set; }
            public virtual string Email { get; set; }
            public virtual bool IsActive { get; set; }
        }
        """;

    private const string NHibernateMapping = """
        <?xml version="1.0" encoding="utf-8" ?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" assembly="Shop">
          <class name="Customer" table="Customers">
            <id name="CustomerId" type="Int32"><generator class="assigned" /></id>
            <property name="Name" type="String" />
            <property name="Email" type="Shop.Infrastructure.EncryptedStringType, Shop.Infrastructure" />
            <property name="IsActive" type="YesNo" />
          </class>
        </hibernate-mapping>
        """;

    [Theory]
    [InlineData("select c.CustomerId as Id from Customer c where c.IsActive = true", "Customer.IsActive")]
    [InlineData("select c.CustomerId as Id from Customer c where c.Email = :email", "Customer.Email")]
    [InlineData("from Customer c where c.CustomerId = :id", "Customer.Email")]
    [InlineData("select c.CustomerId as Id, c.Name as Name from Customer c where c.CustomerId = :id", null)]
    public void YesNoAndAUserTypeRefuseAQueryThatReadsTheProperty(string hql, string? property)
    {
        var result = ConversionHandler.Convert(ORMEnum.NHibernate, ORMEnum.Dapper,
        [
            Unit(ConversionContentType.CSharp, "Customer.cs", NHibernateEntity),
            Unit(ConversionContentType.XML, "Customer.hbm.xml", NHibernateMapping),
            Unit(ConversionContentType.HqlQuery, "Find.hql", hql),
        ]);

        if (property is null)
        {
            Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure && r.Reason.Contains("converts between the column and the object", StringComparison.Ordinal));
            Assert.Single(Queries(result, ConversionContentType.SqlQuery));
        }
        else
        {
            Assert.Contains(result.Records, r => RefusesTheConversion(r, property));
            Assert.Empty(Queries(result, ConversionContentType.SqlQuery));
        }
    }

    // ---- JPA: @Convert -------------------------------------------------------------------

    private const string HibernateEntity = """
        package shop;

        import jakarta.persistence.*;

        @Entity
        @Table(name = "Products")
        public class Product {
            @Id
            private Integer productId;

            private String name;

            @Convert(converter = YesNoConverter.class)
            private Boolean legacy;

        }
        """;

    [Fact]
    public void ConvertRefusesAQueryThatReadsTheAttribute()
    {
        var result = ConversionHandler.Convert(ORMEnum.Hibernate, ORMEnum.Dapper,
        [
            Unit(ConversionContentType.Java, "Product.java", HibernateEntity),
            Unit(ConversionContentType.JpqlQuery, "Legacy.jpql", "select p.productId from Product p where p.legacy = true"),
            Unit(ConversionContentType.JpqlQuery, "Names.jpql", "select p.name from Product p where p.productId > 1"),
        ]);

        Assert.Single(result.Records, r => RefusesTheConversion(r, "Product.legacy"));
        Assert.Single(Queries(result, ConversionContentType.SqlQuery));
    }
}
