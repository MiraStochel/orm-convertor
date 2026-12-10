using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using EFCoreWrappers;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;

namespace Tests.Combined;

/// <summary>
/// A collation in T-SQL (<c>COLLATE Latin1_General_CS_AS</c>) changes how a value matches,
/// orders and groups, and the query representation carries none: read without it, a query
/// returns other rows - a case-insensitive database matches 'alice' to 'Alice' -, so the
/// shared T-SQL reader refuses it by name wherever it stands, for every source that hands it
/// T-SQL (rule 2.12 of the subset, decision 070).
/// </summary>
public class CollationTest
{
    private static EntityMap Customers()
    {
        var id = new Property { Name = "CustomerId", Type = LangType.Scalar(ScalarType.Int) };
        var name = new Property { Name = "Name", Type = LangType.Scalar(ScalarType.String) };
        return new EntityMap
        {
            Entity = new Entity { Name = "Customer", Properties = [id, name] },
            Table = "Customers",
            PropertyMaps = [new PropertyMap { Property = id, ColumnName = "CustomerId" }, new PropertyMap { Property = name, ColumnName = "Name" }],
        };
    }

    private static EFCoreLinqQueryBuilder Read(string sql)
    {
        var builder = new EFCoreLinqQueryBuilder { EntityMaps = [Customers()] };
        new DapperSqlQueryParser(() => builder).Parse(ConversionContentType.SqlQuery, sql, [Customers()]);
        builder.Build();
        return builder;
    }

    [Theory]
    [InlineData("SELECT c.CustomerId, c.Name FROM Customers AS c WHERE c.Name COLLATE Latin1_General_CS_AS = @name")]
    [InlineData("SELECT c.CustomerId, c.Name FROM Customers AS c WHERE c.Name = @name COLLATE Latin1_General_CS_AS")]
    [InlineData("SELECT c.CustomerId, c.Name FROM Customers AS c ORDER BY c.Name COLLATE Latin1_General_CS_AS")]
    [InlineData("SELECT DISTINCT c.Name COLLATE Latin1_General_CS_AS AS Name FROM Customers AS c")]
    [InlineData("SELECT c.Name COLLATE Latin1_General_CS_AS AS Name, COUNT(*) AS Customers FROM Customers AS c GROUP BY c.Name COLLATE Latin1_General_CS_AS")]
    public void ACollationIsRefusedByName(string sql)
    {
        var builder = Read(sql);

        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Failure
            && r.Feature == QueryFeature.Expression
            && r.Reason.Contains("under the collation Latin1_General_CS_AS"));
    }

    [Fact]
    public void TheSameQueryWithoutTheCollationIsRead()
    {
        var builder = Read("SELECT c.CustomerId, c.Name FROM Customers AS c WHERE c.Name = @name");

        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
    }
}
