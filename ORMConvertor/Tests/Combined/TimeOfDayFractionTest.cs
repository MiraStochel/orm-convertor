using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using EclipseLinkWrappers;
using HibernateWrappers;
using JakartaPersistence;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using NHibernateWrappers;

namespace Tests.Combined;

/// <summary>
/// A time of day in the queries of the JPA targets (decision 236). Hibernate binds a LocalTime
/// parameter as a datetime or at milliseconds, so its JPQL and its native SQL bind the ISO
/// text and convert it, and a collection of times of day is refused; EclipseLink binds the
/// value whole and keeps the parameter as it is. A time of day an implementation returns at
/// milliseconds - Hibernate's and EclipseLink's native SQL without an entity class,
/// EclipseLink's coalesce - is written with a loss of the fraction. What each implementation
/// does is measured by TimeOfDayFractionClaimsTest of both packages of the Java suite.
/// </summary>
public class TimeOfDayFractionTest
{
    private static EntityMap Customers()
    {
        var id = new Property { Name = "CustomerID", Type = LangType.Scalar(ScalarType.Int) };
        var opensAt = new Property { Name = "OpensAt", Type = LangType.Scalar(ScalarType.TimeOfDay) };
        var closesAt = new Property { Name = "ClosesAt", Type = LangType.Scalar(ScalarType.TimeOfDay) };

        return new EntityMap
        {
            Entity = new Entity { Name = "Customer", Properties = [id, opensAt, closesAt] },
            Table = "Customers",
            Schema = "Sales",
            PropertyMaps =
            [
                new PropertyMap { Property = id, ColumnName = "CustomerID" },
                new PropertyMap { Property = opensAt, ColumnName = "OpensAt", Type = DatabaseType.Time, Precision = 7 },
                new PropertyMap { Property = closesAt, ColumnName = "ClosesAt", Type = DatabaseType.Time, Precision = 7 },
            ],
        };
    }

    private static AbstractQueryBuilder Jpql(AbstractQueryBuilder builder, string jpql)
    {
        builder.EntityMaps = [Customers()];
        new HibernateJpqlQueryParser(() => builder).Parse(ConversionContentType.JpqlQuery, jpql, [Customers()]);
        return builder;
    }

    private static AbstractQueryBuilder Hql(AbstractQueryBuilder builder, string hql)
    {
        builder.EntityMaps = [Customers()];
        new NHibernateHqlQueryParser(() => builder).Parse(ConversionContentType.HqlQuery, hql, [Customers()]);
        return builder;
    }

    private static string Artifact(AbstractQueryBuilder builder, ConversionContentType type)
    {
        var outputs = builder.Build();
        Assert.True(!builder.Records.Any(r => r.Kind == ConversionRecordKind.Failure), string.Join(" | ", builder.Records.Select(r => r.Reason)));
        return outputs.Single(s => s.ContentType == type).Content.Replace("\r\n", "\n", StringComparison.Ordinal);
    }

    private static JpaNativeSqlQueryBuilder Native(ORMEnum implementation)
        => implementation == ORMEnum.Hibernate
            ? new JpaNativeSqlQueryBuilder(HibernateDescriptor.Instance, HibernateDescriptor.Profile)
            : new JpaNativeSqlQueryBuilder(EclipseLinkDescriptor.Instance, EclipseLinkDescriptor.Profile);

    private static bool LosesTheFraction(ConversionRecord record)
        => record.Kind == ConversionRecordKind.Loss && record.Reason.Contains("through java.sql.Time, at milliseconds", StringComparison.Ordinal);

    // ---- Hibernate binds the ISO text and converts it ---------------------------------

    [Fact]
    public void HibernateBindsATimeOfDayAsItsTextAndConvertsIt()
    {
        var builder = Hql(new HibernateJpqlQueryBuilder(), "from Customer c where c.OpensAt > :t and c.CustomerID = :id");

        Assert.Contains("where c.OpensAt > cast(:t as LocalTime) and c.CustomerID = :id", Artifact(builder, ConversionContentType.JpqlQuery));
        var method = Artifact(builder, ConversionContentType.JavaQuery);
        Assert.Contains("(EntityManager em, LocalTime t, int id)", method);
        Assert.Contains(".setParameter(\"t\", java.time.format.DateTimeFormatter.ISO_LOCAL_TIME.format(t))", method);
        Assert.Contains(".setParameter(\"id\", id)", method);
    }

    [Fact]
    public void APositionalTimeOfDayIsConvertedToo()
    {
        var builder = Jpql(new HibernateJpqlQueryBuilder(), "select c from Customer c where c.OpensAt = ?1");

        Assert.Contains("where c.OpensAt = cast(?1 as LocalTime)", Artifact(builder, ConversionContentType.JpqlQuery));
        Assert.Contains(".setParameter(1, java.time.format.DateTimeFormatter.ISO_LOCAL_TIME.format(p1))", Artifact(builder, ConversionContentType.JavaQuery));
    }

    [Fact]
    public void EclipseLinkBindsTheValueAsItIs()
    {
        var builder = Hql(new EclipseLinkJpqlQueryBuilder(), "from Customer c where c.OpensAt > :t");

        Assert.Contains("where c.OpensAt > :t", Artifact(builder, ConversionContentType.JpqlQuery));
        Assert.Contains(".setParameter(\"t\", t)", Artifact(builder, ConversionContentType.JavaQuery));
    }

    [Fact]
    public void HibernateNativeSqlConvertsTheBoundText()
    {
        var builder = Hql(Native(ORMEnum.Hibernate), "from Customer c where c.OpensAt > :t");

        var method = Artifact(builder, ConversionContentType.JavaQuery);
        Assert.Contains("c.OpensAt > cast(?1 as time)", method);
        Assert.Contains(".setParameter(1, java.time.format.DateTimeFormatter.ISO_LOCAL_TIME.format(t))", method);
    }

    [Fact]
    public void EclipseLinkNativeSqlBindsTheValueAsItIs()
    {
        var method = Artifact(Hql(Native(ORMEnum.EclipseLink), "from Customer c where c.OpensAt > :t"), ConversionContentType.JavaQuery);

        Assert.Contains("c.OpensAt > ?1", method);
        Assert.Contains(".setParameter(1, t)", method);
    }

    [Fact]
    public void ACollectionOfTimesOfDayIsRefusedInHibernate()
    {
        var builder = Jpql(new HibernateJpqlQueryBuilder(), "select c from Customer c where c.OpensAt in :ts");

        Assert.Empty(builder.Build());
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Failure
            && r.Feature == QueryFeature.QueryParameter
            && r.Reason.Contains("the collection parameter 'ts'", StringComparison.Ordinal));

        var native = Jpql(Native(ORMEnum.Hibernate), "select c from Customer c where c.OpensAt in :ts");
        Assert.Empty(native.Build());
        Assert.Contains(native.Records, r => r.Kind == ConversionRecordKind.Failure && r.Feature == QueryFeature.QueryParameter);

        Assert.Contains("c.OpensAt in :ts", Artifact(Jpql(new EclipseLinkJpqlQueryBuilder(), "select c from Customer c where c.OpensAt in :ts"), ConversionContentType.JpqlQuery));
    }

    // ---- Reading back what the builders write -------------------------------------------

    [Theory]
    [InlineData("select c.CustomerID from Customer c where c.OpensAt > cast(:t as LocalTime)")]
    [InlineData("select c.CustomerID from Customer c where c.OpensAt > cast(:t as time)")]
    public void AConvertedParameterReadsAsTheParameter(string jpql)
    {
        Assert.Contains("WHERE c.OpensAt > @t", Artifact(Jpql(new DapperSqlQueryBuilder(), jpql), ConversionContentType.SqlQuery));

        var hibernate = Jpql(new HibernateJpqlQueryBuilder(), jpql);
        Assert.Contains("c.OpensAt > cast(:t as LocalTime)", Artifact(hibernate, ConversionContentType.JpqlQuery));
        Assert.DoesNotContain(hibernate.Records, r => r.Kind is ConversionRecordKind.Loss or ConversionRecordKind.Fallback);
    }

    [Fact]
    public void AParameterConvertedIntoATimeInSqlReadsAsTheParameter()
    {
        var builder = new HibernateJpqlQueryBuilder { EntityMaps = [Customers()] };
        new HibernateJpqlQueryParser(() => builder).Parse(
            ConversionContentType.Java,
            """
            public static Query opening(EntityManager em, LocalTime t) {
                return em.createNativeQuery("select c.CustomerID from Sales.Customers c where c.OpensAt > cast(?1 as time)")
                    .setParameter(1, t.toString());
            }
            """,
            [Customers()]);

        Assert.Contains("c.OpensAt > cast(?1 as LocalTime)", Artifact(builder, ConversionContentType.JpqlQuery));
    }

    [Fact]
    public void AConversionIntoATimeOfLowerPrecisionStaysUnread()
    {
        var builder = new DapperSqlQueryBuilder { EntityMaps = [Customers()] };
        new HibernateJpqlQueryParser(() => builder).Parse(
            ConversionContentType.Java,
            """
            public static Query opening(EntityManager em, LocalTime t) {
                return em.createNativeQuery("select c.CustomerID from Sales.Customers c where c.OpensAt > cast(?1 as time(3))")
                    .setParameter(1, t);
            }
            """,
            [Customers()]);

        Assert.Empty(builder.Build());
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
    }

    // ---- What comes back at milliseconds is recorded ------------------------------------

    [Theory]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.EclipseLink)]
    public void ATimeOfDayProjectedByNativeSqlLosesItsFraction(ORMEnum implementation)
    {
        var projected = Hql(Native(implementation), "select c.OpensAt from Customer c");
        Artifact(projected, ConversionContentType.JavaQuery);
        Assert.Contains(projected.Records, r => LosesTheFraction(r) && r.Reason.Contains("'OpensAt'", StringComparison.Ordinal));

        var whole = Hql(Native(implementation), "from Customer c");
        Artifact(whole, ConversionContentType.JavaQuery);
        Assert.DoesNotContain(whole.Records, LosesTheFraction);
    }

    [Fact]
    public void ACoalesceOfTimesOfDayLosesItsFractionInEclipseLink()
    {
        const string hql = "select coalesce(c.OpensAt, c.ClosesAt) as Opening from Customer c";

        var eclipseLink = Hql(new EclipseLinkJpqlQueryBuilder(), hql);
        Assert.Contains("coalesce(c.OpensAt, c.ClosesAt)", Artifact(eclipseLink, ConversionContentType.JpqlQuery));
        Assert.Contains(eclipseLink.Records, LosesTheFraction);

        var hibernate = Hql(new HibernateJpqlQueryBuilder(), hql);
        Artifact(hibernate, ConversionContentType.JpqlQuery);
        Assert.DoesNotContain(hibernate.Records, LosesTheFraction);

        var column = Hql(new EclipseLinkJpqlQueryBuilder(), "select c.OpensAt from Customer c");
        Artifact(column, ConversionContentType.JpqlQuery);
        Assert.DoesNotContain(column.Records, LosesTheFraction);
    }
}
