using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// A filter the mapping puts on the rows of an entity or of a collection is not carried
/// (decision 225): the filter of an entity is a fact of its map, and every query over the
/// entity is refused by the gate decision 222 built for EF Core's global filter; the filter of
/// a collection is a fact of its relation, and the query parser refuses a query that navigates
/// the collection - while a query over the same entity through an unfiltered collection, or
/// directly, is translated. The facts of the frameworks are measured in
/// <c>NHibernateRowsProviderTest</c> and in the claims tests of the Java suite.
/// </summary>
public class MappedRowFilterTest
{
    private const string Classes = """
        using System.Collections.Generic;

        namespace Shop;

        public class Customer
        {
            public virtual int Id { get; set; }
            public virtual string Name { get; set; }
            public virtual IList<Order> Orders { get; set; } = new List<Order>();
            public virtual IList<Order> OpenOrders { get; set; } = new List<Order>();
            public virtual IList<Order> TenantOrders { get; set; } = new List<Order>();
        }

        public class Order
        {
            public virtual int Id { get; set; }
            public virtual Customer Customer { get; set; }
        }

        public class Product
        {
            public virtual int Id { get; set; }
            public virtual string Name { get; set; }
        }

        public class Invoice
        {
            public virtual int Id { get; set; }
        }
        """;

    private const string Mapping = """
        <?xml version="1.0" encoding="utf-8" ?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" assembly="Shop">
          <class name="Customer" table="Customers">
            <id name="Id" type="Int32"><generator class="assigned" /></id>
            <property name="Name" type="String" />
            <bag name="Orders" inverse="true">
              <key column="CustomerId" />
              <one-to-many class="Order" />
            </bag>
            <bag name="OpenOrders" inverse="true" where="Closed = 0">
              <key column="CustomerId" />
              <one-to-many class="Order" />
            </bag>
            <bag name="TenantOrders" inverse="true">
              <key column="CustomerId" />
              <one-to-many class="Order" />
              <filter name="tenant" condition="CompanyId = :company" />
            </bag>
          </class>
          <class name="Order" table="Orders">
            <id name="Id" type="Int32"><generator class="assigned" /></id>
            <many-to-one name="Customer" class="Customer" column="CustomerId" />
          </class>
          <class name="Product" table="Products" where="Deleted = 0">
            <id name="Id" type="Int32"><generator class="assigned" /></id>
            <property name="Name" type="String" />
          </class>
          <class name="Invoice" table="Invoices">
            <id name="Id" type="Int32"><generator class="assigned" /></id>
            <filter name="tenant" condition="CompanyId = :company" />
          </class>
          <filter-def name="tenant">
            <filter-param name="company" type="Int32" />
          </filter-def>
        </hibernate-mapping>
        """;

    private static ConversionResult FromNHibernate(string hql, ORMEnum target = ORMEnum.Dapper)
        => ConversionHandler.Convert(ORMEnum.NHibernate, target,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = Classes, Name = "Shop.cs" },
            new ConversionSource { ContentType = ConversionContentType.XML, Content = Mapping, Name = "Shop.hbm.xml" },
            new ConversionSource { ContentType = ConversionContentType.HqlQuery, Content = hql, Name = "Query.hql" },
        ]);

    private static bool IsAQuery(ConversionSource source)
        => source.ContentType is ConversionContentType.SqlQuery or ConversionContentType.HqlQuery or ConversionContentType.JpqlQuery;

    private static ConversionRecord Refusal(ConversionResult result)
    {
        Assert.DoesNotContain(result.Sources, IsAQuery);
        return Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Failure);
    }

    [Theory]
    [InlineData("select p.Name from Product p where p.Id > 3", "Product", "where=\"Deleted = 0\" of its <class>")]
    [InlineData("select i.Id from Invoice i", "Invoice", "<filter name=\"tenant\"> of its <class>, which applies whenever a session enables it")]
    public void AQueryOverAnEntityTheMappingFiltersIsRefused(string hql, string entity, string filter)
    {
        var refusal = Refusal(FromNHibernate(hql));

        Assert.Equal(QueryFeature.Filtering, refusal.Feature);
        Assert.Contains($"The query reads the entity '{entity}', whose rows the source filters by {filter}", refusal.Reason, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("select o.Id from Customer c join c.OpenOrders o", "where=\"Closed = 0\" of its <bag>")]
    [InlineData("select o.Id from Customer c join c.TenantOrders o", "<filter name=\"tenant\"> of its <bag>, which applies whenever a session enables it")]
    [InlineData("select c.Name from Customer c left join c.OpenOrders o where o.Id is null", "where=\"Closed = 0\" of its <bag>")]
    public void AQueryThatNavigatesACollectionTheMappingFiltersIsRefused(string hql, string filter)
    {
        var refusal = Refusal(FromNHibernate(hql));

        Assert.Equal(QueryFeature.Join, refusal.Feature);
        Assert.Contains($"crosses a collection whose rows the source filters by {filter}", refusal.Reason, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("select o.Id from Customer c join c.Orders o")]
    [InlineData("select o.Id from Order o where o.Customer.Name = 'x'")]
    [InlineData("select c.Name from Customer c")]
    public void AQueryThatReadsNoFilteredRowsIsTranslated(string hql)
    {
        var result = FromNHibernate(hql);

        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Contains(result.Sources, IsAQuery);
    }

    [Fact]
    public void TheMappingKeepsItsLossBesideTheFact()
    {
        var result = FromNHibernate("select c.Name from Customer c");

        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Loss && r.Reason.Contains("where=\"Closed = 0\" of <bag>", StringComparison.Ordinal));
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Loss && r.Reason.Contains("where=\"Deleted = 0\" of <class>", StringComparison.Ordinal));
    }

    private const string JavaOwner = """
        package shop;

        import jakarta.persistence.*;
        import java.util.*;
        import org.hibernate.annotations.SQLRestriction;

        @Entity
        @Table(name = "Owners")
        public class Owner {
            @Id
            @Column(name = "Id")
            private Integer id;

            @OneToMany(mappedBy = "owner")
            private List<Item> items = new ArrayList<>();

            @OneToMany(mappedBy = "owner")
            @SQLRestriction("Deleted = 0")
            private List<Item> liveItems = new ArrayList<>();
        }
        """;

    private const string JavaItem = """
        package shop;

        import jakarta.persistence.*;

        @Entity
        @Table(name = "Items")
        public class Item {
            @Id
            @Column(name = "Id")
            private Integer id;

            @ManyToOne
            @JoinColumn(name = "OwnerId")
            private Owner owner;
        }
        """;

    private static string JavaRestricted(string import, string annotation) => $$"""
        package shop;

        import jakarta.persistence.*;
        import {{import}};

        @Entity
        @Table(name = "Products")
        {{annotation}}
        public class Product {
            @Id
            @Column(name = "Id")
            private Integer id;

            @Column(name = "Name")
            private String name;
        }
        """;

    private static ConversionResult FromJava(ORMEnum source, string jpql, params string[] classes)
        => ConversionHandler.Convert(source, ORMEnum.Dapper,
        [
            .. classes.Select((content, i) => new ConversionSource { ContentType = ConversionContentType.Java, Content = content, Name = $"Class{i}.java" }),
            new ConversionSource { ContentType = ConversionContentType.JpqlQuery, Content = jpql, Name = "Query.jpql" },
        ]);

    [Theory]
    [InlineData("org.hibernate.annotations.SQLRestriction", "@SQLRestriction(\"Deleted = 0\")", "@SQLRestriction")]
    [InlineData("org.hibernate.annotations.SoftDelete", "@SoftDelete(columnName = \"Deleted\")", "@SoftDelete")]
    [InlineData("org.hibernate.annotations.Filter", "@Filter(name = \"tenant\", condition = \"CompanyId = :company\")", "@Filter, which applies whenever a session enables it")]
    public void ARestrictionOfAHibernateClassRefusesTheQueriesOverIt(string import, string annotation, string filter)
    {
        var refusal = Refusal(FromJava(ORMEnum.Hibernate, "select p.name from Product p", JavaRestricted(import, annotation)));

        Assert.Equal(QueryFeature.Filtering, refusal.Feature);
        Assert.Contains($"whose rows the source filters by the annotation {filter} of its class", refusal.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public void ARestrictionOfAHibernateCollectionRefusesTheJoinThroughIt()
    {
        var refusal = Refusal(FromJava(ORMEnum.Hibernate, "select i.id from Owner o join o.liveItems i", JavaOwner, JavaItem));

        Assert.Equal(QueryFeature.Join, refusal.Feature);
        Assert.Contains("crosses a collection whose rows the source filters by the annotation @SQLRestriction of the collection", refusal.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public void TheUnrestrictedCollectionOfTheSameEntityIsJoined()
    {
        var result = FromJava(ORMEnum.Hibernate, "select i.id from Owner o join o.items i", JavaOwner, JavaItem);

        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Contains(result.Sources, IsAQuery);
    }

    [Fact]
    public void AdditionalCriteriaOfEclipseLinkRefuseTheQueriesOverTheEntity()
    {
        var refusal = Refusal(FromJava(
            ORMEnum.EclipseLink,
            "select p.name from Product p",
            JavaRestricted("org.eclipse.persistence.annotations.AdditionalCriteria", "@AdditionalCriteria(\"this.deleted = 0\")")));

        Assert.Equal(QueryFeature.Filtering, refusal.Feature);
        Assert.Contains("whose rows the source filters by the annotation @AdditionalCriteria of its class", refusal.Reason, StringComparison.Ordinal);
    }

    private const string JavaTenantProduct = """
        package shop;

        import jakarta.persistence.*;
        import org.hibernate.annotations.TenantId;

        @Entity
        @Table(name = "Products")
        public class Product {
            @Id
            @Column(name = "Id")
            private Integer id;

            @Column(name = "Name")
            private String name;

            @TenantId
            @Column(name = "CompanyId")
            private Integer companyId;
        }
        """;

    /// <summary>The tenant of Hibernate stands on an attribute and filters every query over its entity (<c>hibernate/TenantIdClaimsTest</c>).</summary>
    [Theory]
    [InlineData("select p.name from Product p")]
    [InlineData("select o.id from Owner o join Product p on p.id = o.id")]
    public void TheTenantOfAHibernateEntityRefusesTheQueriesOverIt(string jpql)
    {
        var result = FromJava(ORMEnum.Hibernate, jpql, JavaTenantProduct, JavaOwner, JavaItem);
        var refusal = Refusal(result);

        Assert.Equal(QueryFeature.Filtering, refusal.Feature);
        Assert.Contains("The query reads the entity 'Product', whose rows the source filters by the annotation @TenantId of its attribute 'companyId'", refusal.Reason, StringComparison.Ordinal);
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Loss && r.Reason.Contains("@TenantId", StringComparison.Ordinal));
    }

    [Fact]
    public void AnEntityBesideTheTenantsIsTranslated()
    {
        var result = FromJava(ORMEnum.Hibernate, "select i.id from Owner o join o.items i", JavaTenantProduct, JavaOwner, JavaItem);

        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Contains(result.Sources, IsAQuery);
    }

    /// <summary>Either type of EclipseLink's multitenancy reads other rows than the table holds (<c>eclipselink/MultitenantClaimsTest</c>).</summary>
    [Theory]
    [InlineData("@Multitenant\n@TenantDiscriminatorColumn(name = \"CompanyId\")")]
    [InlineData("@Multitenant(MultitenantType.TABLE_PER_TENANT)")]
    public void MultitenancyOfEclipseLinkRefusesTheQueriesOverTheEntity(string annotations)
    {
        var result = FromJava(
            ORMEnum.EclipseLink,
            "select p.name from Product p",
            JavaRestricted("org.eclipse.persistence.annotations.*", annotations));
        var refusal = Refusal(result);

        Assert.Equal(QueryFeature.Filtering, refusal.Feature);
        Assert.Contains("whose rows the source filters by the annotation @Multitenant of its class", refusal.Reason, StringComparison.Ordinal);
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Loss && r.Reason.Contains("@Multitenant", StringComparison.Ordinal));
    }
}
