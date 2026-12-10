using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using NHibernateWrappers;

namespace Tests.NHibernate;

/// <summary>
/// HQL of NHibernate 5.7.0 hands arithmetic over a decimal whose mapping states a precision or
/// a scale and a whole number over as that whole number, rounded on the client half to even
/// (decision 221, measured in <c>NHibernateHqlProviderTest</c>). No target computes that value,
/// so a query that projects it is refused by name; where the server only compares or orders
/// by the value, and where the provider keeps the decimal, the query is read as before.
/// </summary>
public class NHibernateHqlWholeNumberArithmeticTest
{
    /// <summary>
    /// Lines with a whole number, a decimal whose mapping states a precision - in the reading
    /// context, as the wrapper's mapping parser records it - and one whose mapping does not,
    /// although its map carries one, as the catalog completes it.
    /// </summary>
    private static EntityMap Lines()
    {
        var id = new Property { Name = "LineId", Type = LangType.Scalar(ScalarType.Int) };
        var quantity = new Property { Name = "Quantity", Type = LangType.Scalar(ScalarType.Int) };
        var price = new Property { Name = "Price", Type = LangType.Scalar(ScalarType.Decimal) };
        var plain = new Property { Name = "Plain", Type = LangType.Scalar(ScalarType.Decimal) };
        return new EntityMap
        {
            Entity = new Entity { Name = "Line", Properties = [id, quantity, price, plain] },
            Table = "Lines",
            PropertyMaps =
            [
                new PropertyMap { Property = id, ColumnName = "LineId" },
                new PropertyMap { Property = quantity, ColumnName = "Quantity" },
                new PropertyMap { Property = price, ColumnName = "Price", Precision = 18, Scale = 4 },
                new PropertyMap { Property = plain, ColumnName = "Plain", Precision = 18, Scale = 4 },
            ],
        };
    }

    private static DapperSqlQueryBuilder Read(string hql)
    {
        var builder = new DapperSqlQueryBuilder { EntityMaps = [Lines()] };
        var context = new NHibernateReadingContext();
        context.StatePrecision("Line", "Price");
        new NHibernateHqlQueryParser(() => builder, readingContext: context).Parse(ConversionContentType.HqlQuery, hql, [Lines()]);
        builder.Build();
        return builder;
    }

    [Theory]
    [InlineData("select l.Quantity * l.Price as V from Line l")]
    [InlineData("select l.LineId, l.Price / 4 as Installment from Line l")]
    [InlineData("select sum(l.Quantity * l.Price) as V from Line l")]
    [InlineData("select max(l.Quantity * l.Price) as V from Line l group by l.LineId")]
    [InlineData("select l.Quantity * l.Price + l.Quantity as V from Line l")]
    public void AProjectedDecimalTheProviderHandsOverAsAWholeNumberIsRefused(string hql)
    {
        var builder = Read(hql);

        var failure = Assert.Single(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Equal(QueryFeature.Expression, failure.Feature);
        Assert.Contains("as a whole number", failure.Reason);
        Assert.Contains("rounded half to even", failure.Reason);
    }

    [Theory]
    [InlineData("select l.Quantity * l.Plain as V from Line l")]
    [InlineData("select l.Quantity * l.Price + l.Plain as V from Line l")]
    [InlineData("select l.Price * l.Price as V from Line l")]
    [InlineData("select l.Price * 2.5 as V from Line l")]
    [InlineData("select avg(l.Quantity * l.Price) as V from Line l")]
    [InlineData("select sum(l.Price) as V from Line l")]
    [InlineData("select l.Quantity * 2 as V from Line l")]
    [InlineData("select cast(l.Quantity * l.Price as decimal) as V from Line l")]
    [InlineData("select l.LineId from Line l where l.Quantity * l.Price > 100 order by l.Quantity * l.Price")]
    public void ADecimalTheProviderKeepsOrOnlyComparesIsRead(string hql)
    {
        var builder = Read(hql);

        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
    }
    private const string Entity = """
        namespace Shop;

        public class Line
        {
            public virtual int LineId { get; set; }
            public virtual int Quantity { get; set; }
            public virtual decimal Price { get; set; }
        }
        """;

    private static string Mapping(string price) => $"""
        <?xml version="1.0" encoding="utf-8" ?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" assembly="Shop">
          <class name="Line" table="Lines">
            <id name="LineId" type="Int32"><generator class="assigned" /></id>
            <property name="Quantity" type="Int32" />
            {price}
          </class>
        </hibernate-mapping>
        """;

    /// <summary>The whole conversion: what the hbm.xml states decides, through the wrapper's reading context.</summary>
    [Theory]
    [InlineData("<property name=\"Price\" type=\"Decimal\" precision=\"18\" scale=\"4\" />", true)]
    [InlineData("<property name=\"Price\" type=\"Decimal(18,4)\" />", true)]
    [InlineData("<property name=\"Price\"><column name=\"Price\" precision=\"18\" scale=\"4\" /></property>", true)]
    [InlineData("<property name=\"Price\" type=\"Decimal\" />", false)]
    public void TheMappingDecides(string price, bool refused)
    {
        var result = OrmConvertor.ConversionHandler.Convert(ORMEnum.NHibernate, ORMEnum.Dapper,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = Entity, Name = "Line.cs" },
            new ConversionSource { ContentType = ConversionContentType.XML, Content = Mapping(price), Name = "Line.hbm.xml" },
            new ConversionSource { ContentType = ConversionContentType.HqlQuery, Content = "select l.LineId as LineId, l.Quantity * l.Price as Total from Line l", Name = "Totals.hql" },
        ]);

        Assert.Equal(refused, result.Records.Any(r => r.Kind == ConversionRecordKind.Failure && r.Reason.Contains("as a whole number", StringComparison.Ordinal)));
    }
}
