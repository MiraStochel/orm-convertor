using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// A query that navigates a many-to-many collection whose junction entity the conversion
/// synthesized (decision 005). The model holds the collection as the one-to-many towards the
/// junction entity, while the query of the source reaches the entity behind it, two joins
/// away. Read by the relation as it stands, the path joined the junction table under the
/// alias of the far entity: <c>select s from Product p join p.suppliers s</c> returned junction
/// rows, and an attribute of the far entity was written against the junction table - or, where
/// a parameter stood beside it, refused as a parameter without a type. The relation keeps the
/// entity it held (<c>Relation.ManyToManyTarget</c>) and every reader that navigates
/// relations refuses the path by name, as it refuses a many-to-many without a junction entity.
/// </summary>
public class ManyToManyNavigationTest
{
    private static ConversionSource Unit(string name, ConversionContentType type, string content)
        => new() { Name = name, ContentType = type, Content = content };

    private static readonly ConversionSource[] NHibernateEntities =
    [
        Unit("Supplier.cs", ConversionContentType.CSharp, """
            namespace Shop;

            public class Supplier
            {
                public virtual int SupplierId { get; set; }

                public virtual string SupplierName { get; set; } = string.Empty;

                public virtual IList<Product> Products { get; set; } = new List<Product>();
            }
            """),
        Unit("Product.cs", ConversionContentType.CSharp, """
            namespace Shop;

            public class Product
            {
                public virtual int ProductId { get; set; }

                public virtual string ProductName { get; set; } = string.Empty;

                public virtual IList<Supplier> Suppliers { get; set; } = new List<Supplier>();
            }
            """),
        Unit("Shop.hbm.xml", ConversionContentType.XML, """
            <?xml version="1.0" encoding="utf-8" ?>
            <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
                <class name="Supplier" table="Suppliers">
                    <id name="SupplierId" column="SupplierId" type="int"><generator class="identity" /></id>
                    <property name="SupplierName" not-null="true" length="100" />
                    <bag name="Products" table="ProductSuppliers">
                        <key column="SupplierId" />
                        <many-to-many class="Product" column="ProductId" />
                    </bag>
                </class>
                <class name="Product" table="Products">
                    <id name="ProductId" column="ProductId" type="int"><generator class="identity" /></id>
                    <property name="ProductName" not-null="true" length="100" />
                    <bag name="Suppliers" table="ProductSuppliers">
                        <key column="ProductId" />
                        <many-to-many class="Supplier" column="SupplierId" />
                    </bag>
                </class>
            </hibernate-mapping>
            """),
    ];

    private static readonly ConversionSource[] HibernateEntities =
    [
        Unit("Product.java", ConversionContentType.Java, """
            package shop;

            import jakarta.persistence.*;
            import java.util.Set;

            @Entity
            @Table(name = "Products")
            public class Product {
                @Id
                @Column(name = "ProductId")
                private Integer productId;

                @Column(name = "ProductName", length = 100, nullable = false)
                private String productName;

                @ManyToMany
                @JoinTable(name = "ProductSuppliers",
                    joinColumns = @JoinColumn(name = "ProductId"),
                    inverseJoinColumns = @JoinColumn(name = "SupplierId"))
                private Set<Supplier> suppliers;
            }
            """),
        Unit("Supplier.java", ConversionContentType.Java, """
            package shop;

            import jakarta.persistence.*;
            import java.util.Set;

            @Entity
            @Table(name = "Suppliers")
            public class Supplier {
                @Id
                @Column(name = "SupplierId")
                private Integer supplierId;

                @Column(name = "SupplierName", length = 100, nullable = false)
                private String supplierName;

                @ManyToMany(mappedBy = "suppliers")
                private Set<Product> products;
            }
            """),
    ];

    private static ConversionResult Convert(ORMEnum source, ORMEnum target, ConversionSource[] entities, ConversionSource query)
        => ConversionHandler.Convert(source, target, [.. entities, query]);

    private static void AssertRefusedAsManyToMany(ConversionResult result, QueryFeature feature)
    {
        var refusal = Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Failure);

        Assert.Equal(feature, refusal.Feature);
        Assert.Contains("crosses the many-to-many relation to 'Supplier', whose rows are reached over the junction entity 'ProductSupplier' by two joins", refusal.Reason, StringComparison.Ordinal);
        Assert.DoesNotContain(result.Sources, s => s.ContentType is ConversionContentType.SqlQuery or ConversionContentType.CSharpQuery);
    }

    [Fact]
    public void AQueryThatDoesNotNavigateTheCollectionIsRead()
    {
        var result = Convert(ORMEnum.Hibernate, ORMEnum.Dapper, HibernateEntities,
            Unit("q.jpql", ConversionContentType.JpqlQuery, "select p.productName from Product p"));

        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Convention && r.Entity == "ProductSupplier");
    }

    [Theory]
    [InlineData("select p.productName from Product p join p.suppliers s where s.supplierName = 'Acme'")]
    [InlineData("select s from Product p join p.suppliers s")]
    [InlineData("select s.supplierName from Product p left join p.suppliers s")]
    [InlineData("select p.productName from Product p join p.suppliers s where s.supplierName = :name")]
    public void AJpqlJoinAlongTheCollectionIsRefused(string jpql)
        => AssertRefusedAsManyToMany(
            Convert(ORMEnum.Hibernate, ORMEnum.Dapper, HibernateEntities, Unit("q.jpql", ConversionContentType.JpqlQuery, jpql)),
            QueryFeature.Join);

    [Theory]
    [InlineData("select p.ProductName from Product p join p.Suppliers s where s.SupplierName = 'Acme'")]
    [InlineData("select s from Product p join p.Suppliers s")]
    public void AnHqlJoinAlongTheCollectionIsRefused(string hql)
        => AssertRefusedAsManyToMany(
            Convert(ORMEnum.NHibernate, ORMEnum.Dapper, NHibernateEntities, Unit("q.hql", ConversionContentType.HqlQuery, hql)),
            QueryFeature.Join);

    /// <summary>The shape that was refused as a parameter without a type: the record names the relation now.</summary>
    [Theory]
    [InlineData("session.Query<Product>().Where(p => p.Suppliers.Any(s => s.SupplierName == name)).ToList()", QueryFeature.Subquery)]
    [InlineData("session.Query<Product>().Where(p => p.Suppliers.Any(s => s.SupplierName == \"Acme\")).ToList()", QueryFeature.Subquery)]
    [InlineData("session.Query<Product>().SelectMany(p => p.Suppliers).ToList()", QueryFeature.Join)]
    public void ALinqNavigationOfTheCollectionIsRefused(string chain, QueryFeature feature)
        => AssertRefusedAsManyToMany(
            Convert(ORMEnum.NHibernate, ORMEnum.Dapper, NHibernateEntities, Unit("Queries.cs", ConversionContentType.CSharp, $$"""
                using NHibernate;
                using NHibernate.Linq;

                namespace Shop;

                public class Queries
                {
                    public object Find(ISession session, string name)
                        => {{chain}};
                }
                """)),
            feature);
}
