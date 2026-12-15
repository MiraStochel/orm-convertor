using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using HibernateWrappers;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using NHibernateWrappers;

namespace Tests.Combined;

/// <summary>
/// count over an identification variable counts the rows that have it: over
/// the variable's key, as Hibernate 7.4.5, EclipseLink 5.0.0 and NHibernate 5.7.0 write it and
/// as the Java claims tests <c>CountOverAJoinVariableClaimsTest</c> and
/// <c>NHibernate/NHibernateHqlProviderTest</c> measure - so a parent a left join brought without
/// children counts 0, not the 1 of COUNT(*). The root, whose row is never absent outside a
/// right or a full join, keeps COUNT(*), which counts the same rows. A distinct count of a
/// variable counts its distinct keys (decision 243): the distinct count of the key column
/// where the key has one, as the same providers write it; over a key of more columns it
/// stays refused by the gate.
/// </summary>
public class CountOfAVariableTest
{
    private static (EntityMap Parents, EntityMap Children) Maps(bool keylessChild = false, bool compositeChild = false)
    {
        var parentId = new Property { Name = "Id", Type = LangType.Scalar(ScalarType.Int) };
        var parentIdMap = new PropertyMap { Property = parentId, ColumnName = "ParentId" };
        var parents = new EntityMap
        {
            Entity = new Entity { Name = "Parent", Properties = [parentId] },
            Table = "Parents",
            PropertyMaps = [parentIdMap],
            PrimaryKey = new PrimaryKey { Parts = [new PrimaryKeyPart { PropertyMap = parentIdMap, Order = 1 }] },
        };

        var childId = new Property { Name = "Id", Type = LangType.Scalar(ScalarType.Int) };
        var childLine = new Property { Name = "Line", Type = LangType.Scalar(ScalarType.Int) };
        var childParent = new Property { Name = "ParentId", Type = LangType.Scalar(ScalarType.Int) };
        var childIdMap = new PropertyMap { Property = childId, ColumnName = "ChildId" };
        var childLineMap = new PropertyMap { Property = childLine, ColumnName = "Line" };

        var children = new EntityMap
        {
            Entity = new Entity { Name = "Child", Properties = [childId, childLine, childParent] },
            Table = "Children",
            PropertyMaps = [childIdMap, childLineMap, new PropertyMap { Property = childParent, ColumnName = "ParentId" }],
            PrimaryKey = keylessChild
                ? null
                : new PrimaryKey
                {
                    Parts = compositeChild
                        ? [new PrimaryKeyPart { PropertyMap = childIdMap, Order = 1 }, new PrimaryKeyPart { PropertyMap = childLineMap, Order = 2 }]
                        : [new PrimaryKeyPart { PropertyMap = childIdMap, Order = 1 }],
                },
        };

        return (parents, children);
    }

    private static AbstractQueryBuilder Read(string language, string query, bool keylessChild = false, bool compositeChild = false)
    {
        var (parents, children) = Maps(keylessChild, compositeChild);
        EntityMap[] maps = [parents, children];
        var builder = new DapperSqlQueryBuilder { EntityMaps = maps };
        if (language == "JPQL")
        {
            new HibernateJpqlQueryParser(() => builder).Parse(ConversionContentType.JpqlQuery, query, maps);
        }
        else
        {
            new NHibernateHqlQueryParser(() => builder).Parse(ConversionContentType.HqlQuery, query, maps);
        }

        return builder;
    }

    private static string Sql(AbstractQueryBuilder builder)
    {
        var artifacts = builder.Build();
        Assert.DoesNotContain(builder.Records, r => r.Kind is ConversionRecordKind.Failure);
        return string.Join(" ", artifacts.Single(a => a.ContentType == ConversionContentType.SqlQuery).Content.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()));
    }

    private static string Joined(string language)
        => language == "JPQL"
            ? " from Parent p left join Child c on c.ParentId = p.Id group by p.Id"
            : " from Parent p left join Child c with c.ParentId = p.Id group by p.Id";

    [Theory]
    [InlineData("JPQL")]
    [InlineData("HQL")]
    public void TheCountOfAJoinedVariableIsTheCountOfItsKey(string language)
    {
        var sql = Sql(Read(language, "select p.Id as Id, count(c) as Children" + Joined(language)));

        Assert.Contains("COUNT(c.ChildId) AS Children", sql);
    }

    [Theory]
    [InlineData("JPQL")]
    [InlineData("HQL")]
    public void TheCountOfTheRootIsTheCountOfItsRows(string language)
    {
        var sql = Sql(Read(language, "select count(p) as Parents from Parent p"));

        Assert.Contains("COUNT(*) AS Parents", sql);
    }

    [Theory]
    [InlineData("JPQL")]
    [InlineData("HQL")]
    public void ADistinctCountOfAVariableIsTheDistinctCountOfItsOneKeyColumn(string language)
    {
        var sql = Sql(Read(language, "select p.Id as Id, count(distinct c) as Children" + Joined(language)));

        Assert.Contains("COUNT(DISTINCT c.ChildId) AS Children", sql);
    }

    [Theory]
    [InlineData("JPQL")]
    [InlineData("HQL")]
    public void TheDistinctCountOfTheRootIsTheDistinctCountOfItsKey(string language)
    {
        var sql = Sql(Read(language, "select count(distinct p) as Parents" + Joined(language).Replace(" group by p.Id", string.Empty)));

        Assert.Contains("COUNT(DISTINCT p.ParentId) AS Parents", sql);
    }

    [Theory]
    [InlineData("JPQL")]
    [InlineData("HQL")]
    public void ADistinctCountOfAVariableOverAKeyOfMoreColumnsStaysRefusedByTheGate(string language)
    {
        var builder = Read(language, "select p.Id as Id, count(distinct c) as Children" + Joined(language), compositeChild: true);
        builder.Build();

        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Failure && r.Reason.Contains("COUNT(DISTINCT *)"));
    }

    [Fact]
    public void AVariableWhoseKeyIsNotKnownIsRefusedByName()
    {
        var builder = Read("JPQL", "select p.Id as Id, count(c) as Children" + Joined("JPQL"), keylessChild: true);
        builder.Build();

        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Failure && r.Reason.Contains("the key of the entity behind it is not known"));
    }

    [Fact]
    public void UnderARightJoinTheCountOfTheRootIsTheCountOfItsKey()
    {
        var sql = Sql(Read("JPQL", "select c.Id as Id, count(p) as Parents from Parent p right join Child c on c.ParentId = p.Id group by c.Id"));

        Assert.Contains("COUNT(p.ParentId) AS Parents", sql);
    }
}
