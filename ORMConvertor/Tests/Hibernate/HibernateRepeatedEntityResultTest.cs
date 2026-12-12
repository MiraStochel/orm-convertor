using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Hibernate;

/// <summary>
/// Hibernate hands a result of one entity over with each entity once, whatever repeated its
/// row, and a native query handed the entity class holds it once for each row (measured in
/// <c>EntityResultClaimsTest</c> of the Java suite). A query written into Hibernate that
/// selects one whole entity over a row source that may repeat its row - without DISTINCT, so
/// that the source returns the entity once for each row - therefore goes out in native SQL,
/// with a record (decision 229); its HQL would return fewer rows. A join onto the whole key of
/// the joined entity repeats nothing, DISTINCT and values are the same rows in HQL, and
/// EclipseLink hands the rows over as SQL returns them - those stay in the query language.
/// The sources here are EclipseLink's, which reads each as it stands.
/// </summary>
public class HibernateRepeatedEntityResultTest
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

    private static ConversionResult Convert(string jpql, ORMEnum target = ORMEnum.Hibernate, ORMEnum source = ORMEnum.EclipseLink)
        => ConversionHandler.Convert(source, target,
        [
            new ConversionSource { ContentType = ConversionContentType.Java, Content = Parent, Name = "Parent.java" },
            new ConversionSource { ContentType = ConversionContentType.Java, Content = Child, Name = "Child.java" },
            new ConversionSource { ContentType = ConversionContentType.JpqlQuery, Content = jpql, Name = "Query.jpql" },
        ]);

    private static bool KeepsTheRowsInNativeSql(ConversionRecord record)
        => record.Kind == ConversionRecordKind.Fallback
           && record.Feature == QueryFeature.Projection
           && record.Reason.Contains("Hibernate hands each entity of a result of one entity over once", StringComparison.Ordinal)
           && record.Reason.Contains("so its JPQL would return fewer rows, so the whole query was written in the native SQL", StringComparison.Ordinal);

    [Theory]
    [InlineData("select p from Parent p join p.children c", "Parent", "a join onto 'Children'")]
    [InlineData("select p from Parent p left join p.children c where c.id > 3 order by p.name", "Parent", "a join onto 'Children'")]
    [InlineData("select p from Parent p join Child c on c.parent.id = p.id", "Parent", "a join onto 'Children'")]
    [InlineData("select p from Parent p, Child c where c.id = p.id", "Parent", "a join onto 'Children'")]
    [InlineData("select p from Child c join c.parent p", "Parent", "the rows of 'Children', which it is joined onto")]
    public void AnEntitySelectedAloneOverARowSourceThatMayRepeatItIsWrittenInNativeSql(string jpql, string entity, string by)
    {
        var result = Convert(jpql);

        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        var record = Assert.Single(result.Records, KeepsTheRowsInNativeSql);
        Assert.Contains($"selects the entity 'p' alone over {by}", record.Reason, StringComparison.Ordinal);

        Assert.DoesNotContain(result.Sources, s => s.ContentType == ConversionContentType.JpqlQuery);
        var sql = Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.SqlQuery).Content;
        Assert.StartsWith("SELECT p.*", sql, StringComparison.Ordinal);
        Assert.DoesNotContain("DISTINCT", sql, StringComparison.Ordinal);

        var method = Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.JavaQuery).Content;
        Assert.Contains("em.createNativeQuery(\"\"\"", method, StringComparison.Ordinal);
        Assert.Contains($"\"\"\", {entity}.class)", method, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("select c from Child c join c.parent p where p.name = 'x'", "select c")]
    [InlineData("select c from Child c join Parent p on p.id = c.parent.id", "select c")]
    [InlineData("select c from Child c left join Parent p on p.id = c.id and p.name = 'x'", "select c")]
    [InlineData("select p from Parent p where p.name = 'x'", "select p")]
    [InlineData("select distinct p from Parent p join p.children c", "select distinct p")]
    [InlineData("select p.name from Parent p join p.children c", "select p.name")]
    [InlineData("select p from Parent p where exists (select c from Child c join c.parent q where q.id = p.id)", "select p")]
    public void WhatRepeatsNoEntityOrHandsRowsOverStaysInTheQueryLanguage(string jpql, string select)
    {
        var result = Convert(jpql);

        Assert.DoesNotContain(result.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback);
        var written = Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.JpqlQuery).Content;
        Assert.StartsWith(select + "\n", written.Replace("\r\n", "\n", StringComparison.Ordinal), StringComparison.Ordinal);
    }

    /// <summary>EclipseLink hands the rows over as SQL returns them, so the same query stays JPQL there.</summary>
    [Theory]
    [InlineData("select p from Parent p join p.children c")]
    [InlineData("select p from Child c join c.parent p")]
    public void TheOtherImplementationKeepsTheQueryInItsLanguage(string jpql)
    {
        var result = Convert(jpql, ORMEnum.EclipseLink);

        Assert.DoesNotContain(result.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback);
        var written = Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.JpqlQuery).Content;
        Assert.StartsWith("select p\n", written.Replace("\r\n", "\n", StringComparison.Ordinal), StringComparison.Ordinal);
    }

    /// <summary>A source of Hibernate is read as DISTINCT (decision 227), which Hibernate writes in its language.</summary>
    [Fact]
    public void TheSameQueryOfAHibernateSourceIsWrittenAsDistinct()
    {
        var result = Convert("select p from Parent p join p.children c", ORMEnum.Hibernate, ORMEnum.Hibernate);

        Assert.DoesNotContain(result.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback);
        var written = Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.JpqlQuery).Content;
        Assert.StartsWith("select distinct p\n", written.Replace("\r\n", "\n", StringComparison.Ordinal), StringComparison.Ordinal);
    }
}
