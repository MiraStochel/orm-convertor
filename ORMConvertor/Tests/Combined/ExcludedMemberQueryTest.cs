using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// A query over what the model does not carry of an entity (decision 230). A member that left
/// the model with the construct that maps it - a formula, a column of a secondary table, a
/// member inherited from a class the source maps as no entity - is remembered by the entity,
/// and a query that names it is refused by name; one that does not is translated, the entity
/// poorer by the member. An entity whose rows the source reads from elsewhere than its table -
/// a subclass of a mapped hierarchy, NHibernate's subselect - states that, and every query
/// over it is refused. Each of them used to go out for the compiler, the framework or the
/// server to refuse.
/// </summary>
public class ExcludedMemberQueryTest
{
    private static ConversionSource Unit(string name, ConversionContentType type, string content)
        => new() { Name = name, ContentType = type, Content = content };

    /// <summary>The query texts of a conversion into Dapper; no query artifact of any kind counts as none.</summary>
    private static List<string> Queries(ConversionResult result)
        => result.Sources.Any(s => s.ContentType.IsQuery() && s.ContentType != ConversionContentType.SqlQuery && s.ContentType != ConversionContentType.CSharpQuery)
            ? [.. result.Sources.Where(s => s.ContentType.IsQuery()).Select(s => s.Content)]
            : [.. result.Sources.Where(s => s.ContentType == ConversionContentType.SqlQuery).Select(s => s.Content)];

    private static bool NamesAnExcludedMember(ConversionRecord record, string entity, string member)
        => record.Kind == ConversionRecordKind.Failure
           && record.Feature == QueryFeature.Expression
           && record.Entity == entity
           && record.Property == member
           && record.Reason.StartsWith($"The query names '{entity}.{member}', a member the entity does not carry in the model", StringComparison.Ordinal);

    private static bool ReadsElsewhere(ConversionRecord record, string entity)
        => record.Kind == ConversionRecordKind.Failure
           && record.Feature == QueryFeature.Filtering
           && record.Reason.StartsWith($"The query reads the entity '{entity}', whose rows the source reads through", StringComparison.Ordinal);

    /* ---- NHibernate ---------------------------------------------------------------- */

    private const string ShopClasses = """
        namespace Shop;

        public class Order
        {
            public virtual int OrderId { get; set; }
            public virtual decimal Total { get; set; }
            public virtual int LineCount { get; set; }
        }

        public class Party
        {
            public virtual int PartyId { get; set; }
            public virtual string Name { get; set; }
        }

        public class Buyer : Party
        {
            public virtual int CreditLimit { get; set; }
        }

        public class CustomerTotal
        {
            public virtual int CustomerId { get; set; }
            public virtual int OrderCount { get; set; }
        }

        public class Product
        {
            public virtual int ProductId { get; set; }
            public virtual string Sku { get; set; }
            public virtual string Name { get; set; }
        }
        """;

    private const string ShopMapping = """
        <?xml version="1.0" encoding="utf-8"?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
          <class name="Order" table="Orders">
            <id name="OrderId"><generator class="assigned" /></id>
            <property name="Total" />
            <property name="LineCount" formula="(select count(*) from OrderLines l where l.OrderId = OrderId)" />
          </class>
          <class name="Party" table="Parties" discriminator-value="P">
            <id name="PartyId"><generator class="assigned" /></id>
            <discriminator column="PartyType" type="String" />
            <property name="Name" />
            <subclass name="Buyer" discriminator-value="B">
              <property name="CreditLimit" />
            </subclass>
          </class>
          <class name="CustomerTotal" mutable="false">
            <subselect>select o.CustomerId, count(*) as OrderCount from Orders o group by o.CustomerId</subselect>
            <id name="CustomerId"><generator class="assigned" /></id>
            <property name="OrderCount" />
          </class>
          <class name="Product" table="Products">
            <id name="ProductId"><generator class="assigned" /></id>
            <natural-id>
              <property name="Sku" column="SKU_CODE" length="32" not-null="true" />
            </natural-id>
            <property name="Name" />
          </class>
        </hibernate-mapping>
        """;

    private static ConversionResult FromNHibernate(ORMEnum target, string hql)
        => ConversionHandler.Convert(ORMEnum.NHibernate, target,
        [
            Unit("Shop.cs", ConversionContentType.CSharp, ShopClasses),
            Unit("Shop.hbm.xml", ConversionContentType.XML, ShopMapping),
            Unit("Query.hql", ConversionContentType.HqlQuery, hql),
        ]);

    [Theory]
    [InlineData(ORMEnum.Dapper)]
    [InlineData(ORMEnum.EFCore)]
    [InlineData(ORMEnum.Hibernate)]
    public void APropertyOverAFormulaLeavesTheEntityAndAQueryThatNamesItIsRefused(ORMEnum target)
    {
        var result = FromNHibernate(target, "select o.OrderId as OrderId from Order o where o.LineCount > 2");

        var loss = Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Loss && r.Entity == "Order" && r.Property == "LineCount");
        Assert.Contains("formula=\"(select count(*) from OrderLines l where l.OrderId = OrderId)\" of its <property>", loss.Reason, StringComparison.Ordinal);
        Assert.Single(result.Records, r => NamesAnExcludedMember(r, "Order", "LineCount"));
        Assert.Empty(Queries(result));

        var order = Assert.Single(result.Sources, s => s.Entity == "Order" && !s.ContentType.IsQuery()
            && s.ContentType != ConversionContentType.XML);
        Assert.DoesNotContain("LineCount", order.Content, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void AQueryThatDoesNotNameTheMemberIsTranslatedAlsoWhereItHandsTheEntityOver()
    {
        var projected = FromNHibernate(ORMEnum.Dapper, "select o.OrderId as OrderId from Order o where o.Total > 100");
        Assert.DoesNotContain(projected.Records, r => r.Kind == ConversionRecordKind.Failure && r.Feature is not null);
        Assert.Contains("o.Total > 100", Assert.Single(Queries(projected)), StringComparison.Ordinal);

        var whole = FromNHibernate(ORMEnum.Dapper, "from Order o where o.Total > 100");
        Assert.DoesNotContain(whole.Records, r => r.Kind == ConversionRecordKind.Failure && r.Feature is not null);
        Assert.Single(Queries(whole));
    }

    [Fact]
    public void AQueryOverASubclassIsRefusedAndOneOverTheBaseClassIsNot()
    {
        var subclass = FromNHibernate(ORMEnum.Dapper, "select b.PartyId as PartyId from Buyer b");
        var refusal = Assert.Single(subclass.Records, r => ReadsElsewhere(r, "Buyer"));
        Assert.Contains("<subclass name=\"Buyer\"> in the hierarchy of 'Party'", refusal.Reason, StringComparison.Ordinal);
        Assert.Empty(Queries(subclass));

        var root = FromNHibernate(ORMEnum.Dapper, "select p.PartyId as PartyId from Party p");
        Assert.DoesNotContain(root.Records, r => r.Kind == ConversionRecordKind.Failure && r.Feature is not null);
        Assert.Contains("FROM Parties AS p", Assert.Single(Queries(root)), StringComparison.Ordinal);
    }

    [Fact]
    public void AQueryOverAnEntityMappedOntoASubselectIsRefused()
    {
        var result = FromNHibernate(ORMEnum.Dapper, "select t.CustomerId as CustomerId from CustomerTotal t where t.OrderCount > 1");

        var refusal = Assert.Single(result.Records, r => ReadsElsewhere(r, "CustomerTotal"));
        Assert.Contains("the subselect of its <class>", refusal.Reason, StringComparison.Ordinal);
        Assert.Empty(Queries(result));
    }

    [Fact]
    public void APropertyUnderNaturalIdIsReadAsItsColumnAndTheKeyAsAUniqueConstraint()
    {
        var result = FromNHibernate(ORMEnum.EFCore, "select p.ProductId as ProductId from Product p where p.Sku = :sku");

        var product = Assert.Single(result.Sources, s => s.Entity == "Product" && s.ContentType == ConversionContentType.CSharpEntity).Content;
        Assert.Contains("[Column(\"SKU_CODE\")]", product, StringComparison.Ordinal);
        Assert.Contains("[Index(nameof(Sku), IsUnique = true", product, StringComparison.Ordinal);

        var loss = Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Loss && r.Reason.Contains("<natural-id>", StringComparison.Ordinal));
        Assert.Contains("is read for the columns of the properties under it", loss.Reason, StringComparison.Ordinal);

        Assert.Contains("p.Sku == sku", Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.CSharpQuery).Content, StringComparison.Ordinal);
    }

    /* ---- Jakarta Persistence -------------------------------------------------------- */

    private const string JavaShop = """
        package shop;

        import jakarta.persistence.*;
        import org.hibernate.annotations.Formula;

        @MappedSuperclass
        abstract class Audited {
            @Id
            @Column(name = "id")
            protected Integer id;

            @Column(name = "createdBy")
            protected String createdBy;
        }

        @Entity
        @Table(name = "Products")
        @SecondaryTable(name = "ProductDetails")
        class Product extends Audited {
            @Column(name = "name")
            private String name;

            @Column(name = "longDescription", table = "ProductDetails")
            private String longDescription;

            @Formula("(select count(*) from OrderLines l where l.productId = id)")
            private Integer lineCount;
        }

        @Entity
        @Table(name = "Parties")
        @Inheritance(strategy = InheritanceType.SINGLE_TABLE)
        @DiscriminatorColumn(name = "partyType")
        abstract class Party {
            @Id
            @Column(name = "partyId")
            protected Integer partyId;
        }

        @Entity
        @DiscriminatorValue("B")
        class Buyer extends Party {
            @Column(name = "creditLimit")
            private Integer creditLimit;
        }
        """;

    private static ConversionResult FromHibernate(ORMEnum target, string jpql)
        => ConversionHandler.Convert(ORMEnum.Hibernate, target,
        [
            Unit("Shop.java", ConversionContentType.Java, JavaShop),
            Unit("Query.jpql", ConversionContentType.JpqlQuery, jpql),
        ]);

    [Theory]
    [InlineData("select p.name from Product p where p.longDescription is not null", "longDescription", "@Column(table = \"ProductDetails\")")]
    [InlineData("select p.name from Product p where p.lineCount > 2", "lineCount", "@Formula")]
    [InlineData("select p.name from Product p where p.createdBy = 'a'", "createdBy", "its base class 'Audited'")]
    public void AQueryThatNamesAMemberTheEntityLostIsRefusedByName(string jpql, string member, string construct)
    {
        var result = FromHibernate(ORMEnum.Dapper, jpql);

        var refusal = Assert.Single(result.Records, r => NamesAnExcludedMember(r, "Product", member));
        Assert.Contains(construct, refusal.Reason, StringComparison.Ordinal);
        Assert.Empty(Queries(result));
    }

    [Fact]
    public void AnEntityOverAMappedSuperclassIsNoSubclassOfAHierarchy()
    {
        var result = FromHibernate(ORMEnum.Dapper, "select p.name from Product p where p.name = 'a'");

        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure && r.Feature is not null);
        Assert.Contains("FROM Products AS p", Assert.Single(Queries(result)), StringComparison.Ordinal);
    }

    [Fact]
    public void AnEntityThatExtendsAnEntityIsReadThroughTheHierarchy()
    {
        var subclass = FromHibernate(ORMEnum.Dapper, "select b.creditLimit from Buyer b");
        var refusal = Assert.Single(subclass.Records, r => ReadsElsewhere(r, "Buyer"));
        Assert.Contains("the hierarchy the source maps over it and its base class 'Party'", refusal.Reason, StringComparison.Ordinal);
        Assert.Empty(Queries(subclass));

        var root = FromHibernate(ORMEnum.Dapper, "select p.partyId from Party p");
        Assert.DoesNotContain(root.Records, r => r.Kind == ConversionRecordKind.Failure && r.Feature is not null);
        Assert.Single(Queries(root));
    }

    [Fact]
    public void AHierarchyReachesAnEntityThroughAMappedSuperclass()
    {
        var result = ConversionHandler.Convert(ORMEnum.Hibernate, ORMEnum.Dapper,
        [
            Unit("Shop.java", ConversionContentType.Java, """
                package shop;

                import jakarta.persistence.*;

                @Entity
                class Party {
                    @Id
                    private Integer partyId;
                }

                @MappedSuperclass
                abstract class Rated extends Party {
                    private Integer rating;
                }

                @Entity
                class Buyer extends Rated {
                    private Integer creditLimit;
                }
                """),
            Unit("Query.jpql", ConversionContentType.JpqlQuery, "select b.creditLimit from Buyer b"),
        ]);

        Assert.Contains("its base class 'Party'", Assert.Single(result.Records, r => ReadsElsewhere(r, "Buyer")).Reason, StringComparison.Ordinal);
    }

    /// <summary>
    /// A table-per-class root reads the tables of its subclasses united with its own, so the
    /// base class is no table to read either - in each of the three frameworks that map one.
    /// </summary>
    [Fact]
    public void TheRootOfATablePerClassHierarchyReadsTheTablesOfItsSubclasses()
    {
        var jpa = ConversionHandler.Convert(ORMEnum.Hibernate, ORMEnum.Dapper,
        [
            Unit("Shop.java", ConversionContentType.Java, """
                package shop;

                import jakarta.persistence.*;

                @Entity
                @Inheritance(strategy = InheritanceType.TABLE_PER_CLASS)
                class Party {
                    @Id
                    private Integer partyId;
                }

                @Entity
                class Buyer extends Party {
                }
                """),
            Unit("Query.jpql", ConversionContentType.JpqlQuery, "select p.partyId from Party p"),
        ]);
        Assert.Contains("@Inheritance(strategy = TABLE_PER_CLASS) unites", Assert.Single(jpa.Records, r => ReadsElsewhere(r, "Party")).Reason, StringComparison.Ordinal);

        var nhibernate = ConversionHandler.Convert(ORMEnum.NHibernate, ORMEnum.Dapper,
        [
            Unit("Shop.cs", ConversionContentType.CSharp, ShopClasses),
            Unit("Shop.hbm.xml", ConversionContentType.XML, """
                <?xml version="1.0" encoding="utf-8"?>
                <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
                  <class name="Party" table="Parties">
                    <id name="PartyId"><generator class="assigned" /></id>
                    <property name="Name" />
                  </class>
                  <union-subclass name="Buyer" table="Buyers" extends="Party">
                    <property name="CreditLimit" />
                  </union-subclass>
                </hibernate-mapping>
                """),
            Unit("Query.hql", ConversionContentType.HqlQuery, "select p.PartyId as PartyId from Party p"),
        ]);
        Assert.Contains("<union-subclass name=\"Buyer\"> unites", Assert.Single(nhibernate.Records, r => ReadsElsewhere(r, "Party")).Reason, StringComparison.Ordinal);

        var efCore = ConversionHandler.Convert(ORMEnum.EFCore, ORMEnum.Dapper,
        [
            Unit("Model.cs", ConversionContentType.CSharp, EfEntities),
            Unit("ShopContext.cs", ConversionContentType.CSharp, """
                public class ShopContext : DbContext
                {
                    public DbSet<Party> Parties { get; set; } = null!;

                    public DbSet<Buyer> Buyers { get; set; } = null!;

                    protected override void OnModelCreating(ModelBuilder modelBuilder)
                    {
                        modelBuilder.Entity<Party>().UseTpcMappingStrategy();
                    }
                }
                """),
            Unit("Query.cs", ConversionContentType.CSharp, """
                public static class TheQuery
                {
                    public static object Query(ShopContext ctx) => ctx.Parties.Where(p => p.PartyId > 5).ToList();
                }
                """),
        ]);
        Assert.Contains("UseTpcMappingStrategy()", Assert.Single(efCore.Records, r => ReadsElsewhere(r, "Party")).Reason, StringComparison.Ordinal);
    }

    /* ---- EF Core -------------------------------------------------------------------- */

    private const string EfEntities = """
        public class BaseEntity
        {
            public int Id { get; set; }

            public DateTime CreatedAt { get; set; }
        }

        public class Order : BaseEntity
        {
            public decimal Total { get; set; }

            public string Label => "#" + Id + " (" + Total + ")";
        }

        public class Party
        {
            public int PartyId { get; set; }
        }

        public class Buyer : Party
        {
            public int CreditLimit { get; set; }
        }
        """;

    private const string EfContext = """
        public class ShopContext : DbContext
        {
            public DbSet<Order> Orders { get; set; } = null!;

            public DbSet<Party> Parties { get; set; } = null!;

            public DbSet<Buyer> Buyers { get; set; } = null!;
        }
        """;

    private static ConversionResult FromEFCore(string query, bool withContext = true, ORMEnum target = ORMEnum.Dapper)
    {
        var units = new List<ConversionSource> { Unit("Model.cs", ConversionContentType.CSharp, EfEntities) };
        if (withContext)
        {
            units.Add(Unit("ShopContext.cs", ConversionContentType.CSharp, EfContext));
        }

        units.Add(Unit("Query.cs", ConversionContentType.CSharp, $$"""
            public static class TheQuery
            {
                public static object Query(ShopContext ctx) => {{query}};
            }
            """));

        return ConversionHandler.Convert(ORMEnum.EFCore, target, units);
    }

    /// <summary>
    /// A computed property - no setter, a getter that is code - is mapped by no framework; EF
    /// Core evaluates it in the client after the query. The entity remembers it like a member
    /// that left the model, and a query that names it is refused rather than written over a
    /// column of its name.
    /// </summary>
    [Theory]
    [InlineData(ORMEnum.Dapper)]
    [InlineData(ORMEnum.EFCore)]
    [InlineData(ORMEnum.NHibernate)]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.MyBatis)]
    public void AQueryThatNamesAComputedPropertyIsRefusedByName(ORMEnum target)
    {
        var result = FromEFCore("ctx.Orders.Select(o => new { o.Total, o.Label }).ToList()", target: target);

        var refusal = Assert.Single(result.Records, r => NamesAnExcludedMember(r, "Order", "Label"));
        Assert.Contains("computed property", refusal.Reason, StringComparison.Ordinal);
        Assert.Empty(Queries(result));
    }

    [Theory]
    [InlineData("ctx.Buyers.Where(b => b.CreditLimit > 5).ToList()")]
    [InlineData("ctx.Buyers.IgnoreQueryFilters().Where(b => b.CreditLimit > 5).ToList()")]
    public void ADerivedClassOfAnEntityTypeIsReadThroughTheHierarchyWhateverTheQueryIgnores(string query)
    {
        var result = FromEFCore(query);

        Assert.Single(result.Records, r => ReadsElsewhere(r, "Buyer"));
        Assert.Empty(Queries(result));
    }

    [Fact]
    public void ABaseClassTheContextLeavesOutMakesNoHierarchyAndItsMembersAreNotCarried()
    {
        var own = FromEFCore("ctx.Orders.Where(o => o.Total > 5).Select(o => o.Total).ToList()");
        Assert.DoesNotContain(own.Records, r => r.Kind == ConversionRecordKind.Failure && r.Feature is not null);
        Assert.Single(Queries(own));

        var inherited = FromEFCore("ctx.Orders.Where(o => o.Id > 5).Select(o => o.Total).ToList()");
        var refusal = Assert.Single(inherited.Records, r => NamesAnExcludedMember(r, "Order", "Id"));
        Assert.Contains("its base class 'BaseEntity'", refusal.Reason, StringComparison.Ordinal);
        Assert.Empty(Queries(inherited));
    }

    [Fact]
    public void WithoutAContextABaseClassOfTheConversionIsTakenForAnEntityType()
    {
        var result = FromEFCore("ctx.Set<Order>().Where(o => o.Total > 5).ToList()", withContext: false);

        Assert.Single(result.Records, r => ReadsElsewhere(r, "Order"));
        Assert.Empty(Queries(result));
    }
}
