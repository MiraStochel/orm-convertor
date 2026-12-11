using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Hibernate;

/// <summary>
/// Hibernate hands a result of one entity over with each entity once, whatever repeated its
/// row (decision 227, measured in <c>EntityResultClaimsTest</c> of the Java suite), so a query
/// of the Hibernate source that selects one entity over a row source that may repeat its row
/// is read as <c>select distinct</c>, with a record; under a slice, or ordered by a value
/// outside the selected entity, it has no such reading and is refused. A join along a
/// single-valued association repeats nothing, values and pairs are handed over row by row,
/// and EclipseLink hands the rows over as SQL returns them - those are read as before. The
/// fetch of a join changes no rows and stays a loss.
/// </summary>
public class HibernateEntityResultTest
{
    private const string Parent = """
        package shop;

        import jakarta.persistence.*;
        import java.util.*;

        @Entity
        @Table(name = "Parents")
        public class Parent {
            @Id
            @Column(name = "Id")
            private Integer id;

            @Column(name = "Name")
            private String name;

            @OneToMany(mappedBy = "parent")
            private List<Child> children;
        }
        """;

    private const string Child = """
        package shop;

        import jakarta.persistence.*;

        @Entity
        @Table(name = "Children")
        public class Child {
            @Id
            @Column(name = "Id")
            private Integer id;

            @ManyToOne
            @JoinColumn(name = "ParentId")
            private Parent parent;
        }
        """;

    private static ConversionResult Convert(string jpql, ORMEnum source = ORMEnum.Hibernate)
        => ConversionHandler.Convert(source, ORMEnum.Dapper,
        [
            new ConversionSource { ContentType = ConversionContentType.Java, Content = Parent, Name = "Parent.java" },
            new ConversionSource { ContentType = ConversionContentType.Java, Content = Child, Name = "Child.java" },
            new ConversionSource { ContentType = ConversionContentType.JpqlQuery, Content = jpql, Name = "Query.jpql" },
        ]);

    private static string Sql(ConversionResult result)
        => Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.SqlQuery).Content;

    private static bool ReadsAsDistinct(ConversionRecord record)
        => record.Kind == ConversionRecordKind.Convention
           && record.Reason.Contains("Hibernate hands each entity of such a result over once; the query was read as select distinct", StringComparison.Ordinal);

    [Theory]
    [InlineData("select p from Parent p join p.children c")]
    [InlineData("select p from Parent p join fetch p.children")]
    [InlineData("select p from Parent p left join p.children c where c.id > 3 order by p.name")]
    [InlineData("select p from Parent p join Child c on c.parent.id = p.id")]
    [InlineData("select p from Parent p, Child c where c.id = p.id")]
    [InlineData("select p from Child c join c.parent p")]
    public void AnEntitySelectedAloneOverARowSourceThatMayRepeatItIsReadAsDistinct(string jpql)
    {
        var result = Convert(jpql);

        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Single(result.Records, ReadsAsDistinct);
        Assert.StartsWith("SELECT DISTINCT p.*", Sql(result), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("select c from Child c join c.parent p where p.name = 'x'")]
    [InlineData("select c from Child c where c.parent.name = 'x'")]
    [InlineData("select p from Parent p where p.name = 'x'")]
    [InlineData("select p.name from Parent p join p.children c")]
    [InlineData("select p.id, c.id from Parent p join p.children c")]
    [InlineData("select distinct p from Parent p join p.children c")]
    public void WhatRepeatsNoEntityOrHandsRowsOverIsReadAsItStands(string jpql)
    {
        var result = Convert(jpql);

        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.DoesNotContain(result.Records, ReadsAsDistinct);
        Assert.Equal(jpql.StartsWith("select distinct", StringComparison.Ordinal), Sql(result).StartsWith("SELECT DISTINCT", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("select p from Parent p join p.children c limit 2", QueryFeature.Pagination, "after the rows are sliced")]
    [InlineData("select p from Parent p join p.children c order by c.id", QueryFeature.Ordering, "SQL does not order a DISTINCT result by a value outside the selected row")]
    public void ASliceAndAnOrderingOutsideTheEntityHaveNoSuchReading(string jpql, QueryFeature feature, string reason)
    {
        var result = Convert(jpql);

        var refusal = Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Equal(feature, refusal.Feature);
        Assert.Contains(reason, refusal.Reason, StringComparison.Ordinal);
        Assert.DoesNotContain(result.Sources, s => s.ContentType == ConversionContentType.SqlQuery);
    }

    [Fact]
    public void TheSliceOfTheQueryObjectIsASliceToo()
    {
        const string code = """
            package shop;

            import java.util.List;
            import org.hibernate.Session;

            public class Repository {
                public List<Parent> firstParents(Session session) {
                    return session.createSelectionQuery("select p from Parent p join p.children c", Parent.class).setMaxResults(2).getResultList();
                }
            }
            """;

        var result = ConversionHandler.Convert(ORMEnum.Hibernate, ORMEnum.Dapper,
        [
            new ConversionSource { ContentType = ConversionContentType.Java, Content = Parent, Name = "Parent.java" },
            new ConversionSource { ContentType = ConversionContentType.Java, Content = Child, Name = "Child.java" },
            new ConversionSource { ContentType = ConversionContentType.Java, Content = code, Name = "Repository.java" },
        ]);

        var refusal = Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Equal(QueryFeature.Pagination, refusal.Feature);
        Assert.Contains("after the rows are sliced", refusal.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public void EclipseLinkHandsTheRowsOverAsSqlReturnsThem()
    {
        var result = Convert("select p from Parent p join p.children c", ORMEnum.EclipseLink);

        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.DoesNotContain(result.Records, ReadsAsDistinct);
        Assert.StartsWith("SELECT p.*", Sql(result), StringComparison.Ordinal);
    }

    [Fact]
    public void TheFetchOfAJoinStaysALoss()
    {
        var result = Convert("select c from Child c join fetch c.parent");

        Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Loss && r.Reason.Contains("The fetch modifier of a join", StringComparison.Ordinal));
        Assert.DoesNotContain(result.Records, ReadsAsDistinct);
        Assert.StartsWith("SELECT c.*", Sql(result), StringComparison.Ordinal);
    }
}
