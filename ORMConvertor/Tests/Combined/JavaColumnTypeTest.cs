using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// The Java type a Java target writes over a column of SQL Server (decision 254): a byte is a
/// short, because Java's byte is signed and the three frameworks read a tinyint of 200 into it as
/// -56; a duration over a time is a time of day, because none of the three reads a time into a
/// Duration; a GUID is a String in EclipseLink, which takes a UUID for a byte array. The property
/// and the parameter compared with it are written alike. What each framework does is measured by
/// ColumnTypeClaimsTest of the three packages of the Java suite.
/// </summary>
public class JavaColumnTypeTest
{
    private const string Entity = """
        using System.ComponentModel.DataAnnotations;
        using System.ComponentModel.DataAnnotations.Schema;

        namespace Shop;

        [Table("Members", Schema = "dbo")]
        public class Member
        {
            [Key]
            public int MemberId { get; set; }

            [Column(TypeName = "tinyint")]
            public byte Points { get; set; }

            [Column(TypeName = "time(0)")]
            public TimeSpan DoorsOpen { get; set; }

            public TimeSpan Elapsed { get; set; }

            public Guid Ref { get; set; }
        }
        """;

    private const string Query = """
        using Microsoft.EntityFrameworkCore;

        namespace Shop;

        public static class FindMembersQuery
        {
            public static IQueryable<Member> FindMembers(DbContext ctx, byte points, TimeSpan by, Guid r)
            {
                return ctx.Set<Member>().Where(m => m.Points >= points && m.DoorsOpen <= by && m.Ref == r);
            }
        }
        """;

    private static ConversionResult Convert(ORMEnum target) => ConversionHandler.Convert(
        ORMEnum.EFCore,
        target,
        [
            new() { Name = "Member.cs", Content = Entity, ContentType = ConversionContentType.CSharp },
            new() { Name = "FindMembers.cs", Content = Query, ContentType = ConversionContentType.CSharp },
        ]);

    private static string Of(ConversionResult result, ConversionContentType type)
        => result.Sources.First(s => s.ContentType == type).Content.Replace("\r\n", "\n", StringComparison.Ordinal);

    [Theory]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.EclipseLink)]
    [InlineData(ORMEnum.MyBatis)]
    public void AByteIsAShortAndADurationOverATimeIsATimeOfDay(ORMEnum target)
    {
        var result = Convert(target);
        var entity = Of(result, ConversionContentType.JavaEntity);
        var method = Of(result, ConversionContentType.JavaQuery);

        Assert.Contains("private short Points;", entity);
        Assert.Contains("private LocalTime DoorsOpen;", entity);
        Assert.Contains("import java.time.LocalTime;", entity);
        Assert.Contains("short points", method);
        Assert.Contains("LocalTime by", method);
        Assert.DoesNotContain("byte", entity + method, StringComparison.Ordinal);

        // A duration whose column nobody states stays a Duration.
        Assert.Contains("private Duration Elapsed;", entity);

        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Convention && r.Property == "DoorsOpen"
            && r.Reason.Contains("reads into a time of day and not into a Duration", StringComparison.Ordinal));
    }

    /// <summary>Hibernate binds the time of day as its text converted in the query (decision 236).</summary>
    [Fact]
    public void HibernateBindsTheTimeOfDayAsItsText()
    {
        var method = Of(Convert(ORMEnum.Hibernate), ConversionContentType.JavaQuery);

        Assert.Contains("m.DoorsOpen <= cast(:by as LocalTime)", method);
        Assert.Contains(".setParameter(\"by\", java.time.format.DateTimeFormatter.ISO_LOCAL_TIME.format(by))", method);
    }

    [Fact]
    public void EclipseLinkWritesAGuidAsItsText()
    {
        var result = Convert(ORMEnum.EclipseLink);

        Assert.Contains("private String Ref;", Of(result, ConversionContentType.JavaEntity));
        Assert.Contains("String r", Of(result, ConversionContentType.JavaQuery));
        Assert.DoesNotContain("UUID", Of(result, ConversionContentType.JavaEntity) + Of(result, ConversionContentType.JavaQuery), StringComparison.Ordinal);
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Loss && r.Property == "Ref"
            && r.Reason.Contains("EclipseLink reads a java.util.UUID as a byte array", StringComparison.Ordinal));
    }

    /// <summary>Hibernate reads and binds a UUID itself; MyBatis carries the property as text and binds the parameter as a UUID (decision 210).</summary>
    [Fact]
    public void HibernateKeepsTheUuidAndMyBatisItsParameter()
    {
        var hibernate = Convert(ORMEnum.Hibernate);
        Assert.Contains("private UUID Ref;", Of(hibernate, ConversionContentType.JavaEntity));
        Assert.Contains("UUID r", Of(hibernate, ConversionContentType.JavaQuery));

        var myBatis = Convert(ORMEnum.MyBatis);
        Assert.Contains("private String Ref;", Of(myBatis, ConversionContentType.JavaEntity));
        Assert.Contains("@Param(\"r\") UUID r", Of(myBatis, ConversionContentType.JavaQuery));
    }

    /// <summary>The .NET targets keep the model's scalars.</summary>
    [Fact]
    public void TheDotNetTargetsKeepTheirTypes()
    {
        var result = Convert(ORMEnum.Dapper);
        var entity = Of(result, ConversionContentType.CSharpEntity);

        Assert.Contains("public byte Points", entity);
        Assert.Contains("public TimeSpan DoorsOpen", entity);
        Assert.Contains("public Guid Ref", entity);
    }
}
