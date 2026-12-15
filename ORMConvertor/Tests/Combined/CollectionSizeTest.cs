using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// size() of a collection of the row (decision 243): the number of rows the relation reaches,
/// read as the correlated count NHibernate and the JPA implementations write for it
/// (<c>NHibernate/NHibernateHqlProviderTest</c>; Jakarta Persistence 3.2, §4.6.17.2.2). The
/// condition of the subquery is derived from the relation as a join along the path is
/// (decision 101), and its rows take the name of the collection.
/// </summary>
public class CollectionSizeTest
{
    private const string JpaCustomer = """
        package shop;

        import jakarta.persistence.*;
        import java.util.List;

        @Entity
        @Table(name = "Customers")
        public class Customer {
            @Id
            @Column(name = "CustomerId")
            private Integer id;

            @Column(name = "Name")
            private String name;

            @OneToMany(mappedBy = "customer")
            private List<Purchase> purchases;
        }
        """;

    private const string JpaPurchase = """
        package shop;

        import jakarta.persistence.*;

        @Entity
        @Table(name = "Purchases")
        public class Purchase {
            @Id
            @Column(name = "PurchaseId")
            private Integer id;

            @ManyToOne
            @JoinColumn(name = "CustomerId")
            private Customer customer;
        }
        """;

    private const string NHibernateClasses = """
        using System.Collections.Generic;

        namespace Shop;

        public class Customer
        {
            public virtual int Id { get; set; }
            public virtual string Name { get; set; }
            public virtual IList<Purchase> Purchases { get; set; }
        }

        public class Purchase
        {
            public virtual int Id { get; set; }
            public virtual Customer Customer { get; set; }
        }
        """;

    private const string NHibernateMapping = """
        <?xml version="1.0" encoding="utf-8" ?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
          <class name="Customer" table="Customers">
            <id name="Id" column="CustomerId" type="Int32"><generator class="assigned" /></id>
            <property name="Name" column="Name" type="String" />
            <bag name="Purchases" inverse="true">
              <key column="CustomerId" />
              <one-to-many class="Purchase" />
            </bag>
          </class>
          <class name="Purchase" table="Purchases">
            <id name="Id" column="PurchaseId" type="Int32"><generator class="assigned" /></id>
            <many-to-one name="Customer" column="CustomerId" class="Customer" />
          </class>
        </hibernate-mapping>
        """;

    private static ConversionResult FromJpa(ORMEnum source, string jpql)
        => ConversionHandler.Convert(source, ORMEnum.Dapper,
        [
            new() { Content = JpaCustomer, ContentType = ConversionContentType.Java },
            new() { Content = JpaPurchase, ContentType = ConversionContentType.Java },
            new() { Content = jpql, ContentType = ConversionContentType.JpqlQuery, Name = "query.jpql" },
        ]);

    private static ConversionResult FromHql(string hql)
        => ConversionHandler.Convert(ORMEnum.NHibernate, ORMEnum.Dapper,
        [
            new() { Content = NHibernateClasses, ContentType = ConversionContentType.CSharp },
            new() { Content = NHibernateMapping, ContentType = ConversionContentType.XML },
            new() { Content = hql, ContentType = ConversionContentType.HqlQuery, Name = "query.hql" },
        ]);

    private static string Sql(ConversionResult result)
    {
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure && r.Unit?.StartsWith("query", StringComparison.Ordinal) == true);
        return string.Join(' ', result.Sources.Single(s => s.ContentType == ConversionContentType.SqlQuery).Content
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Select(line => line.Trim()));
    }

    [Theory]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.EclipseLink)]
    public void SizeInJpqlIsTheCorrelatedCountOfTheCollection(ORMEnum source)
    {
        var sql = Sql(FromJpa(source, "select c.name from Customer c where size(c.purchases) < 2"));

        Assert.Contains("WHERE (SELECT COUNT(*) FROM Purchases AS purchases WHERE purchases.CustomerId = c.CustomerId) < 2", sql);
    }

    [Fact]
    public void SizeInHqlIsTheCorrelatedCountOfTheCollection()
    {
        var sql = Sql(FromHql("select c.Name from Customer c where size(c.Purchases) < 2"));

        Assert.Contains("WHERE (SELECT COUNT(*) FROM Purchases AS Purchases WHERE Purchases.CustomerId = c.CustomerId) < 2", sql);
    }

    /// <summary>The size of what is no collection of a row the query ranges over is refused by name, not read as a function.</summary>
    [Theory]
    [InlineData("select p.id from Purchase p where size(p.customer) < 2", "names a reference, not a collection")]
    [InlineData("select c.name from Customer c where size(c.orders) < 2", "names no association")]
    [InlineData("select c.name from Customer c where size(d.purchases) < 2", "names no collection of a row the query ranges over")]
    public void SizeOfWhatIsNoCollectionIsRefusedByName(string jpql, string reason)
    {
        var result = FromJpa(ORMEnum.Hibernate, jpql);

        Assert.DoesNotContain(result.Sources, s => s.ContentType == ConversionContentType.SqlQuery);
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Failure && r.Reason.Contains(reason, StringComparison.Ordinal));
    }
}
