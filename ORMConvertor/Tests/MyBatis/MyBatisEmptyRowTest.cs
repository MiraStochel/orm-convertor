using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using MyBatisWrappers;

namespace Tests.MyBatis;

/// <summary>
/// A row whose every column is NULL MyBatis 3.5.19 hands over as null in its place in the list -
/// under resultType="map", a result map of a map and a row class alike - unless the consumer's
/// configuration sets returnInstanceForEmptyRow (mybatis/ColumnTypeClaimsTest of the Java suite).
/// No form of the statement keeps the row, so where a row of the projection may be all NULLs the
/// builder records the null that stands for it (decision 255), and nowhere else.
/// </summary>
public class MyBatisEmptyRowTest
{
    private static List<EntityMap> Maps()
    {
        var memberId = new Property { Name = "MemberId", Type = LangType.Scalar(ScalarType.Int) };
        var name = new Property { Name = "Name", Type = LangType.Scalar(ScalarType.String) };
        var city = new Property { Name = "City", Type = LangType.Scalar(ScalarType.String, isNullable: true) };
        var ticketId = new Property { Name = "TicketId", Type = LangType.Scalar(ScalarType.Int) };
        var holder = new Property { Name = "MemberId", Type = LangType.Scalar(ScalarType.Int, isNullable: true) };

        return
        [
            new EntityMap
            {
                Entity = new Entity { Name = "Member", Properties = [memberId, name, city] },
                Table = "Members",
                Schema = "dbo",
                PropertyMaps =
                [
                    new PropertyMap { Property = memberId, ColumnName = "MemberId", IsNullable = false },
                    new PropertyMap { Property = name, ColumnName = "Name", IsNullable = false },
                    new PropertyMap { Property = city, ColumnName = "City", IsNullable = true },
                ],
            },
            new EntityMap
            {
                Entity = new Entity { Name = "Ticket", Properties = [ticketId, holder] },
                Table = "Tickets",
                Schema = "dbo",
                PropertyMaps =
                [
                    new PropertyMap { Property = ticketId, ColumnName = "TicketId", IsNullable = false },
                    new PropertyMap { Property = holder, ColumnName = "MemberId", IsNullable = true },
                ],
            },
        ];
    }

    private static MyBatisSqlQueryBuilder Built(string sql)
    {
        var builder = new MyBatisSqlQueryBuilder { EntityMaps = Maps() };
        new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, sql, Maps());
        Assert.NotEmpty(builder.Build());
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
        return builder;
    }

    private static bool Recorded(MyBatisSqlQueryBuilder builder)
        => builder.Records.Any(r => r.Kind == ConversionRecordKind.Convention
            && r.Feature == QueryFeature.Projection
            && r.Reason.Contains("returnInstanceForEmptyRow", StringComparison.Ordinal));

    [Theory]
    [InlineData("SELECT m.City FROM dbo.Members AS m")]
    [InlineData("SELECT m.Name, m.City FROM dbo.Tickets AS t LEFT JOIN dbo.Members AS m ON m.MemberId = t.MemberId")]
    [InlineData("SELECT t.MemberId FROM dbo.Tickets AS t RIGHT JOIN dbo.Members AS m ON m.MemberId = t.MemberId")]
    [InlineData("SELECT MAX(m.Name) AS Longest FROM dbo.Members AS m")]
    [InlineData("SELECT m.Name FROM dbo.Members AS m UNION SELECT NULL FROM dbo.Tickets AS t")]
    public void ARowThatMayBeAllNullsIsRecorded(string sql)
    {
        Assert.True(Recorded(Built(sql)));
    }

    [Theory]
    [InlineData("SELECT m.Name, m.City FROM dbo.Members AS m")]
    [InlineData("SELECT m.Name, m.City FROM dbo.Tickets AS t INNER JOIN dbo.Members AS m ON m.MemberId = t.MemberId")]
    [InlineData("SELECT t.TicketId, m.City FROM dbo.Tickets AS t LEFT JOIN dbo.Members AS m ON m.MemberId = t.MemberId")]
    [InlineData("SELECT m.City, COUNT(*) AS Members FROM dbo.Members AS m GROUP BY m.City")]
    [InlineData("SELECT m.City, 1 AS Flag FROM dbo.Members AS m")]
    [InlineData("SELECT * FROM dbo.Members AS m")]
    public void ARowWithAValueIsNot(string sql)
    {
        Assert.False(Recorded(Built(sql)));
    }
}
