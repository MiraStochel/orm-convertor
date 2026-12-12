using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// A path that ends in a single-valued association in the select list of JPQL or HQL -
/// <c>select c.parent from Child c</c> - is the associated entity: the whole row of an
/// implicit inner join along the association (decision 144), where it used to go out as a
/// column named after the navigation, which no table has. What each framework returns is
/// measured (ProjectedAssociationClaimsTest of the Java suite, both packages;
/// NHibernateRowsProviderTest): Hibernate hands each entity over once, so its query is read as
/// select distinct (decision 227); NHibernate returns it row by row; EclipseLink joins outer
/// and returns a null for a row without the association, and is refused by name. As a
/// grouping key the association is refused, as an ordering key dropped with its loss.
/// </summary>
public class ProjectedAssociationTest
{
    private const string Family = """
        package family;

        import jakarta.persistence.*;

        @Entity
        @Table(name = "Parents")
        class Parent {
            @Id
            @Column(name = "id")
            private Integer id;

            @Column(name = "name")
            private String name;
        }

        @Entity
        @Table(name = "Children")
        class Child {
            @Id
            @Column(name = "id")
            private Integer id;

            @ManyToOne
            @JoinColumn(name = "parentId")
            private Parent parent;
        }
        """;

    private const string Classes = """
        namespace Shop;

        public class Category
        {
            public virtual int CategoryId { get; set; }
            public virtual string Name { get; set; }
            public virtual Category? Parent { get; set; }
        }
        """;

    private const string Mapping = """
        <?xml version="1.0" encoding="utf-8"?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
          <class name="Category" table="Categories">
            <id name="CategoryId"><generator class="assigned" /></id>
            <property name="Name" />
            <many-to-one name="Parent" class="Category" column="ParentId" />
          </class>
        </hibernate-mapping>
        """;

    private static ConversionResult FromJpa(ORMEnum source, string jpql)
        => ConversionHandler.Convert(source, ORMEnum.Dapper,
        [
            new ConversionSource { Name = "Family.java", ContentType = ConversionContentType.Java, Content = Family },
            new ConversionSource { Name = "Query.jpql", ContentType = ConversionContentType.JpqlQuery, Content = jpql },
        ]);

    private static ConversionResult FromNHibernate(string hql)
        => ConversionHandler.Convert(ORMEnum.NHibernate, ORMEnum.Dapper,
        [
            new ConversionSource { Name = "Shop.cs", ContentType = ConversionContentType.CSharp, Content = Classes },
            new ConversionSource { Name = "Shop.hbm.xml", ContentType = ConversionContentType.XML, Content = Mapping },
            new ConversionSource { Name = "Query.hql", ContentType = ConversionContentType.HqlQuery, Content = hql },
        ]);

    private static string Sql(ConversionResult result)
        => Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.SqlQuery).Content.Replace("\r\n", "\n");

    [Fact]
    public void HibernateReadsTheAssociatedEntityThroughAnInnerJoinEachOnce()
    {
        var result = FromJpa(ORMEnum.Hibernate, "select c.parent from Child c where c.id > 5");

        Assert.Equal(
            "SELECT DISTINCT c_parent.*\nFROM Children AS c\nINNER JOIN Parents c_parent ON c.parentId = c_parent.id\nWHERE c.id > 5",
            Sql(result));
        Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Convention && r.Feature == QueryFeature.Projection
            && r.Reason.Contains("read as select distinct", StringComparison.Ordinal));
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
    }

    [Fact]
    public void EclipseLinkIsRefusedForTheNullItReturns()
    {
        var result = FromJpa(ORMEnum.EclipseLink, "select c.parent from Child c where c.id > 5");

        var refusal = Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Equal(QueryFeature.Join, refusal.Feature);
        Assert.StartsWith("The projected path 'c.parent' ends in an association, which EclipseLink returns through an outer join", refusal.Reason, StringComparison.Ordinal);
        Assert.DoesNotContain(result.Sources, s => s.ContentType.IsQuery());
    }

    [Fact]
    public void NHibernateReadsItRowByRow()
    {
        var result = FromNHibernate("select c.Parent from Category c where c.CategoryId > 5");

        Assert.Equal(
            "SELECT c_Parent.*\nFROM Categories AS c\nINNER JOIN Categories c_Parent ON c.ParentId = c_Parent.CategoryId\nWHERE c.CategoryId > 5",
            Sql(result));
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
    }

    [Fact]
    public void BesideAValueTheJoinStaysAndTheRowIsALoss()
    {
        var result = FromJpa(ORMEnum.Hibernate, "select c.id, c.parent from Child c");

        // The inner join keeps the rows of the source - a child without a parent is left out.
        Assert.Equal("SELECT c.id\nFROM Children AS c\nINNER JOIN Parents c_parent ON c.parentId = c_parent.id", Sql(result));
        Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Loss && r.Feature == QueryFeature.Projection
            && r.Reason.Contains("The whole row of 'c_parent' is projected beside other columns", StringComparison.Ordinal));
    }

    [Fact]
    public void AsAGroupingKeyItIsRefusedAndAsAnOrderingKeyDropped()
    {
        var grouped = FromJpa(ORMEnum.Hibernate, "select count(c) from Child c group by c.parent");
        var refusal = Assert.Single(grouped.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Contains("the association 'c.parent' as a grouping key", refusal.Reason, StringComparison.Ordinal);

        var ordered = FromJpa(ORMEnum.Hibernate, "select c.id from Child c order by c.parent");
        Assert.Single(ordered.Records, r => r.Kind == ConversionRecordKind.Loss && r.Feature == QueryFeature.Ordering
            && r.Reason.Contains("the association 'c.parent', a whole entity rather than a value", StringComparison.Ordinal));
        Assert.Equal("SELECT c.id\nFROM Children AS c", Sql(ordered));
    }

    [Fact]
    public void TheNullnessOfAnAssociationAClassDeclaresIsItsForeignKey()
    {
        // The class declares the navigation as a property, which used to hide the association
        // from the HQL parser: the test went out over a column named after the navigation.
        var result = FromNHibernate("select c.Name from Category c where c.Parent is null");

        Assert.Equal("SELECT c.Name\nFROM Categories AS c\nWHERE c.ParentId IS NULL", Sql(result));
    }
}
