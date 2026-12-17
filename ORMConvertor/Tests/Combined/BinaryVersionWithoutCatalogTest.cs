using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;
using Tests.Database;
using Tests.Differential;

namespace Tests.Combined;

/// <summary>
/// A version over a byte array - EF Core's [Timestamp] or IsRowVersion(), a JPA @Version
/// byte[] - is the row version SQL Server produces on every write, and the source states it
/// without a catalog (decision 179). NHibernate types a version element that names no type as
/// Int32, whatever the property, and fails reading the bytes; the mapping states the binary type
/// the database generates, as it does where the catalog supplied the family. The rows of the
/// artifact are those of the source's table.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class BinaryVersionWithoutCatalogTest(TestSchemaFixture fixture)
{
    private static int assemblies;

    private string Table => "VersionedProducts";

    private ConversionSource[] Units(string versionStatement) =>
    [
        new()
        {
            Name = "Product.cs",
            ContentType = ConversionContentType.CSharp,
            Content = $$"""
                using System.ComponentModel.DataAnnotations;
                using System.ComponentModel.DataAnnotations.Schema;

                namespace Shop;

                [Table("{{Table}}", Schema = "{{fixture.SchemaName}}")]
                public class Product
                {
                    public int ProductId { get; set; }

                    public string Name { get; set; } = null!;

                    {{versionStatement}}
                    public byte[] Version { get; set; } = null!;
                }

                public class ShopContext : DbContext
                {
                    public DbSet<Product> Products { get; set; } = null!;

                    protected override void OnModelCreating(ModelBuilder modelBuilder)
                    {
                        {{(versionStatement.Length == 0 ? "modelBuilder.Entity<Product>().Property(p => p.Version).IsRowVersion();" : string.Empty)}}
                    }
                }
                """,
        },
        new()
        {
            Name = "FindProductVersions.cs",
            ContentType = ConversionContentType.CSharp,
            Content = """
                public static class Queries
                {
                    public static object FindProductVersions(ShopContext ctx)
                        => ctx.Products.Select(p => new { p.ProductId, p.Version }).ToList();
                }
                """,
        },
    ];

    private static ConversionResult Translate(ConversionSource[] units, ORMEnum target)
        => ConversionHandler.Convert(ORMEnum.EFCore, target, [.. units]);

    /// <summary>
    /// The fact the mapping rests on, measured on NHibernate 5.7.0 by its own configuration: a
    /// version element that names no type is Int32 over a byte array as over anything else.
    /// </summary>
    [Theory]
    [InlineData("", "Int32")]
    [InlineData(" type=\"binary\" generated=\"always\"", "Byte[]")]
    public void NHibernateTypesAVersionWithoutATypeAsInt32(string attributes, string type)
    {
        const string entity = "namespace VersionProbe;\n\npublic class Product\n{\n    public virtual int ProductId { get; set; }\n\n    public virtual byte[] Version { get; set; }\n}\n";
        var mapping = $"""
            <?xml version="1.0" encoding="utf-8" ?>
            <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="VersionProbe">
              <class name="Product" table="Products">
                <id name="ProductId" type="Int32"><generator class="assigned" /></id>
                <version name="Version"{attributes} />
              </class>
            </hibernate-mapping>
            """;
        var compiled = Verification.GeneratedEntityCompiler.CompileOrFail(
            "BinaryVersionProbe" + (attributes.Length == 0 ? "Bare" : "Binary"), [entity], Verification.GeneratedEntityCompiler.NHibernateConsumerReferences);

        string? versionType = null;
        Verification.NHibernateAcceptance.UseConfiguration(compiled, [mapping],
            configuration => versionType = configuration.ClassMappings.Single().Version!.Type.Name);

        Assert.Equal(type, versionType);
    }

    [Theory]
    [InlineData("[Timestamp]")]
    [InlineData("")]
    public void NHibernateStatesTheBinaryVersionTheDatabaseGenerates(string versionStatement)
    {
        var result = Translate(Units(versionStatement), ORMEnum.NHibernate);

        var mapping = Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.XML && s.Content.Contains("<class name=\"Product\"", StringComparison.Ordinal)).Content;
        Assert.Contains("<version name=\"Version\" generated=\"always\" type=\"binary\">", mapping, StringComparison.Ordinal);
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
    }

    /// <summary>The rows of the NHibernate artifact are those of the Dapper artifact over the same table: the bytes of each row's version.</summary>
    [Fact]
    public void NHibernateReadsTheVersionsOfTheTable()
    {
        fixture.SkipIfUnavailable();
        Execute($"""
            IF OBJECT_ID('{fixture.SchemaName}.{Table}') IS NOT NULL DROP TABLE {fixture.SchemaName}.{Table};
            CREATE TABLE {fixture.SchemaName}.{Table} (ProductId int NOT NULL PRIMARY KEY, Name nvarchar(50) NOT NULL, Version rowversion NOT NULL);
            INSERT INTO {fixture.SchemaName}.{Table} (ProductId, Name) VALUES (1, N'Pen'), (2, N'Ink');
            """);
        try
        {
            var units = Units("[Timestamp]");
            var dapper = Rows(ORMEnum.Dapper, units);

            Assert.Equal(2, dapper.Count);
            Assert.Equal(dapper, Rows(ORMEnum.NHibernate, units));
        }
        finally
        {
            Execute($"IF OBJECT_ID('{fixture.SchemaName}.{Table}') IS NOT NULL DROP TABLE {fixture.SchemaName}.{Table};");
        }
    }

    private List<string> Rows(ORMEnum target, ConversionSource[] units)
    {
        using var prepared = PreparedQuery.Prepare(
            $"BinaryVersion{Interlocked.Increment(ref assemblies)}", target, Translate(units, target), TestDatabase.ConnectionString!);
        var rows = prepared.Run("binary-version", [], ["ProductId", "Version"], projection: true);

        // The canonical form of decision 089 has no rule for bytes; the version is compared as its hexadecimal spelling.
        return ResultRow.Sorted(rows.Select(row => ResultRow.Render([.. row.Select(value => value is byte[] bytes ? Convert.ToHexString(bytes) : value)], new ResultRow.RenderSettings())));
    }

    private void Execute(string sql)
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
