using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// A projection without an alias, read alike from the three textual sources (decisions 107 and
/// 028): an aggregate over a column or the whole row is the column SQL gives no name, and a
/// target that writes SQL writes it so - the source names nothing, and the tool invents
/// nothing -, while an expression without an alias is refused for every target by the
/// gate. HQL of NHibernate reads <c>count(o.OrderId)</c> as T-SQL and JPQL do.
/// </summary>
public class UnaliasedAggregateTest
{
    private static readonly ConversionSource NHibernateEntity = new()
    {
        Name = "ShopOrder.cs",
        ContentType = ConversionContentType.CSharp,
        Content = """
            namespace Shop;

            public class ShopOrder
            {
                public virtual int OrderId { get; set; }
                public virtual int CustomerId { get; set; }
            }
            """,
    };

    private static readonly ConversionSource NHibernateMapping = new()
    {
        Name = "Shop.hbm.xml",
        ContentType = ConversionContentType.XML,
        Content = """
            <?xml version="1.0" encoding="utf-8"?>
            <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" assembly="Shop">
              <class name="ShopOrder" table="ShopOrders">
                <id name="OrderId" column="OrderId" type="Int32"><generator class="assigned" /></id>
                <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
              </class>
            </hibernate-mapping>
            """,
    };

    private static readonly ConversionSource HibernateEntity = new()
    {
        Name = "ShopOrder.java",
        ContentType = ConversionContentType.Java,
        Content = """
            package shop;

            import jakarta.persistence.*;

            @Entity
            @Table(name = "ShopOrders")
            public class ShopOrder {
                @Id
                private Integer OrderId;
                private Integer CustomerId;
            }
            """,
    };

    private static readonly ConversionSource DapperEntity = new()
    {
        Name = "ShopOrder.cs",
        ContentType = ConversionContentType.CSharp,
        Content = """
            namespace Shop;

            public class ShopOrder
            {
                public int OrderId { get; set; }
                public int CustomerId { get; set; }
            }
            """,
    };

    private static ConversionResult Translate(ORMEnum source, string select)
        => source switch
        {
            ORMEnum.NHibernate => ConversionHandler.Convert(source, ORMEnum.Dapper,
                [NHibernateEntity, NHibernateMapping, new ConversionSource { Name = "q.hql", ContentType = ConversionContentType.HqlQuery, Content = $"select {select} from ShopOrder o group by o.CustomerId" }]),
            ORMEnum.Hibernate => ConversionHandler.Convert(source, ORMEnum.Dapper,
                [HibernateEntity, new ConversionSource { Name = "q.jpql", ContentType = ConversionContentType.JpqlQuery, Content = $"select {select} from ShopOrder o group by o.CustomerId" }]),
            _ => ConversionHandler.Convert(source, ORMEnum.Dapper,
                [DapperEntity, new ConversionSource { Name = "q.sql", ContentType = ConversionContentType.SqlQuery, Content = $"SELECT {select} FROM ShopOrders AS o GROUP BY o.CustomerId" }]),
        };

    [Theory]
    [InlineData(ORMEnum.NHibernate)]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.Dapper)]
    public void AnAggregateWithoutAnAliasIsTheColumnSqlGivesNoName(ORMEnum source)
    {
        var result = Translate(source, "o.CustomerId, count(o.OrderId)");

        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        var sql = result.Sources.Single(s => s.ContentType == ConversionContentType.SqlQuery).Content;
        Assert.Contains("o.CustomerId, COUNT(o.OrderId)\n", sql.ReplaceLineEndings("\n"), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(ORMEnum.NHibernate)]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.Dapper)]
    public void AnExpressionWithoutAnAliasIsRefused(ORMEnum source)
    {
        var result = Translate(source, "o.CustomerId, count(o.OrderId) + 1");

        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Failure
            && r.Feature == QueryFeature.Expression
            && r.Reason.Contains("carries no alias", StringComparison.Ordinal));
    }
}
