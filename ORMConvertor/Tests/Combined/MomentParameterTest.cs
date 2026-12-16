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
using MyBatisWrappers;
using NHibernateWrappers;

namespace Tests.Combined;

/// <summary>
/// A moment and a moment with an offset as parameters of the Java targets (decision 237).
/// Hibernate binds a LocalDateTime through java.sql.Timestamp in the zone of the JVM and an
/// OffsetDateTime before 1582 through the Julian calendar, so its JPQL and native SQL bind the
/// ISO text and convert it, as they do a time of day (decision 236); a LocalDate binds exactly.
/// The driver binds a moment as a datetime2, which SQL Server compares with a datetime column
/// only after converting the column, so against a datetime column every Java target converts
/// the parameter into a datetime: EclipseLink in JPQL, Hibernate - which has no name for it -
/// in native SQL, MyBatis in its SQL, a collection inside the &lt;foreach&gt;. Of the .NET targets
/// Dapper binds a moment against a column stated as datetime2 as a DateTime2 and NHibernate
/// converts one against a datetime in native SQL (decision 238). What each implementation does
/// is measured by MomentClaimsTest of the three packages of the Java suite and by
/// Combined/MomentBindingTest.
/// </summary>
public class MomentParameterTest
{
    private static EntityMap Shipments()
    {
        var id = new Property { Name = "ShipmentID", Type = LangType.Scalar(ScalarType.Int) };
        var placed = new Property { Name = "PlacedAt", Type = LangType.Scalar(ScalarType.DateTime) };
        var legacy = new Property { Name = "LoggedAt", Type = LangType.Scalar(ScalarType.DateTime) };
        var minute = new Property { Name = "BookedAt", Type = LangType.Scalar(ScalarType.DateTime) };
        var stamp = new Property { Name = "SentAt", Type = LangType.Scalar(ScalarType.DateTimeOffset) };
        var day = new Property { Name = "Due", Type = LangType.Scalar(ScalarType.Date) };

        return new EntityMap
        {
            Entity = new Entity { Name = "Shipment", Properties = [id, placed, legacy, minute, stamp, day] },
            Table = "Shipments",
            Schema = "Sales",
            PropertyMaps =
            [
                new PropertyMap { Property = id, ColumnName = "ShipmentID" },
                new PropertyMap { Property = placed, ColumnName = "PlacedAt", Type = DatabaseType.Timestamp, Precision = 7 },
                new PropertyMap { Property = legacy, ColumnName = "LoggedAt", Type = DatabaseType.Timestamp, Precision = 3, SourceSqlType = "datetime" },
                new PropertyMap { Property = minute, ColumnName = "BookedAt", Type = DatabaseType.Timestamp, SourceSqlType = "smalldatetime" },
                new PropertyMap { Property = stamp, ColumnName = "SentAt", Type = DatabaseType.TimestampWithTimeZone, Precision = 7 },
                new PropertyMap { Property = day, ColumnName = "Due", Type = DatabaseType.Date },
            ],
        };
    }

    private static AbstractQueryBuilder Hql(AbstractQueryBuilder builder, string hql)
    {
        builder.EntityMaps = [Shipments()];
        new NHibernateHqlQueryParser(() => builder).Parse(ConversionContentType.HqlQuery, hql, [Shipments()]);
        return builder;
    }

    private static AbstractQueryBuilder Jpql(AbstractQueryBuilder builder, string jpql)
    {
        builder.EntityMaps = [Shipments()];
        new HibernateJpqlQueryParser(() => builder).Parse(ConversionContentType.JpqlQuery, jpql, [Shipments()]);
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

    private static void Refused(AbstractQueryBuilder builder, string reason)
    {
        Assert.Empty(builder.Build());
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Failure
            && r.Feature == QueryFeature.QueryParameter
            && r.Reason.Contains(reason, StringComparison.Ordinal));
    }

    private const string Moments = "from Shipment s where s.PlacedAt > :since and s.SentAt < :until and s.Due = :day";

    // ---- Hibernate binds the ISO text of a moment and converts it ---------------------

    [Fact]
    public void HibernateBindsAMomentAndAnOffsetAsTheirTextAndADateAsItIs()
    {
        var builder = Hql(new HibernateJpqlQueryBuilder(), Moments);

        Assert.Contains("where s.PlacedAt > cast(:since as LocalDateTime) and s.SentAt < cast(:until as OffsetDateTime) and s.Due = :day",
            Artifact(builder, ConversionContentType.JpqlQuery));
        var method = Artifact(builder, ConversionContentType.JavaQuery);
        Assert.Contains(".setParameter(\"since\", java.time.format.DateTimeFormatter.ISO_LOCAL_DATE_TIME.format(since))", method);
        Assert.Contains(".setParameter(\"until\", java.time.format.DateTimeFormatter.ISO_OFFSET_DATE_TIME.format(until))", method);
        Assert.Contains(".setParameter(\"day\", day)", method);
    }

    [Fact]
    public void HibernateNativeSqlConvertsTheTextIntoTheTypesOfSqlServer()
    {
        var method = Artifact(Hql(Native(ORMEnum.Hibernate), Moments), ConversionContentType.JavaQuery);

        Assert.Contains("s.PlacedAt > cast(?1 as datetime2) AND s.SentAt < cast(?2 as datetimeoffset) AND s.Due = ?3", method);
        Assert.Contains(".setParameter(1, java.time.format.DateTimeFormatter.ISO_LOCAL_DATE_TIME.format(since))", method);
    }

    [Fact]
    public void EclipseLinkBindsMomentsAsTheyAre()
    {
        var builder = Hql(new EclipseLinkJpqlQueryBuilder(), Moments);

        Assert.Contains("where s.PlacedAt > :since and s.SentAt < :until and s.Due = :day", Artifact(builder, ConversionContentType.JpqlQuery));
        Assert.Contains(".setParameter(\"since\", since)", Artifact(builder, ConversionContentType.JavaQuery));
    }

    /// <summary>A collection of moments has no conversion in IN's place; Hibernate binds it as it binds it, a stated limit.</summary>
    [Fact]
    public void ACollectionOfMomentsIsBoundAsItIsInHibernate()
    {
        var builder = Jpql(new HibernateJpqlQueryBuilder(), "select s from Shipment s where s.PlacedAt in :days");

        Assert.Contains("where s.PlacedAt in :days", Artifact(builder, ConversionContentType.JpqlQuery));
        Assert.Contains(".setParameter(\"days\", days)", Artifact(builder, ConversionContentType.JavaQuery));
    }

    // ---- against a datetime column, the parameter is converted into a datetime --------------

    [Fact]
    public void EclipseLinkConvertsAMomentAgainstADatetimeInJpql()
    {
        var builder = Hql(new EclipseLinkJpqlQueryBuilder(), "from Shipment s where s.LoggedAt >= :at and s.PlacedAt > :since");

        Assert.Contains("where s.LoggedAt >= cast(:at as datetime) and s.PlacedAt > :since", Artifact(builder, ConversionContentType.JpqlQuery));
        Assert.Contains(".setParameter(\"at\", at)", Artifact(builder, ConversionContentType.JavaQuery));

        Assert.Contains("s.LoggedAt >= cast(?1 as datetime)", Artifact(Hql(Native(ORMEnum.EclipseLink), "from Shipment s where s.LoggedAt >= :at"), ConversionContentType.JavaQuery));
    }

    // ---- under the call that writes literals inline, EclipseLink writes the parameter too ----

    private static string Grouped(string predicate)
        => $"select case when s.ShipmentID = 1 then 1 else 0 end as KeyAccount, count(*) as Shipped from Shipment s where {predicate} group by case when s.ShipmentID = 1 then 1 else 0 end";

    /// <summary>
    /// A grouping key with a literal has EclipseLink write the literals of the query inline, and
    /// then it writes a temporal parameter into the text as the JDBC escape, which SQL Server
    /// reads as a datetime (eclipselink/InlineParameterClaimsTest): the query goes out in native
    /// SQL, which binds the parameter as it does without the call - a datetime column's still
    /// converted into a datetime, a collection expanded by the method.
    /// </summary>
    [Theory]
    [InlineData("s.PlacedAt > :since", "since", "s.PlacedAt > ?1")]
    [InlineData("s.Due = :day", "day", "s.Due = ?1")]
    [InlineData("s.SentAt < :until", "until", "s.SentAt < ?1")]
    [InlineData("s.LoggedAt = :logged", "logged", "s.LoggedAt = cast(?1 as datetime)")]
    [InlineData("s.PlacedAt in :days", "days", "s.PlacedAt IN ")]
    public void ATemporalParameterUnderInlineLiteralsGoesToNativeSqlInEclipseLink(string predicate, string name, string native)
    {
        var builder = Jpql(new EclipseLinkJpqlQueryBuilder(), Grouped(predicate));

        var method = Artifact(builder, ConversionContentType.JavaQuery);
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Fallback
            && r.Feature == QueryFeature.QueryParameter
            && r.Reason.Contains($"writes the temporal parameter '{name}' into the text as a JDBC escape", StringComparison.Ordinal));
        Assert.Contains("em.createNativeQuery(", method);
        Assert.Contains(native, method);
        Assert.DoesNotContain("setHint", method);
    }

    /// <summary>A parameter of another scalar under the call stays JPQL, and so does a temporal one in Hibernate, which writes its literals inline without a call.</summary>
    [Fact]
    public void AnotherParameterUnderInlineLiteralsAndHibernateStayJpql()
    {
        var number = Jpql(new EclipseLinkJpqlQueryBuilder(), Grouped("s.ShipmentID > :id"));
        Assert.Contains("where s.ShipmentID > :id", Artifact(number, ConversionContentType.JpqlQuery));
        Assert.Contains(".setHint(QueryHints.BIND_PARAMETERS, HintValues.FALSE)", Artifact(number, ConversionContentType.JavaQuery));

        var hibernate = Jpql(new HibernateJpqlQueryBuilder(), Grouped("s.Due = :day"));
        Assert.Contains("where s.Due = :day", Artifact(hibernate, ConversionContentType.JpqlQuery));
        Assert.DoesNotContain(hibernate.Records, r => r.Kind == ConversionRecordKind.Fallback);
    }

    [Fact]
    public void HibernateWritesAMomentAgainstADatetimeInNativeSql()
    {
        var builder = Hql(new HibernateJpqlQueryBuilder(), "from Shipment s where s.LoggedAt >= :at");

        var method = Artifact(builder, ConversionContentType.JavaQuery);
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Fallback && r.Reason.Contains("no conversion of a parameter into datetime", StringComparison.Ordinal));
        Assert.Contains("em.createNativeQuery(", method);
        Assert.Contains("s.LoggedAt >= cast(cast(?1 as datetime2) as datetime)", method);
        Assert.Contains(".setParameter(1, java.time.format.DateTimeFormatter.ISO_LOCAL_DATE_TIME.format(at))", method);
    }

    [Fact]
    public void MyBatisConvertsAMomentAgainstADatetimeAndInsideTheForeach()
    {
        var scalar = Artifact(Hql(new MyBatisSqlQueryBuilder(), "from Shipment s where s.LoggedAt >= :at and s.PlacedAt > :since"), ConversionContentType.XML);
        Assert.Contains("s.LoggedAt &gt;= CAST(#{at} AS datetime) AND s.PlacedAt &gt; #{since}", scalar);

        var list = Artifact(Jpql(new MyBatisSqlQueryBuilder(), "select s from Shipment s where s.LoggedAt in :ats"), ConversionContentType.XML);
        Assert.Contains("<foreach item=\"item\" collection=\"ats\" open=\"(\" separator=\",\" close=\")\">CAST(#{item} AS datetime)</foreach>", list);
    }

    /// <summary>A smalldatetime converts into a datetime exactly, so a parameter against both is converted too.</summary>
    [Fact]
    public void ASmalldatetimeBesideADatetimeKeepsTheConversion()
    {
        var builder = Hql(new EclipseLinkJpqlQueryBuilder(), "from Shipment s where s.LoggedAt >= :at or s.BookedAt = :at");

        Assert.Contains("s.LoggedAt >= cast(:at as datetime) or s.BookedAt = cast(:at as datetime)", Artifact(builder, ConversionContentType.JpqlQuery));
    }

    // ---- the .NET targets (decision 238) ------------------------------------------------

    /// <summary>Dapper binds a moment against a column stated as datetime2 as a DateTime2, against a datetime as it does by default.</summary>
    [Fact]
    public void DapperBindsAMomentAgainstADatetime2AsDateTime2()
    {
        var method = Artifact(Hql(new DapperSqlQueryBuilder(), "from Shipment s where s.PlacedAt > :since and s.ShipmentID = :id"), ConversionContentType.CSharpQuery);
        Assert.Contains("var parameters = new DynamicParameters();", method);
        Assert.Contains("parameters.Add(\"since\", since, DbType.DateTime2);", method);
        Assert.Contains("parameters.Add(\"id\", id);", method);
        Assert.Contains("\"\"\", parameters).ToList();", method);

        var legacy = Artifact(Hql(new DapperSqlQueryBuilder(), "from Shipment s where s.LoggedAt >= :at"), ConversionContentType.CSharpQuery);
        Assert.Contains("\"\"\", new { at }).ToList();", legacy);
        Assert.Contains("s.LoggedAt >= @at", legacy);
    }

    [Fact]
    public void DapperRefusesACollectionOfMomentsAgainstADatetime2()
    {
        Refused(Jpql(new DapperSqlQueryBuilder(), "select s from Shipment s where s.PlacedAt in :days"), "the collection parameter 'days'");
        Assert.Contains("IN @ats", Artifact(Jpql(new DapperSqlQueryBuilder(), "select s from Shipment s where s.LoggedAt in :ats"), ConversionContentType.SqlQuery));
    }

    [Fact]
    public void NHibernateWritesAMomentAgainstADatetimeInNativeSqlWithoutALinqForm()
    {
        var builder = Hql(new NHibernateHqlQueryBuilder(), "from Shipment s where s.LoggedAt >= :at");

        var outputs = builder.Build();
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Fallback && r.Reason.Contains("HQL in NHibernate 5.7.0 has no conversion of a parameter into datetime", StringComparison.Ordinal));
        var method = outputs.Single(s => s.ContentType == ConversionContentType.CSharpQuery).Content;
        Assert.Contains("CAST(:at AS datetime)", method);
        Assert.Contains(".SetParameter(\"at\", at)", method);
        Assert.DoesNotContain(outputs, s => s.ContentType == ConversionContentType.CSharpLinqQuery);

        Assert.Contains("where s.PlacedAt > :since", Artifact(Hql(new NHibernateHqlQueryBuilder(), "from Shipment s where s.PlacedAt > :since"), ConversionContentType.HqlQuery));
        Refused(Jpql(new NHibernateHqlQueryBuilder(), "select s from Shipment s where s.LoggedAt in :ats"), "the collection parameter 'ats'");
    }

    [Fact]
    public void AParameterAgainstADatetimeAndAnotherMomentIsRefused()
    {
        const string hql = "from Shipment s where s.LoggedAt = :at or s.PlacedAt = :at";

        Refused(Hql(new EclipseLinkJpqlQueryBuilder(), hql), "is compared with a datetime column");
        Refused(Hql(new MyBatisSqlQueryBuilder(), hql), "is compared with a datetime column");
        Refused(Hql(new DapperSqlQueryBuilder(), hql), "is compared with a datetime column");
        Refused(Hql(new NHibernateHqlQueryBuilder(), hql), "is compared with a datetime column");
    }

    [Fact]
    public void ACollectionAgainstADatetimeIsRefusedInJpa()
    {
        Refused(Jpql(new EclipseLinkJpqlQueryBuilder(), "select s from Shipment s where s.LoggedAt in :ats"), "the collection parameter 'ats'");
        Refused(Jpql(Native(ORMEnum.Hibernate), "select s from Shipment s where s.LoggedAt in :ats"), "the collection parameter 'ats'");
    }

    // ---- a test of the parameter for NULL is no comparison (decisions 237, 241) ---------------

    private const string Optional = "from Shipment s where :at is null or s.LoggedAt >= :at";

    /// <summary>
    /// The test of a parameter for NULL compares it with nothing: the conversion its comparisons
    /// need stands in the test too, and a null is null either way (measured by MomentClaimsTest of
    /// the three Java packages).
    /// </summary>
    [Fact]
    public void ATestForNullBesideADatetimeIsNoSecondComparison()
    {
        Assert.Contains("CAST(#{at,jdbcType=TIMESTAMP} AS datetime) IS NULL OR s.LoggedAt &gt;= CAST(#{at,jdbcType=TIMESTAMP} AS datetime)",
            Artifact(Hql(new MyBatisSqlQueryBuilder(), Optional), ConversionContentType.XML));
        Assert.Contains("cast(:at as datetime) is null or s.LoggedAt >= cast(:at as datetime)",
            Artifact(Hql(new EclipseLinkJpqlQueryBuilder(), Optional), ConversionContentType.JpqlQuery));

        var hibernate = Artifact(Hql(new HibernateJpqlQueryBuilder(), Optional), ConversionContentType.JavaQuery);
        Assert.Contains("cast(cast(?1 as datetime2) as datetime) IS NULL OR s.LoggedAt >= cast(cast(?1 as datetime2) as datetime)", hibernate);
        Assert.Contains(".setParameter(1, at == null ? null : java.time.format.DateTimeFormatter.ISO_LOCAL_DATE_TIME.format(at))", hibernate);

        var dapper = Artifact(Hql(new DapperSqlQueryBuilder(), Optional), ConversionContentType.CSharpQuery);
        Assert.Contains("@at IS NULL OR s.LoggedAt >= @at", dapper);
        Assert.Contains("\"\"\", new { at }).ToList();", dapper);

        Assert.Contains("CAST(:at AS datetime) IS NULL OR s.LoggedAt >= CAST(:at AS datetime)",
            Artifact(Hql(new NHibernateHqlQueryBuilder(), Optional), ConversionContentType.CSharpQuery));
    }

    /// <summary>Against a datetime2 the test leaves Dapper's binding a DateTime2 and Hibernate's text nullable.</summary>
    [Fact]
    public void ATestForNullBesideADatetime2KeepsTheBinding()
    {
        const string hql = "from Shipment s where :since is null or s.PlacedAt >= :since";

        var dapper = Artifact(Hql(new DapperSqlQueryBuilder(), hql), ConversionContentType.CSharpQuery);
        Assert.Contains("parameters.Add(\"since\", since, DbType.DateTime2);", dapper);
        Assert.Contains("DateTime? since", dapper);

        var hibernate = Artifact(Hql(new HibernateJpqlQueryBuilder(), hql), ConversionContentType.JavaQuery);
        Assert.Contains(".setParameter(\"since\", since == null ? null : java.time.format.DateTimeFormatter.ISO_LOCAL_DATE_TIME.format(since))", hibernate);
    }

    // ---- a column whose mapping states no type binds as the source binds (decision 253) -------

    /// <summary>The shipments with no column type stated - a JPA source without columnDefinition, a Dapper source without the catalog.</summary>
    private static EntityMap Unstated()
    {
        var id = new Property { Name = "ShipmentID", Type = LangType.Scalar(ScalarType.Int) };
        var placed = new Property { Name = "PlacedAt", Type = LangType.Scalar(ScalarType.DateTime) };

        return new EntityMap
        {
            Entity = new Entity { Name = "Shipment", Properties = [id, placed] },
            Table = "Shipments",
            Schema = "Sales",
            PropertyMaps =
            [
                new PropertyMap { Property = id, ColumnName = "ShipmentID" },
                new PropertyMap { Property = placed, ColumnName = "PlacedAt" },
            ],
        };
    }

    private static AbstractQueryBuilder OverUnstated(AbstractQueryBuilder builder, bool sourceBindsAsDatetime, string hql = "from Shipment s where s.PlacedAt >= :since")
    {
        builder.EntityMaps = [Unstated()];
        new NHibernateHqlQueryParser(() => builder).Parse(ConversionContentType.HqlQuery, hql, [Unstated()]);
        builder.SourceBindsMomentsAsDatetime = sourceBindsAsDatetime;
        return builder;
    }

    /// <summary>A source that binds a moment whole - every one but Dapper - has Dapper bind it as a DateTime2.</summary>
    [Fact]
    public void DapperBindsAMomentAsADateTime2WhereTheSourceBindsItWhole()
    {
        var method = Artifact(OverUnstated(new DapperSqlQueryBuilder(), sourceBindsAsDatetime: false), ConversionContentType.CSharpQuery);
        Assert.Contains("parameters.Add(\"since\", since, DbType.DateTime2);", method);

        Refused(OverUnstated(new DapperSqlQueryBuilder(), sourceBindsAsDatetime: false, "select s from Shipment s where s.PlacedAt in (:days)"), "the collection parameter 'days'");
    }

    /// <summary>A Dapper source rounds a moment as a datetime: Dapper keeps its binding, the others convert the parameter into a datetime.</summary>
    [Fact]
    public void EveryTargetConvertsAMomentTheSourceBindsAsADatetime()
    {
        Assert.Contains("\"\"\", new { since }).ToList();", Artifact(OverUnstated(new DapperSqlQueryBuilder(), sourceBindsAsDatetime: true), ConversionContentType.CSharpQuery));
        Assert.Contains("s.PlacedAt &gt;= CAST(#{since} AS datetime)", Artifact(OverUnstated(new MyBatisSqlQueryBuilder(), sourceBindsAsDatetime: true), ConversionContentType.XML));
        Assert.Contains("s.PlacedAt >= cast(:since as datetime)", Artifact(OverUnstated(new EclipseLinkJpqlQueryBuilder(), sourceBindsAsDatetime: true), ConversionContentType.JpqlQuery));
        Assert.Contains("CAST(:since AS datetime)", Artifact(OverUnstated(new NHibernateHqlQueryBuilder(), sourceBindsAsDatetime: true), ConversionContentType.CSharpQuery));

        var efCore = OverUnstated(new EFCoreWrappers.EFCoreLinqQueryBuilder(), sourceBindsAsDatetime: true);
        var method = Artifact(efCore, ConversionContentType.CSharpQuery);
        Assert.Contains("s.PlacedAt >= CAST({since} AS datetime)", method);
        Assert.Contains("FromSql(", method);
        Assert.Contains(efCore.Records, r => r.Kind == ConversionRecordKind.Fallback && r.Reason.Contains("LINQ has no conversion of a parameter into datetime", StringComparison.Ordinal));
    }

    /// <summary>A source that binds a moment whole leaves the targets that bind it whole as they are.</summary>
    [Fact]
    public void TheTargetsThatBindAMomentWholeStayAsTheyAre()
    {
        Assert.Contains("s.PlacedAt &gt;= #{since}", Artifact(OverUnstated(new MyBatisSqlQueryBuilder(), sourceBindsAsDatetime: false), ConversionContentType.XML));
        Assert.Contains("where s.PlacedAt >= :since", Artifact(OverUnstated(new NHibernateHqlQueryBuilder(), sourceBindsAsDatetime: false), ConversionContentType.HqlQuery));
        Assert.Contains(".Where(s => s.PlacedAt >= since)", Artifact(OverUnstated(new EFCoreWrappers.EFCoreLinqQueryBuilder(), sourceBindsAsDatetime: false), ConversionContentType.CSharpQuery));
    }

    /// <summary>The Dapper parser says that its source binds a moment as a datetime.</summary>
    [Fact]
    public void TheDapperParserSaysItsSourceBindsAMomentAsADatetime()
    {
        var builder = new DapperSqlQueryBuilder { EntityMaps = [Unstated()] };
        new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, "SELECT s.ShipmentID FROM Sales.Shipments AS s WHERE s.PlacedAt >= @since", [Unstated()]);

        Assert.True(builder.SourceBindsMomentsAsDatetime);
        Assert.Contains("\"\"\", new { since }).ToList();", Artifact(builder, ConversionContentType.CSharpQuery));
    }

    /// <summary>EF Core's native SQL binds an interpolated moment as a datetime2, so against a datetime it converts it.</summary>
    [Fact]
    public void EfCoreNativeSqlConvertsAMomentAgainstADatetime()
    {
        var builder = Hql(new EFCoreWrappers.EFCoreNativeSqlQueryBuilder(), "from Shipment s where s.LoggedAt >= :at and s.PlacedAt > :since");
        Assert.Contains("s.LoggedAt >= CAST({at} AS datetime) AND s.PlacedAt > {since}", Artifact(builder, ConversionContentType.CSharpQuery));

        Refused(Hql(new EFCoreWrappers.EFCoreNativeSqlQueryBuilder(), "from Shipment s where s.LoggedAt = :at or s.PlacedAt = :at"), "is compared with a datetime column");
    }

    // ---- reading back what the writers write ------------------------------------------------

    [Theory]
    [InlineData("s.PlacedAt > cast(:p as LocalDateTime)", "s.PlacedAt > @p")]
    [InlineData("s.PlacedAt > cast(:p as datetime2)", "s.PlacedAt > @p")]
    [InlineData("s.SentAt > cast(:p as OffsetDateTime)", "s.SentAt > @p")]
    [InlineData("s.SentAt > cast(:p as datetimeoffset)", "s.SentAt > @p")]
    [InlineData("s.LoggedAt > cast(:p as datetime)", "s.LoggedAt > @p")]
    public void AConvertedParameterReadsAsTheParameter(string predicate, string sql)
    {
        Assert.Contains(sql, Artifact(Jpql(new DapperSqlQueryBuilder(), $"select s.ShipmentID from Shipment s where {predicate}"), ConversionContentType.SqlQuery));
    }

    [Theory]
    [InlineData("s.LoggedAt >= cast(cast(?1 as datetime2) as datetime)", "s.LoggedAt >= cast(:p1 as datetime)")]
    [InlineData("s.LoggedAt >= cast(?1 as datetime)", "s.LoggedAt >= cast(:p1 as datetime)")]
    [InlineData("s.PlacedAt >= cast(?1 as datetime2)", "s.PlacedAt >= ?1")]
    [InlineData("s.SentAt >= cast(?1 as datetimeoffset)", "s.SentAt >= ?1")]
    public void AParameterConvertedInNativeSqlReadsAsTheParameter(string condition, string jpql)
    {
        var builder = new EclipseLinkJpqlQueryBuilder { EntityMaps = [Shipments()] };
        new HibernateJpqlQueryParser(() => builder).Parse(
            ConversionContentType.Java,
            $$"""
            public static Query some(EntityManager em, LocalDateTime p) {
                return em.createNativeQuery("select s.ShipmentID from Sales.Shipments s where {{condition}}")
                    .setParameter(1, p);
            }
            """,
            [Shipments()]);

        Assert.Contains(jpql.Replace(":p1", "?1", StringComparison.Ordinal), Artifact(builder, ConversionContentType.JpqlQuery));
    }

    [Fact]
    public void AConversionIntoADatetimeOfAnythingButAParameterStaysUnread()
    {
        var builder = new DapperSqlQueryBuilder { EntityMaps = [Shipments()] };
        new HibernateJpqlQueryParser(() => builder).Parse(
            ConversionContentType.Java,
            """
            public static Query some(EntityManager em) {
                return em.createNativeQuery("select s.ShipmentID from Sales.Shipments s where s.LoggedAt >= cast(s.PlacedAt as datetime)");
            }
            """,
            [Shipments()]);

        Assert.Empty(builder.Build());
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
    }
}
