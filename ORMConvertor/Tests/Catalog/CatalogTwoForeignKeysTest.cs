using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using DatabaseCatalog;
using EFCoreWrappers;
using Model.AbstractRepresentation.Enums;
using NHibernateWrappers;

namespace Tests.Catalog;

/// <summary>
/// Two foreign keys between the same two tables and two collections on the referenced class:
/// which collection goes over which key the schema does not say. The completion phase used to
/// give the first key to the first collection no relation claimed, which crossed them as often
/// as not. It now pairs a collection with a key only where the source leaves a trace - the
/// owning reference over the key's columns names the collection as its far end - and where
/// there is none, gives no collection a relation and says so (decision 015).
/// </summary>
public class CatalogTwoForeignKeysTest
{
    private const string Warehouse = """
        namespace Shop;

        public class Warehouse
        {
            public int WarehouseId { get; set; }

            // Declared against the order of the foreign keys on purpose.
            public List<Transfer> Receipts { get; set; } = [];

            public List<Transfer> Dispatches { get; set; } = [];
        }
        """;

    private const string Transfer = """
        namespace Shop;

        public class Transfer
        {
            public int TransferId { get; set; }

            public int SourceId { get; set; }

            public int TargetId { get; set; }
        }
        """;

    private const string AnnotatedTransfer = """
        namespace Shop;

        public class Transfer
        {
            public int TransferId { get; set; }

            public int SourceId { get; set; }

            public int TargetId { get; set; }

            [ForeignKey(nameof(SourceId))]
            [InverseProperty(nameof(Warehouse.Dispatches))]
            public Warehouse Source { get; set; } = null!;

            [ForeignKey(nameof(TargetId))]
            [InverseProperty(nameof(Warehouse.Receipts))]
            public Warehouse Target { get; set; } = null!;
        }
        """;

    private static TableImage WarehousesImage() => new()
    {
        Schema = "dbo",
        Name = "Warehouse",
        Columns = [new ColumnImage { Name = "WarehouseId", Type = DatabaseType.Integer, IsNullable = false, IsIdentity = false }],
        PrimaryKeyColumns = ["WarehouseId"],
        ForeignKeys = [],
    };

    private static TableImage TransfersImage() => new()
    {
        Schema = "dbo",
        Name = "Transfer",
        Columns =
        [
            new ColumnImage { Name = "TransferId", Type = DatabaseType.Integer, IsNullable = false, IsIdentity = false },
            new ColumnImage { Name = "SourceId", Type = DatabaseType.Integer, IsNullable = false, IsIdentity = false },
            new ColumnImage { Name = "TargetId", Type = DatabaseType.Integer, IsNullable = false, IsIdentity = false },
        ],
        PrimaryKeyColumns = ["TransferId"],
        ForeignKeys =
        [
            new ForeignKeyImage { Name = "FK_Transfer_Source", ReferencedSchema = "dbo", ReferencedTable = "Warehouse", Columns = [new ForeignKeyColumn("SourceId", "WarehouseId")] },
            new ForeignKeyImage { Name = "FK_Transfer_Target", ReferencedSchema = "dbo", ReferencedTable = "Warehouse", Columns = [new ForeignKeyColumn("TargetId", "WarehouseId")] },
        ],
    };

    [Fact]
    public void WithoutATraceNoCollectionIsGivenAKey()
    {
        var builder = new NHibernateEntityBuilder();
        var parser = new DapperEntityParser(builder);
        parser.Parse(Warehouse);
        parser.Parse(Transfer);

        CatalogCompletion.Complete(builder, new FakeCatalogReader(WarehousesImage(), TransfersImage()));

        var warehouse = builder.EntityMaps.Single(em => em.Entity.Name == "Warehouse");
        Assert.Empty(warehouse.Relations);
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Supplied && r.Entity == "Warehouse" && r.Category == MappingFactCategory.ForeignKeyColumns);

        foreach (var collection in new[] { "Receipts", "Dispatches" })
        {
            var record = Assert.Single(builder.Records, r => r.Kind == ConversionRecordKind.Incompleteness && r.Entity == "Warehouse" && r.Property == collection);
            Assert.Equal(MappingFactCategory.ForeignKeyColumns, record.Category);
            Assert.Contains("2 foreign keys", record.Reason, StringComparison.Ordinal);
            Assert.Contains("nothing in the source says which collection goes over which key", record.Reason, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void TheInverseTheOwningReferenceNamesDecidesThePair()
    {
        var builder = new NHibernateEntityBuilder();
        var parser = new EFCoreEntityParser(builder);
        parser.Parse(Warehouse);
        parser.Parse(AnnotatedTransfer);

        CatalogCompletion.Complete(builder, new FakeCatalogReader(WarehousesImage(), TransfersImage()));
        builder.Build();

        var warehouse = builder.EntityMaps.Single(em => em.Entity.Name == "Warehouse");
        foreach (var (collection, column) in new[] { ("Dispatches", "SourceId"), ("Receipts", "TargetId") })
        {
            var relation = Assert.Single(warehouse.Relations, r => r.SourceNavigationProperty == collection);
            var pair = Assert.Single(relation.ColumnPairs);
            Assert.Equal(column, pair.Source.ColumnName ?? pair.Source.Property.Name);
        }

        // The parser could not tell the collections apart and said the catalog may; it did,
        // by the trace, with no conflict and no collection left without its key.
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Conflict && r.Category == MappingFactCategory.ForeignKeyColumns);
        Assert.DoesNotContain(builder.Records, r => r.Reason.Contains("nothing in the source says which collection", StringComparison.Ordinal));
        Assert.Equal(2, builder.Records.Count(r => r.Kind == ConversionRecordKind.Supplied && r.Entity == "Warehouse" && r.Category == MappingFactCategory.ForeignKeyColumns));
    }

    /// <summary>
    /// One reference names its collection and the other does not: the named pair stands, and
    /// the collection left over is said to be without a key - not given the remaining one by
    /// elimination, and not the one that got its key.
    /// </summary>
    [Fact]
    public void AKeyWithoutATraceLeavesOnlyTheCollectionNobodyNamedUnpaired()
    {
        const string halfAnnotated = """
            namespace Shop;

            public class Transfer
            {
                public int TransferId { get; set; }

                public int SourceId { get; set; }

                public int TargetId { get; set; }

                [ForeignKey(nameof(TargetId))]
                public Warehouse Target { get; set; } = null!;

                [ForeignKey(nameof(SourceId))]
                [InverseProperty(nameof(Warehouse.Dispatches))]
                public Warehouse Source { get; set; } = null!;
            }
            """;

        var builder = new NHibernateEntityBuilder();
        var parser = new EFCoreEntityParser(builder);
        parser.Parse(Warehouse);
        parser.Parse(halfAnnotated);

        CatalogCompletion.Complete(builder, new FakeCatalogReader(WarehousesImage(), TransfersImage()));
        builder.Build();

        var warehouse = builder.EntityMaps.Single(em => em.Entity.Name == "Warehouse");
        var dispatches = Assert.Single(warehouse.Relations);
        Assert.Equal("Dispatches", dispatches.SourceNavigationProperty);
        Assert.Equal("SourceId", Assert.Single(dispatches.ColumnPairs).Source.ColumnName ?? Assert.Single(dispatches.ColumnPairs).Source.Property.Name);

        var unpaired = Assert.Single(builder.Records, r => r.Reason.Contains("nothing in the source says which collection goes over which key", StringComparison.Ordinal));
        Assert.Equal("Receipts", unpaired.Property);
    }

    /// <summary>
    /// [InverseProperty(nameof(Type.Member))] on the collection itself names the reference of
    /// the other class, qualified by its type - the form an annotation has to take for a
    /// member of another class - and is read like the bare and the literal form.
    /// </summary>
    [Fact]
    public void AnInversePropertyNamedThroughItsTypeIsRead()
    {
        const string annotatedWarehouse = """
            namespace Shop;

            public class Warehouse
            {
                public int WarehouseId { get; set; }

                [InverseProperty(nameof(Transfer.Target))]
                public List<Transfer> Receipts { get; set; } = [];

                [InverseProperty(nameof(Transfer.Source))]
                public List<Transfer> Dispatches { get; set; } = [];
            }
            """;
        const string transfer = """
            namespace Shop;

            public class Transfer
            {
                public int TransferId { get; set; }

                public int SourceId { get; set; }

                public int TargetId { get; set; }

                [ForeignKey(nameof(SourceId))]
                public Warehouse Source { get; set; } = null!;

                [ForeignKey(nameof(TargetId))]
                public Warehouse Target { get; set; } = null!;
            }
            """;

        var builder = new NHibernateEntityBuilder();
        var parser = new EFCoreEntityParser(builder);
        parser.Parse(annotatedWarehouse);
        parser.Parse(transfer);

        CatalogCompletion.Complete(builder, new FakeCatalogReader(WarehousesImage(), TransfersImage()));
        builder.Build();

        Assert.DoesNotContain(builder.Records, r => r.Reason.Contains("[InverseProperty]", StringComparison.Ordinal) && r.Kind == ConversionRecordKind.Incompleteness);

        var warehouse = builder.EntityMaps.Single(em => em.Entity.Name == "Warehouse");
        Assert.Equal("Target", Assert.Single(warehouse.Relations, r => r.SourceNavigationProperty == "Receipts").InverseRelationName);
        Assert.Equal("Source", Assert.Single(warehouse.Relations, r => r.SourceNavigationProperty == "Dispatches").InverseRelationName);

        var mapping = builder.Build().Single(o => o.Content.Contains("<class name=\"Warehouse\"", StringComparison.Ordinal)).Content.Replace("\r\n", "\n");
        Assert.Matches("<bag name=\"Receipts\"[^>]*>\\s*<key column=\"TargetId\"", mapping);
        Assert.Matches("<bag name=\"Dispatches\"[^>]*>\\s*<key column=\"SourceId\"", mapping);
    }
}
