using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// A foreign key that references another column of the referenced entity than its primary key
/// - NHibernate's <c>property-ref</c>, JPA's <c>referencedColumnName</c>, EF Core's
/// <c>HasPrincipalKey</c> - is translated as a relation onto the key, with a loss, and stays a
/// fact of the relation (decision 226): a query that navigates the relation from either side
/// would join onto other rows than the source's and is refused by name; a query that does not
/// navigate it is translated, and so is one through a reference that names the key itself.
/// The facts of the frameworks are measured in <c>NHibernateRowsProviderTest</c>,
/// <c>EFCorePrincipalKeyProviderTest</c> and <c>AlternateKeyClaimsTest</c> of the Java suite.
/// </summary>
public class AlternateKeyTest
{
    private static bool IsAQuery(ConversionSource source)
        => source.ContentType is ConversionContentType.SqlQuery or ConversionContentType.HqlQuery or ConversionContentType.JpqlQuery;

    private static void AssertRefusedForTheAlternateKey(ConversionResult result, string reference)
    {
        Assert.DoesNotContain(result.Sources, IsAQuery);
        var refusal = Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Equal(QueryFeature.Join, refusal.Feature);
        Assert.Contains($"crosses a relation whose foreign key references {reference} rather than the primary key", refusal.Reason, StringComparison.Ordinal);
    }

    private static void AssertTranslated(ConversionResult result)
    {
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Contains(result.Sources, IsAQuery);
    }

    /* ---- NHibernate: property-ref -------------------------------------------------- */

    private const string Classes = """
        using System.Collections.Generic;

        namespace Shop;

        public class Customer
        {
            public virtual int Id { get; set; }
            public virtual string Code { get; set; }
            public virtual string Name { get; set; }
            public virtual IList<Order> PaidOrders { get; set; } = new List<Order>();
        }

        public class Order
        {
            public virtual int Id { get; set; }
            public virtual Customer Customer { get; set; }
            public virtual Customer Payer { get; set; }
        }
        """;

    private static string Mapping(string payerReference) => $"""
        <?xml version="1.0" encoding="utf-8" ?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" assembly="Shop">
          <class name="Customer" table="Customers">
            <id name="Id" type="Int32"><generator class="assigned" /></id>
            <property name="Code" type="String" unique="true" />
            <property name="Name" type="String" />
            <bag name="PaidOrders" inverse="true">
              <key column="PayerCode" property-ref="{payerReference}" />
              <one-to-many class="Order" />
            </bag>
          </class>
          <class name="Order" table="Orders">
            <id name="Id" type="Int32"><generator class="assigned" /></id>
            <many-to-one name="Customer" class="Customer" column="CustomerId" />
            <many-to-one name="Payer" class="Customer" column="PayerCode" property-ref="{payerReference}" />
          </class>
        </hibernate-mapping>
        """;

    private static ConversionResult FromNHibernate(string hql, string payerReference = "Code")
        => ConversionHandler.Convert(ORMEnum.NHibernate, ORMEnum.Dapper,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = Classes, Name = "Shop.cs" },
            new ConversionSource { ContentType = ConversionContentType.XML, Content = Mapping(payerReference), Name = "Shop.hbm.xml" },
            new ConversionSource { ContentType = ConversionContentType.HqlQuery, Content = hql, Name = "Query.hql" },
        ]);

    [Theory]
    [InlineData("select c.Name from Order o join o.Payer c")]
    [InlineData("select o.Id from Order o where o.Payer.Name = 'x'")]
    [InlineData("select o.Id from Order o where o.Payer.Id = 3")]
    [InlineData("select o.Id from Customer c join c.PaidOrders o")]
    public void AQueryThatNavigatesAPropertyRefIsRefused(string hql)
        => AssertRefusedForTheAlternateKey(FromNHibernate(hql), "the property 'Code' of Customer");

    [Theory]
    [InlineData("select c.Name from Order o join o.Customer c")]
    [InlineData("select o.Id from Order o where o.Customer.Name = 'x'")]
    [InlineData("select c.Name from Customer c where c.Code = 'A'")]
    public void AQueryThatDoesNotNavigateItIsTranslated(string hql)
        => AssertTranslated(FromNHibernate(hql));

    [Fact]
    public void APropertyRefThatNamesTheKeyIsNoOtherKey()
        => AssertTranslated(FromNHibernate("select c.Name from Order o join o.Payer c", payerReference: "Id"));

    /* ---- JPA: referencedColumnName ------------------------------------------------- */

    private const string JavaCustomer = """
        package shop;

        import jakarta.persistence.*;

        @Entity
        @Table(name = "Customers")
        public class Customer {
            @Id
            @Column(name = "Id")
            private Integer id;

            @Column(name = "Code")
            private String code;

            @Column(name = "Name")
            private String name;
        }
        """;

    private static string JavaOrder(string referenced) => $$"""
        package shop;

        import jakarta.persistence.*;

        @Entity
        @Table(name = "Orders")
        public class Order {
            @Id
            @Column(name = "Id")
            private Integer id;

            @ManyToOne
            @JoinColumn(name = "PayerCode", referencedColumnName = "{{referenced}}")
            private Customer payer;
        }
        """;

    private static ConversionResult FromJpa(ORMEnum source, string jpql, string referenced)
        => ConversionHandler.Convert(source, ORMEnum.Dapper,
        [
            new ConversionSource { ContentType = ConversionContentType.Java, Content = JavaCustomer, Name = "Customer.java" },
            new ConversionSource { ContentType = ConversionContentType.Java, Content = JavaOrder(referenced), Name = "Order.java" },
            new ConversionSource { ContentType = ConversionContentType.JpqlQuery, Content = jpql, Name = "Query.jpql" },
        ]);

    [Theory]
    [InlineData(ORMEnum.Hibernate, "select c.name from Order o join o.payer c")]
    [InlineData(ORMEnum.EclipseLink, "select c.name from Order o join o.payer c")]
    [InlineData(ORMEnum.Hibernate, "select o.id from Order o where o.payer.name = 'x'")]
    [InlineData(ORMEnum.EclipseLink, "select o.id from Order o where o.payer.id = 3")]
    public void AQueryThatNavigatesAReferencedColumnOtherThanTheKeyIsRefused(ORMEnum source, string jpql)
        => AssertRefusedForTheAlternateKey(FromJpa(source, jpql, "Code"), "the column 'Code' of Customer");

    [Theory]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.EclipseLink)]
    public void AReferencedColumnThatIsTheKeyIsNoOtherKey(ORMEnum source)
        => AssertTranslated(FromJpa(source, "select c.name from Order o join o.payer c", "Id"));

    /* ---- EF Core: HasPrincipalKey -------------------------------------------------- */

    private static string Model(string principalKey) => $$"""
        using System.Collections.Generic;
        using Microsoft.EntityFrameworkCore;

        namespace Shop;

        public class Customer
        {
            public int Id { get; set; }
            public string Code { get; set; } = "";
            public string Name { get; set; } = "";
            public List<Order> Orders { get; set; } = new();
        }

        public class Order
        {
            public int Id { get; set; }
            public string PayerCode { get; set; } = "";
            public Customer Payer { get; set; } = null!;
        }

        public class ShopContext : DbContext
        {
            public DbSet<Customer> Customers { get; set; } = null!;
            public DbSet<Order> Orders { get; set; } = null!;

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Order>().HasOne(o => o.Payer).WithMany(c => c.Orders).HasForeignKey(o => o.PayerCode){{principalKey}};
            }
        }
        """;

    private static ConversionResult FromEFCore(string query, string principalKey)
        => ConversionHandler.Convert(ORMEnum.EFCore, ORMEnum.Dapper,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = Model(principalKey), Name = "Model.cs" },
            new ConversionSource
            {
                ContentType = ConversionContentType.CSharp,
                Name = "Queries.cs",
                Content = $$"""
                    using System.Linq;

                    namespace Shop;

                    public static class Queries
                    {
                        public static object Query(ShopContext ctx) => {{query}};
                    }
                    """,
            },
        ]);

    [Theory]
    [InlineData("ctx.Customers.SelectMany(c => c.Orders).Select(o => new { o.Id }).ToList()")]
    [InlineData("ctx.Orders.Where(o => o.Payer.Name == \"x\").Select(o => new { o.Id }).ToList()")]
    public void AQueryThatNavigatesAPrincipalKeyOtherThanThePrimaryIsRefused(string query)
        => AssertRefusedForTheAlternateKey(FromEFCore(query, ".HasPrincipalKey(c => c.Code)"), "the property 'Code' of Customer");

    [Theory]
    [InlineData("")]
    [InlineData(".HasPrincipalKey(c => c.Id)")]
    public void WithoutAnotherPrincipalKeyTheNavigationIsJoined(string principalKey)
        => AssertTranslated(FromEFCore("ctx.Customers.SelectMany(c => c.Orders).Select(o => new { o.Id }).ToList()", principalKey));
}
