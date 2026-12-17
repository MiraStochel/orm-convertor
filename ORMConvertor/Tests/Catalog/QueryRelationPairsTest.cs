using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DatabaseCatalog;
using Model;
using Model.AbstractRepresentation.Enums;
using OrmConvertor;
using Tests.Database;
using Tests.Differential;

namespace Tests.Catalog;

/// <summary>
/// The foreign key columns of a relation a query joins or correlates along and neither side
/// states (decision 262): an EF Core navigation over a shadow foreign key, read into Dapper or
/// MyBatis, whose query writes the join condition itself and whose mapping carries no foreign
/// key. The query demands the pairs, the catalog supplies them from the one foreign key
/// between the two tables, the query is read again with them, and the record says they
/// serve the queries only; the entity artifacts do not change. Two foreign keys between the
/// tables, none, or no catalog leave the query refused as before, with a record that says
/// which. A target that states foreign keys in its mapping keeps the pairs of the entity
/// phase, and the shapes that state their join - SQL, a shared key read from the identifier
/// generator - demand nothing.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class QueryRelationPairsTest(TestSchemaFixture fixture)
{
    private string Schema => fixture.SchemaName;

    private static string Domain(string schema) => $$"""
        using System.Collections.Generic;
        using System.ComponentModel.DataAnnotations;
        using System.ComponentModel.DataAnnotations.Schema;
        using Microsoft.EntityFrameworkCore;

        namespace Shop;

        [Table("Patrons", Schema = "{{schema}}")]
        public class Patron
        {
            [Key]
            public int PatronId { get; set; }
            public string Name { get; set; }
            public List<Ticket> Tickets { get; set; }
        }

        [Table("Tickets", Schema = "{{schema}}")]
        public class Ticket
        {
            [Key]
            public int TicketId { get; set; }
            public decimal Price { get; set; }
            public Patron Patron { get; set; }
        }
        """;

    private const string Code = """
        using System.Linq;

        namespace Shop;

        public class Reports(ShopContext db)
        {
            public object Holders() => db.Tickets.Select(t => new { t.TicketId, t.Patron.Name }).ToList();

            public object Spenders() => db.Patrons.Where(p => p.Tickets.Any(t => t.Price > 8m)).Select(p => p.Name).ToList();
        }
        """;

    private static ConversionResult Convert(ORMEnum target, ICatalogReader? catalog, string schema)
        => ConversionHandler.Convert(ORMEnum.EFCore, target,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = Domain(schema), Name = "Domain.cs" },
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = Code, Name = "Reports.cs" },
        ], catalog);

    private static ColumnImage Column(string name, DatabaseType type, bool nullable = false)
        => new() { Name = name, Type = type, IsNullable = nullable, IsIdentity = false };

    /// <summary>The two tables as images, with the foreign keys from the tickets to the patrons given.</summary>
    private static FakeCatalogReader Catalog(params ForeignKeyImage[] foreignKeys) => new(
        new TableImage
        {
            Schema = "dbo",
            Name = "Patrons",
            Columns = [Column("PatronId", DatabaseType.Integer), Column("Name", DatabaseType.VarChar)],
            PrimaryKeyColumns = ["PatronId"],
            ForeignKeys = [],
        },
        new TableImage
        {
            Schema = "dbo",
            Name = "Tickets",
            Columns = [Column("TicketId", DatabaseType.Integer), Column("Price", DatabaseType.Decimal), Column("PatronId", DatabaseType.Integer), Column("PayerId", DatabaseType.Integer, nullable: true)],
            PrimaryKeyColumns = ["TicketId"],
            ForeignKeys = foreignKeys,
        });

    private static ForeignKeyImage ForeignKey(string name, string column)
        => new() { Name = name, ReferencedSchema = "dbo", ReferencedTable = "Patrons", Columns = [new ForeignKeyColumn(column, "PatronId")] };

    private static string Queries(ConversionResult result)
        => string.Join("\n", result.Sources.Where(s => s.ContentType.IsQuery() || s.ContentType == ConversionContentType.XML).Select(s => s.Content));

    private static IEnumerable<ConversionRecord> Of262(ConversionResult result)
        => result.Records.Where(r => r.Reason.Contains("(decision 262)", StringComparison.Ordinal));

    public static TheoryData<ORMEnum> SqlTargets() => [ORMEnum.Dapper, ORMEnum.MyBatis];

    [Theory]
    [MemberData(nameof(SqlTargets))]
    public void TheCatalogSuppliesThePairsForTheQueriesAndNothingForTheMapping(ORMEnum target)
    {
        var result = Convert(target, Catalog(ForeignKey("FK_Tickets_Patrons", "PatronId")), "dbo");

        Assert.DoesNotContain(result.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Loss && r.Feature is not null);

        var queries = Queries(result);
        Assert.Contains("INNER JOIN dbo.Patrons t_Patron ON t.PatronId = t_Patron.PatronId", queries, StringComparison.Ordinal);
        Assert.Contains("WHERE EXISTS (SELECT * FROM dbo.Tickets AS t WHERE t.PatronId = p.PatronId", queries, StringComparison.Ordinal);

        // One record per relation, at the query that demanded it first, said to serve the queries only.
        var supplied = Of262(result).Where(r => r.Kind == ConversionRecordKind.Supplied).ToList();
        Assert.Equal(2, supplied.Count);
        Assert.All(supplied, r => Assert.Equal(QueryFeature.Join, r.Feature));
        Assert.All(supplied, r => Assert.Null(r.Category));
        Assert.Contains(supplied, r => r.Query == "Holders" && r.Entity == "Ticket" && r.Property == "Patron"
            && r.Reason.StartsWith("Foreign key columns (PatronId) of 'dbo.Tickets' towards 'dbo.Patrons' supplied by the database catalog (FK_Tickets_Patrons)", StringComparison.Ordinal)
            && r.Reason.Contains("the columns serve the queries of the conversion only", StringComparison.Ordinal));
        Assert.Contains(supplied, r => r.Query == "Spenders" && r.Entity == "Patron" && r.Property == "Tickets");

        // Nothing of it reached the entity artifacts.
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Supplied && r.Category == MappingFactCategory.ForeignKeyColumns);
        Assert.DoesNotContain(result.Sources, s => s.ContentType == ConversionContentType.XML && s.Content.Contains("<association", StringComparison.Ordinal));
    }

    [Theory]
    [MemberData(nameof(SqlTargets))]
    public void TwoForeignKeysBetweenTheTablesAreNamedAndTheQueryIsRefusedAsBefore(ORMEnum target)
    {
        var result = Convert(target, Catalog(ForeignKey("FK_Tickets_Holder", "PatronId"), ForeignKey("FK_Tickets_Payer", "PayerId")), "dbo");

        Assert.DoesNotContain(Of262(result), r => r.Kind == ConversionRecordKind.Supplied);
        Assert.Contains(Of262(result), r => r.Kind == ConversionRecordKind.Incompleteness && r.Query == "Holders"
            && r.Reason.StartsWith("The catalog holds 2 foreign keys from 'dbo.Tickets' to 'dbo.Patrons' (FK_Tickets_Holder, FK_Tickets_Payer)", StringComparison.Ordinal));
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Failure && r.Query == "Spenders" && r.Feature == QueryFeature.Subquery);
    }

    [Fact]
    public void NoForeignKeyBetweenTheTablesIsSaid()
    {
        var result = Convert(ORMEnum.Dapper, Catalog(), "dbo");

        Assert.Contains(Of262(result), r => r.Kind == ConversionRecordKind.Incompleteness
            && r.Reason.StartsWith("The catalog holds no foreign key from 'dbo.Tickets' to 'dbo.Patrons'", StringComparison.Ordinal));
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Failure && r.Query == "Spenders");
    }

    [Fact]
    public void WithoutACatalogTheMissingConnectionIsSaid()
    {
        var result = Convert(ORMEnum.Dapper, null, "dbo");

        Assert.Contains(Of262(result), r => r.Kind == ConversionRecordKind.Incompleteness && r.Query == "Holders"
            && r.Reason.StartsWith("No database connection is configured", StringComparison.Ordinal));
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Loss && r.Query == "Holders" && r.Feature == QueryFeature.Join);
    }

    /// <summary>A target that states the foreign key in its mapping had the pairs from the entity phase; the queries demand nothing more.</summary>
    [Theory]
    [InlineData(ORMEnum.EFCore)]
    [InlineData(ORMEnum.NHibernate)]
    [InlineData(ORMEnum.Hibernate)]
    public void ATargetWhoseMappingStatesTheForeignKeyTakesThePairsOfTheEntityPhase(ORMEnum target)
    {
        var result = Convert(target, Catalog(ForeignKey("FK_Tickets_Patrons", "PatronId")), "dbo");

        Assert.Empty(Of262(result));
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Supplied && r.Category == MappingFactCategory.ForeignKeyColumns && r.Entity == "Ticket");
    }

    /// <summary>The shared key read from NHibernate's foreign generator joins key to key, and the query demands nothing.</summary>
    [Fact]
    public void ASharedKeyOneToOneDemandsNothing()
    {
        const string classes = """
            namespace Shop;

            public class Patron
            {
                public virtual int PatronId { get; set; }
                public virtual string Name { get; set; }
                public virtual Card Card { get; set; }
            }

            public class Card
            {
                public virtual int PatronId { get; set; }
                public virtual string Number { get; set; }
                public virtual Patron Patron { get; set; }
            }
            """;
        const string mapping = """
            <?xml version="1.0" encoding="utf-8" ?>
            <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" assembly="Shop">
              <class name="Patron" table="Patrons">
                <id name="PatronId" type="Int32"><generator class="assigned" /></id>
                <property name="Name" type="String" />
                <one-to-one name="Card" class="Card" />
              </class>
              <class name="Card" table="Cards">
                <id name="PatronId" type="Int32"><generator class="foreign"><param name="property">Patron</param></generator></id>
                <property name="Number" type="String" />
                <one-to-one name="Patron" class="Patron" constrained="true" />
              </class>
            </hibernate-mapping>
            """;

        var result = ConversionHandler.Convert(ORMEnum.NHibernate, ORMEnum.Dapper,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = classes, Name = "Shop.cs" },
            new ConversionSource { ContentType = ConversionContentType.XML, Content = mapping, Name = "Shop.hbm.xml" },
            new ConversionSource { ContentType = ConversionContentType.HqlQuery, Content = "select p.Name, c.Number from Patron p join p.Card c", Name = "Cards.hql" },
        ]);

        Assert.Empty(Of262(result));
        Assert.Contains("INNER JOIN Cards c ON c.PatronId = p.PatronId", Queries(result), StringComparison.Ordinal);
    }

    /* ---- the Dapper target, run over the test schema ---------------------------------- */

    private static int assemblies;

    private string DropStatements
        => $"IF OBJECT_ID('{Schema}.Tickets') IS NOT NULL DROP TABLE {Schema}.Tickets;\nIF OBJECT_ID('{Schema}.Patrons') IS NOT NULL DROP TABLE {Schema}.Patrons;";

    private void Execute(string sql)
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    /// <summary>The rows the Dapper method of one query of the code returns, over the tables while they stand.</summary>
    private List<string> Rows(string method, params string[] fields)
    {
        var code = $$"""
            using System.Linq;

            namespace Shop;

            public class Reports(ShopContext db)
            {
                {{method}}
            }
            """;

        // A reader of its own: the tables exist only for this test.
        var result = ConversionHandler.Convert(ORMEnum.EFCore, ORMEnum.Dapper,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = Domain(Schema), Name = "Domain.cs" },
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = code, Name = "Reports.cs" },
        ], TestDatabase.ConnectionString);

        Assert.Single(Of262(result), r => r.Kind == ConversionRecordKind.Supplied);

        using var prepared = PreparedQuery.Prepare($"QueryRelationPairs{Interlocked.Increment(ref assemblies)}", ORMEnum.Dapper, result, TestDatabase.ConnectionString!);
        return [.. prepared.Run("query-relation-pairs", [], fields, projection: true).Select(row => string.Join("|", row)).Order(StringComparer.Ordinal)];
    }

    [Fact]
    public void TheQueriesOverTheSuppliedPairsReturnTheRowsOfTheSource()
    {
        fixture.SkipIfUnavailable();

        Execute($"""
            {DropStatements}
            CREATE TABLE {Schema}.Patrons (PatronId int NOT NULL PRIMARY KEY, Name nvarchar(40) NOT NULL);
            CREATE TABLE {Schema}.Tickets (TicketId int NOT NULL PRIMARY KEY, Price decimal(9,2) NOT NULL, PatronId int NOT NULL
                CONSTRAINT FK_Tickets_Patrons REFERENCES {Schema}.Patrons (PatronId));
            INSERT INTO {Schema}.Patrons VALUES (1, N'Ann'), (2, N'Bob'), (3, N'Cid');
            INSERT INTO {Schema}.Tickets VALUES (10, 3.00, 1), (11, 9.00, 1), (12, 7.50, 2);
            """);
        try
        {
            Assert.Equal(["10|Ann", "11|Ann", "12|Bob"], Rows("public object Holders() => db.Tickets.Select(t => new { t.TicketId, t.Patron.Name }).ToList();", "TicketId", "Name"));
            Assert.Equal(["Ann"], Rows("public object Spenders() => db.Patrons.Where(p => p.Tickets.Any(t => t.Price > 8m)).Select(p => new { p.Name }).ToList();", "Name"));
        }
        finally
        {
            Execute(DropStatements);
        }
    }
}
