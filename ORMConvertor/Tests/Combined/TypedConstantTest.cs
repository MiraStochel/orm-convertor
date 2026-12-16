using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using EclipseLinkWrappers;
using EFCoreWrappers;
using HibernateWrappers;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using NHibernateWrappers;

namespace Tests.Combined;

/// <summary>
/// A constant of a date and time with an offset, a GUID and a duration from a T-SQL or HQL
/// source, and what each target writes for it (decision 233). T-SQL and HQL write such a
/// constant as a string, which the builder template types by the column, the subquery or the
/// values beside it, as it types a moment (decisions 024, 232), so that LINQ does not compare
/// a Guid with a string. Each target writes the constant in the literal its pinned release
/// was measured to compare correctly; where its query language has none - Hibernate for a
/// GUID and a duration, EclipseLink for all three - the descriptor leaves the scalar out and
/// the query goes to native SQL.
/// </summary>
public class TypedConstantTest
{
    private const string Guid = "6f9619ff-8b86-d011-b42d-00c04fc964ff";

    private static EntityMap Customers()
    {
        var id = new Property { Name = "CustomerID", Type = LangType.Scalar(ScalarType.Int) };
        var stamp = new Property { Name = "Stamp", Type = LangType.Scalar(ScalarType.DateTimeOffset) };
        var closed = new Property { Name = "ClosedStamp", Type = LangType.Scalar(ScalarType.DateTimeOffset) };
        var elapsed = new Property { Name = "Elapsed", Type = LangType.Scalar(ScalarType.Duration) };
        var token = new Property { Name = "Token", Type = LangType.Scalar(ScalarType.Guid) };
        var name = new Property { Name = "CustomerName", Type = LangType.Scalar(ScalarType.String) };

        return new EntityMap
        {
            Entity = new Entity { Name = "Customer", Properties = [id, stamp, closed, elapsed, token, name] },
            Table = "Customers",
            Schema = "Sales",
            PropertyMaps =
            [
                new PropertyMap { Property = id, ColumnName = "CustomerID" },
                new PropertyMap { Property = stamp, ColumnName = "Stamp" },
                new PropertyMap { Property = closed, ColumnName = "ClosedStamp", IsNullable = true },
                new PropertyMap { Property = elapsed, ColumnName = "Elapsed" },
                new PropertyMap { Property = token, ColumnName = "Token" },
                new PropertyMap { Property = name, ColumnName = "CustomerName" },
            ],
        };
    }

    private static AbstractQueryBuilder Sql(AbstractQueryBuilder builder, string predicate)
    {
        builder.EntityMaps = [Customers()];
        new DapperSqlQueryParser(() => builder).Parse(
            ConversionContentType.SqlQuery,
            $"SELECT c.CustomerID AS Id FROM Sales.Customers AS c WHERE {predicate}");
        return builder;
    }

    private static AbstractQueryBuilder Hql(AbstractQueryBuilder builder, string predicate)
    {
        builder.EntityMaps = [Customers()];
        new NHibernateHqlQueryParser(() => builder).Parse(
            ConversionContentType.HqlQuery,
            $"select c.CustomerID from Customer c where {predicate}",
            [Customers()]);
        return builder;
    }

    private static AbstractQueryBuilder Jpql(AbstractQueryBuilder builder, string predicate)
    {
        builder.EntityMaps = [Customers()];
        new HibernateJpqlQueryParser(() => builder).Parse(
            ConversionContentType.JpqlQuery,
            $"select c.CustomerID from Customer c where {predicate}",
            [Customers()]);
        return builder;
    }

    private static string Artifact(AbstractQueryBuilder builder, ConversionContentType type)
    {
        var outputs = builder.Build();
        Assert.DoesNotContain(builder.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Loss or ConversionRecordKind.Fallback);
        return outputs.Single(s => s.ContentType == type).Content;
    }

    // ---- The string takes the scalar of the column ----------------------------------

    /// <summary>
    /// A string compared with a column of the three scalars is a constant of that scalar, in
    /// the spelling the model carries, from T-SQL and HQL alike; LINQ writes it parsed.
    /// </summary>
    [Theory]
    [InlineData("c.Stamp > '2025-03-31 10:20:30 +01:00'", "c.Stamp > DateTimeOffset.Parse(\"2025-03-31 10:20:30 +01:00\")")]
    [InlineData("c.Stamp > '2025-03-31T10:20:30.5+01:00'", "c.Stamp > DateTimeOffset.Parse(\"2025-03-31 10:20:30.5 +01:00\")")]
    [InlineData("c.Token = '6F9619FF-8B86-D011-B42D-00C04FC964FF'", "c.Token == Guid.Parse(\"" + Guid + "\")")]
    [InlineData("c.Token IN ('" + Guid + "', '{00000000-0000-0000-0000-000000000001}')", "Guid.Parse(\"" + Guid + "\"), Guid.Parse(\"00000000-0000-0000-0000-000000000001\")")]
    [InlineData("c.Elapsed < '01:30'", "c.Elapsed < TimeSpan.Parse(\"01:30:00\")")]
    public void AStringComparedWithSuchAColumnIsAConstantOfItsScalar(string predicate, string written)
    {
        Assert.Contains(written, Artifact(Sql(new EFCoreLinqQueryBuilder(), predicate), ConversionContentType.CSharpQuery));
        Assert.Contains(written, Artifact(Hql(new EFCoreLinqQueryBuilder(), predicate), ConversionContentType.CSharpQuery));
    }

    /// <summary>A string beside such values in a COALESCE is that value, as SQL Server converts it (decision 232).</summary>
    [Fact]
    public void AStringAmongTheValuesOfACoalesceIsTyped()
    {
        Assert.Contains(
            "c.ClosedStamp ?? DateTimeOffset.Parse(\"2025-03-31 10:20:30 +01:00\")",
            Artifact(Sql(new EFCoreLinqQueryBuilder(), "COALESCE(c.ClosedStamp, '2025-03-31 10:20:30 +01:00') > c.Stamp"), ConversionContentType.CSharpQuery));
    }

    /// <summary>
    /// A string that is no constant of the scalar is refused, not carried: a moment without
    /// an offset, which SQL Server reads as UTC and .NET by the offset of the machine; a
    /// duration of a day, which SQL Server's time refuses and EF Core truncates; no GUID.
    /// </summary>
    [Theory]
    [InlineData("c.Stamp > '2025-03-31 10:20:30'")]
    [InlineData("c.Elapsed < '1.01:30:00'")]
    [InlineData("c.Elapsed < '24:00:00'")]
    [InlineData("c.Token = 'not a guid'")]
    public void AStringThatIsNoSuchConstantIsRefused(string predicate)
    {
        var builder = Sql(new EFCoreLinqQueryBuilder(), predicate);

        Assert.Empty(builder.Build());
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Failure && r.Feature == QueryFeature.Filtering);
    }

    /// <summary>Only the column decides: the same text against a text column stays text.</summary>
    [Fact]
    public void AStringComparedWithTextStaysText()
    {
        Assert.Contains(
            "c.CustomerName == \"" + Guid + "\"",
            Artifact(Sql(new EFCoreLinqQueryBuilder(), $"c.CustomerName = '{Guid}'"), ConversionContentType.CSharpQuery));
    }

    // ---- What each target writes ----------------------------------------------------

    /// <summary>T-SQL and HQL of NHibernate write the constant quoted, and SQL Server converts it as it converted the source.</summary>
    [Theory]
    [InlineData("c.Stamp > '2025-03-31 10:20:30 +01:00'")]
    [InlineData("c.Token = '" + Guid + "'")]
    [InlineData("c.Elapsed < '01:30:00'")]
    public void TSqlAndHqlWriteTheConstantQuoted(string predicate)
    {
        Assert.Contains(predicate, Artifact(Sql(new DapperSqlQueryBuilder(), predicate), ConversionContentType.SqlQuery));
        Assert.Contains(predicate, Artifact(Sql(new NHibernateHqlQueryBuilder(), predicate), ConversionContentType.HqlQuery));
    }

    /// <summary>
    /// Both JPA targets write a moment with an offset as the conversion of its text, which each
    /// delivers whole whatever the zone of the JVM (decision 235, TemporalConstantClaimsTest):
    /// Hibernate into OffsetDateTime, EclipseLink into the datetimeoffset of SQL Server.
    /// </summary>
    [Theory]
    [InlineData(ORMEnum.Hibernate, "OffsetDateTime")]
    [InlineData(ORMEnum.EclipseLink, "datetimeoffset")]
    public void AJpaTargetWritesAMomentWithAnOffsetAsAConversion(ORMEnum target, string type)
    {
        AbstractQueryBuilder builder = target == ORMEnum.Hibernate ? new HibernateJpqlQueryBuilder() : new EclipseLinkJpqlQueryBuilder();

        Assert.Contains(
            $"c.Stamp > cast('2025-03-31 10:20:30.5 +01:00' as {type})",
            Artifact(Sql(builder, "c.Stamp > '2025-03-31 10:20:30.5 +01:00'"), ConversionContentType.JpqlQuery));
    }

    /// <summary>
    /// Where the query language has no literal of the scalar, the query goes to native SQL
    /// with a record saying why, and the SQL carries the constant as the source did.
    /// </summary>
    [Theory]
    [InlineData(ORMEnum.Hibernate, "c.Token = '" + Guid + "'", "Guid")]
    [InlineData(ORMEnum.Hibernate, "c.Elapsed < '01:30:00'", "Duration")]
    [InlineData(ORMEnum.EclipseLink, "c.Elapsed < '01:30:00'", "Duration")]
    public void AConstantWithoutALiteralInTheQueryLanguageGoesToNativeSql(ORMEnum target, string predicate, string scalar)
    {
        AbstractQueryBuilder builder = target == ORMEnum.Hibernate ? new HibernateJpqlQueryBuilder() : new EclipseLinkJpqlQueryBuilder();
        var built = Sql(builder, predicate).Build();

        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Fallback && r.Reason.Contains($"is a {scalar}, for which the query language of {target} has no literal", StringComparison.Ordinal));
        Assert.Contains(built, s => s.ContentType == ConversionContentType.SqlQuery && s.Content.Contains(predicate, StringComparison.Ordinal));
    }

    /// <summary>
    /// EclipseLink writes a GUID as the String of its text (decision 254), so a constant compared
    /// with a GUID column is a string literal of JPQL, which SQL Server converts into the
    /// uniqueidentifier it compares with (eclipselink/ColumnTypeClaimsTest).
    /// </summary>
    [Fact]
    public void EclipseLinkWritesAGuidConstantAsAStringLiteral()
    {
        var builder = Sql(new EclipseLinkJpqlQueryBuilder(), "c.Token = '" + Guid + "'");

        Assert.Contains("c.Token = '" + Guid + "'", Artifact(builder, ConversionContentType.JpqlQuery));
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Fallback);
    }

    // ---- The JPQL reader takes back what the builder writes -------------------------

    /// <summary>
    /// The conversion each JPA target writes reads back as the constant (decision 235), so
    /// Hibernate → Hibernate and EclipseLink → EclipseLink come back as written.
    /// </summary>
    [Theory]
    [InlineData("OffsetDateTime", ORMEnum.Hibernate)]
    [InlineData("datetimeoffset", ORMEnum.EclipseLink)]
    public void TheConversionOfAMomentWithAnOffsetReadsBack(string type, ORMEnum target)
    {
        var predicate = $"c.Stamp > cast('2025-03-31 10:20:30 +01:00' as {type})";
        AbstractQueryBuilder builder = target == ORMEnum.Hibernate ? new HibernateJpqlQueryBuilder() : new EclipseLinkJpqlQueryBuilder();

        Assert.Contains(predicate, Artifact(Jpql(builder, predicate), ConversionContentType.JpqlQuery));
        Assert.Contains(
            "c.Stamp > '2025-03-31 10:20:30 +01:00'",
            Artifact(Jpql(new DapperSqlQueryBuilder(), predicate), ConversionContentType.SqlQuery));
    }

    /// <summary>The timestamp escape with an offset, which a source may write, reads as a moment with an offset.</summary>
    [Fact]
    public void TheTimestampEscapeWithAnOffsetReadsBack()
    {
        const string predicate = "c.Stamp > {ts '2025-03-31 10:20:30+01:00'}";

        Assert.Contains(
            "c.Stamp > cast('2025-03-31 10:20:30 +01:00' as OffsetDateTime)",
            Artifact(Jpql(new HibernateJpqlQueryBuilder(), predicate), ConversionContentType.JpqlQuery));
        Assert.Contains(
            "c.Stamp > '2025-03-31 10:20:30 +01:00'",
            Artifact(Jpql(new DapperSqlQueryBuilder(), predicate), ConversionContentType.SqlQuery));
        Assert.Contains(
            "c.Stamp > DateTimeOffset.Parse(\"2025-03-31 10:20:30 +01:00\")",
            Artifact(Jpql(new EFCoreLinqQueryBuilder(), predicate), ConversionContentType.CSharpQuery));
    }

    /// <summary>Which descriptor writes which constant, as the claims tests of the pinned releases found it.</summary>
    [Fact]
    public void EachDescriptorWritesTheConstantsItsProbeFound()
    {
        ScalarType[] measured = [ScalarType.DateTimeOffset, ScalarType.Guid, ScalarType.Duration];

        static void Writes(TargetFrameworkDescriptor descriptor, ScalarType[] measured, params ScalarType[] written)
            => Assert.All(measured, scalar => Assert.Equal(written.Contains(scalar), descriptor.WritesConstantOf(scalar)));

        Writes(DapperDescriptor.Instance, measured, measured);
        Writes(MyBatisWrappers.MyBatisDescriptor.Instance, measured, measured);
        Writes(EFCoreDescriptor.Instance, measured, measured);
        Writes(NHibernateDescriptor.Instance, measured, measured);
        Writes(HibernateDescriptor.Instance, measured, ScalarType.DateTimeOffset);
        Writes(EclipseLinkDescriptor.Instance, measured, ScalarType.DateTimeOffset);
        Assert.All(
            [DapperDescriptor.Instance, MyBatisWrappers.MyBatisDescriptor.Instance, EFCoreDescriptor.Instance, NHibernateDescriptor.Instance, HibernateDescriptor.Instance, EclipseLinkDescriptor.Instance],
            descriptor => Assert.All(Enum.GetValues<ScalarType>().Except(measured), scalar => Assert.True(descriptor.WritesConstantOf(scalar))));
    }
}
