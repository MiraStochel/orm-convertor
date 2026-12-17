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
/// The identifier of an entity whose table has no primary key (decision 261): for a target
/// that requires one - NHibernate, Hibernate, EclipseLink - the catalog supplies the unique
/// constraint whose every column admits no NULL, the one with the fewest columns, then the
/// first by name, and says which; a constraint with a column that admits NULL is not taken,
/// a source that states the entity has no key is not contradicted, and the targets that need
/// no identifier are left as they were. The facts it rests on are measured in
/// <c>NHibernate/NHibernateUniqueKeyIdentifierProviderTest</c> and the
/// <c>UniqueKeyIdentifierClaimsTest</c> of both Java implementations; the second half runs
/// what the NHibernate target writes over a table of the test schema.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class UniqueKeyIdentifierTest(TestSchemaFixture fixture)
{
    private const string Classes = """
        namespace Shop;

        public class Jotting
        {
            public int JottingNumber { get; set; }

            public string Code { get; set; }

            public string Body { get; set; }

            public int Level { get; set; }
        }
        """;

    private static ColumnImage Column(string name, DatabaseType type, bool nullable = false)
        => new() { Name = name, Type = type, IsNullable = nullable, IsIdentity = false, IsUnicode = type == DatabaseType.VarChar ? true : null, Length = type == DatabaseType.VarChar ? 40 : null };

    private static FakeCatalogReader Catalog(bool codeNullable = false, params UniqueConstraintImage[] constraints) => new(JottingsImage(codeNullable, constraints));

    private static TableImage JottingsImage(bool codeNullable, UniqueConstraintImage[] constraints) => new()
    {
        Schema = "dbo",
        Name = "Jottings",
        Columns =
        [
            Column("JottingNumber", DatabaseType.Integer),
            Column("Code", DatabaseType.VarChar, codeNullable),
            Column("Body", DatabaseType.VarChar),
            Column("Level", DatabaseType.Integer),
        ],
        PrimaryKeyColumns = [],
        ForeignKeys = [],
        UniqueConstraints = constraints,
    };

    private static UniqueConstraintImage Unique(string name, params string[] columns) => new() { Name = name, Columns = columns };

    private static ConversionResult Convert(ORMEnum target, ICatalogReader catalog, ORMEnum source = ORMEnum.Dapper, string classes = Classes)
        => ConversionHandler.Convert(source, target,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = classes, Name = "Jotting.cs" },
            new ConversionSource { ContentType = ConversionContentType.SqlQuery, Content = "SELECT * FROM Jottings AS j WHERE j.Level > 1", Name = "Deep.sql" },
        ],
        catalog);

    private static bool RequiresAKey(ORMEnum target) => target is ORMEnum.NHibernate or ORMEnum.Hibernate or ORMEnum.EclipseLink;

    private static ConversionRecord? KeySupplied(ConversionResult result)
        => result.Records.SingleOrDefault(r => r.Kind == ConversionRecordKind.Supplied && r.Category == MappingFactCategory.PrimaryKey && r.Entity == "Jotting");

    private static string Entity(ConversionResult result)
        => string.Join("\n", result.Sources.Where(s => s.ContentType is ConversionContentType.XML or ConversionContentType.JavaEntity or ConversionContentType.CSharpEntity).Select(s => s.Content));

    public static TheoryData<ORMEnum> AllTargets() => [ORMEnum.Dapper, ORMEnum.EFCore, ORMEnum.NHibernate, ORMEnum.Hibernate, ORMEnum.EclipseLink, ORMEnum.MyBatis];

    [Theory]
    [MemberData(nameof(AllTargets))]
    public void AUniqueConstraintOverColumnsWithoutNullIsTheIdentifierWhereTheTargetRequiresOne(ORMEnum target)
    {
        var result = Convert(target, Catalog(constraints: Unique("UQ_Jottings_Number", "JottingNumber")));

        if (!RequiresAKey(target))
        {
            Assert.Null(KeySupplied(result));
            Assert.DoesNotContain(result.Records, r => r.Reason.Contains("decision 261", StringComparison.Ordinal));
            return;
        }

        var supplied = KeySupplied(result);
        Assert.NotNull(supplied);
        Assert.StartsWith("Primary key (JottingNumber) supplied by the database catalog from the unique constraint 'UQ_Jottings_Number' of 'dbo.Jottings'", supplied.Reason, StringComparison.Ordinal);
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);

        // The entity is generated, so the whole row goes out in the target's own language.
        Assert.Contains(result.Sources, s => s.ContentType is ConversionContentType.HqlQuery or ConversionContentType.JpqlQuery);
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Fallback);
        Assert.Contains(target == ORMEnum.NHibernate ? "<id name=\"JottingNumber\"" : "@Id", Entity(result), StringComparison.Ordinal);

        // The constraint's uniqueness is the identifier's and is not supplied a second time.
        Assert.DoesNotContain(result.Records, r => r.Category == MappingFactCategory.UniqueConstraint);
    }

    [Fact]
    public void ACompositeConstraintGivesACompositeIdentifier()
    {
        var result = Convert(ORMEnum.NHibernate, Catalog(constraints: Unique("UQ_Jottings_CodeLevel", "Code", "Level")));

        Assert.StartsWith("Primary key (Code, Level) supplied", KeySupplied(result)!.Reason, StringComparison.Ordinal);
        var mapping = Entity(result);
        Assert.Contains("<composite-id>", mapping, StringComparison.Ordinal);
        Assert.Contains("<key-property name=\"Code\"", mapping, StringComparison.Ordinal);
        Assert.Contains("<key-property name=\"Level\"", mapping, StringComparison.Ordinal);
    }

    [Fact]
    public void OfSeveralTheFewestColumnsThenTheFirstNameIsTakenAndSaid()
    {
        var result = Convert(ORMEnum.Hibernate, Catalog(constraints:
        [
            Unique("UQ_Jottings_Pair", "Code", "Level"),
            Unique("UQ_Jottings_Number", "JottingNumber"),
            Unique("UQ_Jottings_Code", "Code"),
        ]));

        var reason = KeySupplied(result)!.Reason;
        Assert.StartsWith("Primary key (Code) supplied by the database catalog from the unique constraint 'UQ_Jottings_Code'", reason, StringComparison.Ordinal);
        Assert.Contains("Of the unique constraints that qualify ('UQ_Jottings_Pair', 'UQ_Jottings_Number', 'UQ_Jottings_Code'), the one with the fewest columns, then the first by name, was taken.", reason, StringComparison.Ordinal);

        // The two constraints that did not become the identifier stay constraints.
        Assert.Equal(2, result.Records.Count(r => r.Kind == ConversionRecordKind.Supplied && r.Category == MappingFactCategory.UniqueConstraint));
    }

    [Theory]
    [InlineData(ORMEnum.NHibernate)]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.EclipseLink)]
    public void AConstraintWithAColumnThatAdmitsNullIsNotTakenAndTheEntityIsRefusedAsBefore(ORMEnum target)
    {
        var result = Convert(target, Catalog(codeNullable: true, Unique("UQ_Jottings_Code", "Code")));

        Assert.Null(KeySupplied(result));
        var incomplete = Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Incompleteness && r.Category == MappingFactCategory.PrimaryKey);
        Assert.Contains("'UQ_Jottings_Code' (Code): its column 'Code' admits NULL", incomplete.Reason, StringComparison.Ordinal);
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Failure && r.Entity == "Jotting" && r.Category == MappingFactCategory.PrimaryKey);
    }

    /// <summary>
    /// A foreign key of another table that references the constraint pairs with the identifier
    /// it became as with a primary key: the relation of the navigation over it gets the column
    /// pair, referencing column to the identifier's column.
    /// </summary>
    [Fact]
    public void AForeignKeyThatReferencesTheConstraintPairsWithTheIdentifier()
    {
        const string remark = """
            namespace Shop;

            public class Remark
            {
                public int RemarkId { get; set; }

                public string JottingCode { get; set; }

                public Jotting Jotting { get; set; }
            }
            """;

        var remarks = new TableImage
        {
            Schema = "dbo",
            Name = "Remarks",
            Columns = [Column("RemarkId", DatabaseType.Integer), Column("JottingCode", DatabaseType.VarChar)],
            PrimaryKeyColumns = ["RemarkId"],
            ForeignKeys =
            [
                new ForeignKeyImage { Name = "FK_Remarks_Jottings", ReferencedSchema = "dbo", ReferencedTable = "Jottings", Columns = [new ForeignKeyColumn("JottingCode", "Code")] },
            ],
        };

        var jottings = JottingsImage(false, [Unique("UQ_Jottings_Code", "Code")]);

        var builder = new NHibernateWrappers.NHibernateEntityBuilder();
        var parser = new DapperWrappers.DapperEntityParser(builder);
        parser.Parse(Classes);
        parser.Parse(remark);

        CatalogCompletion.Complete(builder, new FakeCatalogReader(jottings, remarks));
        builder.Build();

        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Supplied && r.Category == MappingFactCategory.PrimaryKey && r.Entity == "Jotting"
            && r.Reason.Contains("'UQ_Jottings_Code'", StringComparison.Ordinal));
        Assert.Contains(builder.Records, r => r.Kind == ConversionRecordKind.Supplied && r.Category == MappingFactCategory.ForeignKeyColumns && r.Entity == "Remark");
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);

        var relation = Assert.Single(builder.EntityMaps.Single(em => em.Entity.Name == "Remark").Relations);
        Assert.Equal("Jotting", relation.TargetEntity);
        Assert.Equal(Cardinality.ManyToOne, relation.Cardinality);
        Assert.Null(relation.AlternateKey);
        var pair = Assert.Single(relation.ColumnPairs);
        Assert.Equal("JottingCode", pair.Source.ColumnName ?? pair.Source.Property.Name);
        Assert.Equal("Code", pair.Target.ColumnName ?? pair.Target.Property.Name);
    }

    [Fact]
    public void AStatedKeylessnessIsNotContradicted()
    {
        const string keyless = """
            using Microsoft.EntityFrameworkCore;

            namespace Shop;

            [Keyless]
            public class Jotting
            {
                public int JottingNumber { get; set; }

                public string Code { get; set; }

                public string Body { get; set; }

                public int Level { get; set; }
            }
            """;

        var result = Convert(ORMEnum.NHibernate, Catalog(constraints: Unique("UQ_Jottings_Number", "JottingNumber")), ORMEnum.EFCore, keyless);

        Assert.Null(KeySupplied(result));
        var failure = Assert.Single(result.Records, r => r.Kind == ConversionRecordKind.Failure && r.Category == MappingFactCategory.PrimaryKey);
        Assert.Contains("the source states the entity has no key", failure.Reason, StringComparison.Ordinal);
    }

    /* ---- the NHibernate target, run over the test schema ------------------------------- */

    private static int assemblies;

    private string Schema => fixture.SchemaName;

    private string DropStatement => $"IF OBJECT_ID('{Schema}.Jottings') IS NOT NULL DROP TABLE {Schema}.Jottings;";

    private void Execute(string sql)
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// The conversion over the catalog of the test database while the table stands, and the
    /// rows the method of each query returns. A reader of its own, not the fixture's caching
    /// one: the table exists only for this test.
    /// </summary>
    private (ConversionResult Result, List<string> Rows) Run(ORMEnum target, string constraintColumns, string sql, bool projection, params string[] fields)
    {
        Execute($"""
            {DropStatement}
            CREATE TABLE {Schema}.Jottings (JottingNumber int NOT NULL, Code nvarchar(40) NOT NULL, Body nvarchar(40) NOT NULL, Level int NOT NULL,
                CONSTRAINT UQ_Jottings_Key UNIQUE ({constraintColumns}));
            INSERT INTO {Schema}.Jottings VALUES (1, N'a', N'first', 1), (2, N'a', N'second', 2), (3, N'b', N'third', 2);
            """);
        try
        {
            var result = ConversionHandler.Convert(ORMEnum.Dapper, target,
            [
                new ConversionSource { ContentType = ConversionContentType.CSharp, Content = Classes, Name = "Jotting.cs" },
                new ConversionSource { ContentType = ConversionContentType.SqlQuery, Content = sql, Name = "Deep.sql" },
            ], TestDatabase.ConnectionString);

            using var prepared = PreparedQuery.Prepare($"UniqueKeyIdentifier{Interlocked.Increment(ref assemblies)}", target, result, TestDatabase.ConnectionString!);
            var rows = prepared.Run("unique-key-identifier", [], fields, projection)
                .Select(row => string.Join("|", row))
                .Order(StringComparer.Ordinal)
                .ToList();
            return (result, rows);
        }
        finally
        {
            Execute(DropStatement);
        }
    }

    [Theory]
    [InlineData(ORMEnum.Dapper, "JottingNumber")]
    [InlineData(ORMEnum.NHibernate, "JottingNumber")]
    [InlineData(ORMEnum.NHibernate, "Code, Level")]
    public void TheWholeRowsOverTheIdentifierAreTheRowsOfTheSource(ORMEnum target, string constraintColumns)
    {
        fixture.SkipIfUnavailable();

        var (result, rows) = Run(target, constraintColumns, $"SELECT * FROM {Schema}.Jottings AS j WHERE j.Level > 1", false, "JottingNumber", "Code", "Body", "Level");

        Assert.DoesNotContain(result.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback);
        Assert.Equal(target == ORMEnum.NHibernate, KeySupplied(result) is not null);
        Assert.Equal(2, rows.Count);
        Assert.Contains(rows, row => row.Contains("second", StringComparison.Ordinal));
        Assert.Contains(rows, row => row.Contains("third", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(ORMEnum.Dapper)]
    [InlineData(ORMEnum.NHibernate)]
    public void AProjectionOverTheIdentifierReturnsTheRowsOfTheSource(ORMEnum target)
    {
        fixture.SkipIfUnavailable();

        var (result, rows) = Run(target, "JottingNumber", $"SELECT j.Body, j.Level FROM {Schema}.Jottings AS j WHERE j.Code = 'a'", true, "Body", "Level");

        Assert.Equal(["first|1", "second|2"], rows);
        Assert.Equal(target == ORMEnum.NHibernate, result.Sources.Any(s => s.ContentType == ConversionContentType.HqlQuery));
    }
}
