using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;
using Tests.Database;
using Tests.Differential;

namespace Tests.Combined;

/// <summary>
/// A composite foreign key whose join columns a JPA source lists in another order than the
/// key they reference (decision 012). JPA pairs a join column with the column its
/// referencedColumnName names; NHibernate pairs the columns of a many-to-one and EF Core the
/// properties of [ForeignKey] by position with the referenced key. The pairs are put in the
/// key's order, so every target joins each column with the part it references - the rows of a
/// join along the relation are those of the source - and the catalog, which pairs by the
/// constraint, agrees with the source rather than conflicting with it.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class CompositeForeignKeyOrderTest(TestSchemaFixture fixture)
{
    private static int assemblies;

    private ConversionSource Java(string name, string body) => new()
    {
        Name = name,
        ContentType = ConversionContentType.Java,
        Content = $$"""
            package Shop;

            import jakarta.persistence.*;
            import java.io.Serializable;
            import java.util.Objects;

            {{body.Replace("{{schema}}", fixture.SchemaName, StringComparison.Ordinal)}}
            """,
    };

    private ConversionSource[] Entities =>
    [
        Java("ShopOrder.java", """
            @Entity
            @Table(name = "FkOrders", schema = "{{schema}}")
            @IdClass(ShopOrder.Key.class)
            public class ShopOrder {
                @Id
                @Column(name = "CompanyId")
                private Integer CompanyId;

                @Id
                @Column(name = "OrderId")
                private Integer OrderId;

                @Column(name = "PlacedBy", nullable = false, length = 50)
                private String PlacedBy;

                @OneToOne(mappedBy = "Order")
                private ShopOrderNote Note;

                public static class Key implements Serializable {
                    private Integer CompanyId;
                    private Integer OrderId;

                    @Override
                    public boolean equals(Object obj) {
                        return obj instanceof Key other && Objects.equals(CompanyId, other.CompanyId) && Objects.equals(OrderId, other.OrderId);
                    }

                    @Override
                    public int hashCode() {
                        return Objects.hash(CompanyId, OrderId);
                    }
                }
            }
            """),
        Java("ShopOrderNote.java", """
            @Entity
            @Table(name = "FkOrderNotes", schema = "{{schema}}")
            @IdClass(ShopOrderNote.Key.class)
            public class ShopOrderNote {
                @Id
                @Column(name = "OrderId")
                private Integer OrderId;

                @Id
                @Column(name = "CompanyId")
                private Integer CompanyId;

                @Column(name = "Text", nullable = false, length = 50)
                private String Text;

                @OneToOne(optional = false)
                @JoinColumns({
                    @JoinColumn(name = "OrderId", referencedColumnName = "OrderId", insertable = false, updatable = false),
                    @JoinColumn(name = "CompanyId", referencedColumnName = "CompanyId", insertable = false, updatable = false)
                })
                private ShopOrder Order;

                public static class Key implements Serializable {
                    private Integer OrderId;
                    private Integer CompanyId;

                    @Override
                    public boolean equals(Object obj) {
                        return obj instanceof Key other && Objects.equals(OrderId, other.OrderId) && Objects.equals(CompanyId, other.CompanyId);
                    }

                    @Override
                    public int hashCode() {
                        return Objects.hash(OrderId, CompanyId);
                    }
                }
            }
            """),
        Java("ShopShipment.java", """
            @Entity
            @Table(name = "FkShipments", schema = "{{schema}}")
            public class ShopShipment {
                @Id
                @Column(name = "ShipmentId")
                private Integer ShipmentId;

                @ManyToOne(optional = false)
                @JoinColumns({
                    @JoinColumn(name = "OrderRef", referencedColumnName = "OrderId"),
                    @JoinColumn(name = "CompanyRef", referencedColumnName = "CompanyId")
                })
                private ShopOrder Order;
            }
            """),
    ];

    private const string Shipments = "select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy from ShopShipment s join s.Order o";

    private const string Notes = "select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text from ShopOrder o join o.Note n";

    private ConversionResult Translate(ORMEnum target, string jpql, bool catalog)
        => ConversionHandler.Convert(ORMEnum.Hibernate, target,
            [.. Entities, new ConversionSource { Name = "query.jpql", ContentType = ConversionContentType.JpqlQuery, Content = jpql }],
            catalog ? fixture.CatalogReader : null);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheTargetsWriteTheColumnsInTheOrderOfTheReferencedKey(bool catalog)
    {
        if (catalog)
        {
            fixture.SkipIfUnavailable();
            CreateTheTables();
        }

        try
        {
            var nhibernate = Translate(ORMEnum.NHibernate, Shipments, catalog);
            var mapping = string.Join("\n", nhibernate.Sources.Where(s => s.ContentType == ConversionContentType.XML).Select(s => s.Content));
            Assert.Matches(@"<many-to-one name=""Order"" class=""ShopOrder""[^>]*>\s*<column name=""CompanyRef"" />\s*<column name=""OrderRef"" />", mapping);
            Assert.Matches(@"<many-to-one name=""Order"" class=""ShopOrder""[^>]*>\s*<column name=""CompanyId"" />\s*<column name=""OrderId"" />", mapping);
            Assert.DoesNotContain(nhibernate.Records, r => r.Kind == ConversionRecordKind.Conflict && r.Category == MappingFactCategory.ForeignKeyColumns);

            var efCore = Translate(ORMEnum.EFCore, Shipments, catalog);
            var shipment = Assert.Single(efCore.Sources, s => s.ContentType == ConversionContentType.CSharpEntity && s.Content.Contains("class ShopShipment", StringComparison.Ordinal)).Content;
            Assert.Contains("[Column(\"CompanyRef\")]\n    public int OrderCompanyId", shipment.ReplaceLineEndings("\n"), StringComparison.Ordinal);
            Assert.Contains("[Column(\"OrderRef\")]\n    public int OrderOrderId", shipment.ReplaceLineEndings("\n"), StringComparison.Ordinal);
            Assert.Contains("[ForeignKey(\"OrderCompanyId,OrderOrderId\")]", shipment, StringComparison.Ordinal);

            var notes = DotNetQueryRunner.QueryMethod(Translate(ORMEnum.NHibernate, Notes, catalog));
            Assert.Contains("n.CompanyId = o.CompanyId and n.OrderId = o.OrderId", notes, StringComparison.Ordinal);
        }
        finally
        {
            if (catalog)
            {
                DropTheTables();
            }
        }
    }

    /// <summary>Two shipments and three notes, each of which the other pairing joins with another order or with none.</summary>
    [Theory]
    [InlineData(ORMEnum.Dapper)]
    [InlineData(ORMEnum.EFCore)]
    [InlineData(ORMEnum.NHibernate)]
    public void AJoinAlongTheRelationReadsTheRowsOfTheSource(ORMEnum target)
    {
        fixture.SkipIfUnavailable();
        CreateTheTables();
        try
        {
            Assert.Equal(["10\t1\t2\t\"b\"", "11\t2\t3\t\"e\""], Rows(target, Shipments, ["ShipmentId", "CompanyId", "OrderId", "PlacedBy"]));
            Assert.Equal(["1\t2\t\"nb\"", "2\t1\t\"nc\"", "2\t3\t\"ne\""], Rows(target, Notes, ["CompanyId", "OrderId", "Text"]));
        }
        finally
        {
            DropTheTables();
        }
    }

    private List<string> Rows(ORMEnum target, string jpql, IReadOnlyList<string> fields)
    {
        using var prepared = PreparedQuery.Prepare(
            $"CompositeForeignKeyOrder{Interlocked.Increment(ref assemblies)}", target, Translate(target, jpql, catalog: false), TestDatabase.ConnectionString!);
        var rows = prepared.Run("composite-foreign-key-order", [], fields, projection: true);

        return ResultRow.Sorted(rows.Select(row => ResultRow.Render(row, new ResultRow.RenderSettings())));
    }

    private void CreateTheTables()
    {
        var s = fixture.SchemaName;
        DropTheTables();
        Execute($"""
            CREATE TABLE {s}.FkOrders (CompanyId int NOT NULL, OrderId int NOT NULL, PlacedBy nvarchar(50) NOT NULL, CONSTRAINT PK_FkOrders PRIMARY KEY (CompanyId, OrderId));
            CREATE TABLE {s}.FkOrderNotes (OrderId int NOT NULL, CompanyId int NOT NULL, Text nvarchar(50) NOT NULL, CONSTRAINT PK_FkOrderNotes PRIMARY KEY (OrderId, CompanyId),
                CONSTRAINT FK_FkOrderNotes_FkOrders FOREIGN KEY (CompanyId, OrderId) REFERENCES {s}.FkOrders (CompanyId, OrderId));
            CREATE TABLE {s}.FkShipments (ShipmentId int NOT NULL PRIMARY KEY, OrderRef int NOT NULL, CompanyRef int NOT NULL,
                CONSTRAINT FK_FkShipments_FkOrders FOREIGN KEY (CompanyRef, OrderRef) REFERENCES {s}.FkOrders (CompanyId, OrderId));
            INSERT INTO {s}.FkOrders VALUES (1, 2, N'b'), (2, 1, N'c'), (2, 3, N'e');
            INSERT INTO {s}.FkOrderNotes VALUES (2, 1, N'nb'), (1, 2, N'nc'), (3, 2, N'ne');
            INSERT INTO {s}.FkShipments VALUES (10, 2, 1), (11, 3, 2);
            """);
    }

    /// <summary>The tables leave the schema with the test, which other tests of the collection read as the fixture left it.</summary>
    private void DropTheTables()
    {
        var s = fixture.SchemaName;
        Execute($"""
            IF OBJECT_ID('{s}.FkShipments') IS NOT NULL DROP TABLE {s}.FkShipments;
            IF OBJECT_ID('{s}.FkOrderNotes') IS NOT NULL DROP TABLE {s}.FkOrderNotes;
            IF OBJECT_ID('{s}.FkOrders') IS NOT NULL DROP TABLE {s}.FkOrders;
            """);
    }

    private void Execute(string sql)
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
