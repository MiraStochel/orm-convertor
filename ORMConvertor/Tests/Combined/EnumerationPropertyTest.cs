using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DatabaseCatalog;
using EFCoreWrappers;
using HibernateWrappers;
using Model;
using Model.AbstractRepresentation.Enums;
using OrmConvertor;
using Tests.Catalog;
using Tests.Verification;

namespace Tests.Combined;

/// <summary>
/// A property typed by an enumeration leaves as the scalar its column holds (decision 231):
/// the model carries neither the declaration of an enumeration nor how the source stores its
/// values, and the name written into the output named a type the output did not declare, so
/// nothing of it compiled - in the source's own language either. The scalar is text where the
/// mapping stores the name, else the family of the column's database type, else the whole
/// number; one loss per property says so, and a parameter compared with the property takes
/// the same scalar. A type no unit declares and no mapping marks stays the unknown type it was.
/// </summary>
public class EnumerationPropertyTest
{
    private static ConversionSource Unit(string name, ConversionContentType type, string content)
        => new() { Name = name, ContentType = type, Content = content };

    private static bool PlacesTheEnumeration(ConversionRecord record, string entity, string property, string enumeration, string scalar)
        => record.Kind == ConversionRecordKind.Loss
           && record.Entity == entity
           && record.Property == property
           && record.Reason.StartsWith($"The property is typed by the enumeration '{enumeration}'", StringComparison.Ordinal)
           && record.Reason.Contains($"the stored value - {scalar},", StringComparison.Ordinal);

    private const string Customers = """
        namespace Shop;

        public enum CustomerTier { Bronze, Silver, Gold }

        public class Customer
        {
            public virtual int CustomerId { get; set; }
            public virtual string Name { get; set; }
            public virtual CustomerTier Tier { get; set; }
            public virtual CustomerTier? PreviousTier { get; set; }
        }
        """;

    private const string CustomerMapping = """
        <?xml version="1.0" encoding="utf-8"?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
          <class name="Customer" table="Customers">
            <id name="CustomerId"><generator class="assigned" /></id>
            <property name="Name" />
            <property name="Tier" type="NHibernate.Type.EnumStringType`1[[Shop.CustomerTier, Shop]], NHibernate" length="16" />
            <property name="PreviousTier" />
          </class>
        </hibernate-mapping>
        """;

    private static ConversionResult FromNHibernate(ORMEnum target)
        => ConversionHandler.Convert(ORMEnum.NHibernate, target,
        [
            Unit("Shop.cs", ConversionContentType.CSharp, Customers),
            Unit("Shop.hbm.xml", ConversionContentType.XML, CustomerMapping),
            Unit("FindCustomersOfTier.hql", ConversionContentType.HqlQuery, "select c.Name as Name from Customer c where c.Tier = :tier"),
        ]);

    [Fact]
    public void TheMappingThatStoresTheNameGivesTextAndNothingElseTheNumber()
    {
        var result = FromNHibernate(ORMEnum.EFCore);

        var customer = Assert.Single(result.Sources, s => s.Entity == "Customer").Content;
        Assert.Contains("string Tier", customer, StringComparison.Ordinal);
        Assert.Contains("int? PreviousTier", customer, StringComparison.Ordinal);
        Assert.DoesNotContain("CustomerTier", customer, StringComparison.Ordinal);
        Assert.DoesNotContain("EnumStringType", customer, StringComparison.Ordinal);

        Assert.Single(result.Records, r => PlacesTheEnumeration(r, "Customer", "Tier", "CustomerTier", "String"));
        Assert.Single(result.Records, r => PlacesTheEnumeration(r, "Customer", "PreviousTier", "CustomerTier", "Int"));

        // Neither the unknown type of decision 075 nor the type without a family is said of it.
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Incompleteness && r.Entity == "Customer");
    }

    [Fact]
    public void AParameterComparedWithThePropertyTakesTheStoredValueAndTheOutputCompiles()
    {
        var result = FromNHibernate(ORMEnum.EFCore);

        var query = Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.CSharpQuery).Content;
        Assert.Contains("string tier", query, StringComparison.Ordinal);
        Assert.Contains("c.Tier == tier", query, StringComparison.Ordinal);
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);

        GeneratedEntityCompiler.CompileOrFail(
            "EnumerationProperty",
            result.Sources.Where(s => s.ContentType == ConversionContentType.CSharpEntity).Select(s => s.Content),
            GeneratedEntityCompiler.EFCoreConsumerReferences);
    }

    [Theory]
    [InlineData(ORMEnum.Hibernate, "String Tier", "Integer PreviousTier")]
    [InlineData(ORMEnum.Dapper, "string Tier", "int? PreviousTier")]
    public void EveryTargetGetsTheScalar(ORMEnum target, string tier, string previous)
    {
        var customer = Assert.Single(FromNHibernate(target).Sources, s => s.Entity == "Customer" && s.ContentType is ConversionContentType.CSharpEntity or ConversionContentType.JavaEntity).Content;

        Assert.Contains(tier, customer, StringComparison.Ordinal);
        Assert.Contains(previous, customer, StringComparison.Ordinal);
    }

    private const string Tickets = """
        package shop;

        import jakarta.persistence.*;

        enum Status { OPEN, CLOSED }

        @Entity
        @Table(name = "Tickets")
        class Ticket {
            @Id
            @Column(name = "id")
            private Integer id;

            @Enumerated(EnumType.STRING)
            @Column(name = "status")
            private Status status;

            @Enumerated
            @Column(name = "priority")
            private Priority priority;

            @Column(name = "channel")
            private Channel channel;
        }
        """;

    [Fact]
    public void EnumeratedSaysWhetherTheNameOrThePositionIsStoredAndMarksATypeNoUnitDeclares()
    {
        var result = ConversionHandler.Convert(ORMEnum.Hibernate, ORMEnum.EFCore, [Unit("Ticket.java", ConversionContentType.Java, Tickets)]);

        var ticket = Assert.Single(result.Sources, s => s.Entity == "Ticket").Content;
        Assert.Contains("string? status", ticket, StringComparison.Ordinal);
        Assert.Contains("int? priority", ticket, StringComparison.Ordinal);

        Assert.Single(result.Records, r => PlacesTheEnumeration(r, "Ticket", "status", "Status", "String"));
        Assert.Single(result.Records, r => PlacesTheEnumeration(r, "Ticket", "priority", "Priority", "Int"));
        Assert.DoesNotContain(result.Records, r => r.Reason.Contains("@Enumerated", StringComparison.Ordinal));

        // Channel is declared by no unit and marked by no mapping: an unknown type, as before.
        Assert.Contains("Channel", ticket, StringComparison.Ordinal);
        Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Incompleteness && r.Property == "channel"
            && r.Reason.Contains("The type 'Channel' of the property is neither a scalar", StringComparison.Ordinal));
    }

    private const string Shipments = """
        namespace Shop;

        public enum ShipmentStatus : byte { Pending = 1, Shipped = 2, Delivered = 3 }

        [Table("Shipments")]
        public class Shipment
        {
            public int ShipmentId { get; set; }

            public ShipmentStatus Status { get; set; }
        }
        """;

    [Fact]
    public void TheDatabaseTypeTheCatalogSuppliesDecidesTheScalar()
    {
        var builder = new HibernateEntityBuilder();
        new EFCoreEntityParser(builder).Parse(Shipments);

        CatalogCompletion.Complete(builder, new FakeCatalogReader(new TableImage
        {
            Schema = "dbo",
            Name = "Shipments",
            Columns =
            [
                new ColumnImage { Name = "ShipmentId", Type = DatabaseType.Integer, IsNullable = false, IsIdentity = true },
                new ColumnImage { Name = "Status", Type = DatabaseType.TinyInt, IsNullable = false, IsIdentity = false },
            ],
            PrimaryKeyColumns = ["ShipmentId"],
            ForeignKeys = [],
        }));

        var shipment = builder.Build().Single(o => o.Content.Contains("class Shipment", StringComparison.Ordinal)).Content;

        Assert.DoesNotContain("ShipmentStatus", shipment, StringComparison.Ordinal);
        Assert.Matches("private (byte|Byte|short|Short) Status;", shipment);
        Assert.Single(builder.Records, r => PlacesTheEnumeration(r, "Shipment", "Status", "ShipmentStatus", "Byte"));
    }

    /// <summary>
    /// The declaration of an enumeration is usually no mapping unit. A type no unit declares,
    /// over a column the mapping or the catalog types as a whole number or a text, is stored
    /// the way an enumeration is, and leaves as the stored value with a record that says what
    /// is known; without a database type, or over a navigation, nothing is assumed.
    /// </summary>
    [Fact]
    public void ATypeNoUnitDeclaresOverAWholeNumberOrATextColumnIsTheStoredValue()
    {
        const string classes = """
            namespace Shop;

            public class Order
            {
                public virtual int OrderId { get; set; }
                public virtual OrderStatus Status { get; set; }
                public virtual OrderOrigin Origin { get; set; }
                public virtual Customer Customer { get; set; }
            }
            """;
        const string mapping = """
            <?xml version="1.0" encoding="utf-8"?>
            <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
              <class name="Order" table="Orders">
                <id name="OrderId"><generator class="assigned" /></id>
                <property name="Status" type="Int32" />
                <property name="Origin" />
                <many-to-one name="Customer" class="Customer" column="Customer" />
              </class>
            </hibernate-mapping>
            """;

        var result = ConversionHandler.Convert(ORMEnum.NHibernate, ORMEnum.EFCore,
            [Unit("Shop.cs", ConversionContentType.CSharp, classes), Unit("Shop.hbm.xml", ConversionContentType.XML, mapping)]);

        var order = Assert.Single(result.Sources, s => s.Entity == "Order").Content;
        Assert.Contains("int Status", order, StringComparison.Ordinal);
        var record = Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Loss && r.Property == "Status");
        Assert.StartsWith("The property is typed by 'OrderStatus', which no unit of the conversion declares, over a column of a whole number or a text", record.Reason, StringComparison.Ordinal);
        Assert.Contains("the stored value - Int, the number of the value, the column being Integer", record.Reason, StringComparison.Ordinal);

        // No database type is known for Origin, and Customer is a navigation: both stay as written.
        Assert.Contains("OrderOrigin Origin", order, StringComparison.Ordinal);
        Assert.Contains("Customer Customer", order, StringComparison.Ordinal);
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Loss && r.Property is "Origin" or "Customer"
            && r.Reason.Contains("the stored value", StringComparison.Ordinal));
    }

    /// <summary>
    /// The column type the catalog reads decides also where the target states no database type
    /// and the catalog therefore supplies none as a fact - Dapper, MyBatis.
    /// </summary>
    [Fact]
    public void TheCatalogsColumnTypeDecidesAlsoForATargetThatStatesNoDatabaseType()
    {
        const string shipment = """
            namespace Shop;

            [Table("Shipments")]
            public class Shipment
            {
                public int ShipmentId { get; set; }

                public ShipmentStatus Status { get; set; }
            }
            """;

        var builder = new DapperWrappers.DapperEntityBuilder();
        new EFCoreEntityParser(builder).Parse(shipment);

        CatalogCompletion.Complete(builder, new FakeCatalogReader(new TableImage
        {
            Schema = "dbo",
            Name = "Shipments",
            Columns =
            [
                new ColumnImage { Name = "ShipmentId", Type = DatabaseType.Integer, IsNullable = false, IsIdentity = true },
                new ColumnImage { Name = "Status", Type = DatabaseType.TinyInt, IsNullable = false, IsIdentity = false },
            ],
            PrimaryKeyColumns = ["ShipmentId"],
            ForeignKeys = [],
        }));

        var output = builder.Build().Single(o => o.Content.Contains("class Shipment", StringComparison.Ordinal)).Content;

        Assert.Contains("byte Status", output, StringComparison.Ordinal);
        Assert.DoesNotContain("ShipmentStatus", output, StringComparison.Ordinal);
        var record = Assert.Single(builder.Records, r => r.Kind == ConversionRecordKind.Loss && r.Property == "Status" && r.Reason.Contains("the stored value", StringComparison.Ordinal));
        Assert.Contains("which no unit of the conversion declares", record.Reason, StringComparison.Ordinal);
        Assert.Contains("the column being TinyInt", record.Reason, StringComparison.Ordinal);
        Assert.DoesNotContain(builder.Records, r => r.Category == MappingFactCategory.DatabaseType && r.Property == "Status");
    }

    [Fact]
    public void AUnitThatHoldsOnlyAnEnumerationYieldsWhereAPropertyIsTypedByIt()
    {
        const string status = "namespace Shop;\n\npublic enum OrderStatus { Open, Closed }\n";
        const string order = "namespace Shop;\n\npublic class Order\n{\n    public int OrderId { get; set; }\n    public OrderStatus Status { get; set; }\n}\n";
        const string plain = "namespace Shop;\n\npublic class Order\n{\n    public int OrderId { get; set; }\n}\n";

        var used = ConversionHandler.Convert(ORMEnum.EFCore, ORMEnum.Dapper,
            [Unit("OrderStatus.cs", ConversionContentType.CSharp, status), Unit("Order.cs", ConversionContentType.CSharp, order)]);
        Assert.DoesNotContain(used.Records, r => r.Reason.Contains("neither a mapping fact nor a query came of it", StringComparison.Ordinal));
        Assert.Single(used.Records, r => PlacesTheEnumeration(r, "Order", "Status", "OrderStatus", "Int"));

        var unused = ConversionHandler.Convert(ORMEnum.EFCore, ORMEnum.Dapper,
            [Unit("OrderStatus.cs", ConversionContentType.CSharp, status), Unit("Order.cs", ConversionContentType.CSharp, plain)]);
        Assert.Single(unused.Records, r => r.Unit == "OrderStatus.cs" && r.Reason.Contains("neither a mapping fact nor a query came of it", StringComparison.Ordinal));
    }
}
