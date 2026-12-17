using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;
using Tests.Database;
using Tests.Differential;

namespace Tests.Combined;

/// <summary>
/// The entity name of a JPA source other than the class name - @Entity(name), the name of an
/// orm.xml &lt;entity&gt; -: JPQL names the entity by it, and a class without @Table(name) maps
/// the table of that name. The query resolves to the class, and the table is the entity name's
/// in every target; the rows are those of the table.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class JpaEntityNameTest(TestSchemaFixture fixture)
{
    private static int assemblies;

    private ConversionSource Annotated => new()
    {
        Name = "ShopClient.java",
        ContentType = ConversionContentType.Java,
        Content = $$"""
            package Shop;

            import jakarta.persistence.*;

            @Entity(name = "NamedClient")
            @Table(schema = "{{fixture.SchemaName}}")
            public class ShopClient {
                @Id
                @Column(name = "ClientId")
                private Integer ClientId;

                @Column(name = "Name", nullable = false, length = 100)
                private String Name;
            }
            """,
    };

    private ConversionSource[] Mapped =>
    [
        new()
        {
            Name = "ShopClient.java",
            ContentType = ConversionContentType.Java,
            Content = """
                package Shop;

                public class ShopClient {
                    private Integer ClientId;
                    private String Name;
                }
                """,
        },
        new()
        {
            Name = "orm.xml",
            ContentType = ConversionContentType.XML,
            Content = $"""
                <?xml version="1.0" encoding="UTF-8"?>
                <entity-mappings xmlns="https://jakarta.ee/xml/ns/persistence/orm" version="3.2">
                  <package>Shop</package>
                  <entity class="ShopClient" name="NamedClient">
                    <table schema="{fixture.SchemaName}" />
                    <attributes>
                      <id name="ClientId"><column name="ClientId" /></id>
                      <basic name="Name"><column name="Name" nullable="false" length="100" /></basic>
                    </attributes>
                  </entity>
                </entity-mappings>
                """,
        },
    ];

    private const string Query = "select c.ClientId as ClientId, c.Name as Name from NamedClient c where c.ClientId > 1";

    private static ConversionResult Translate(ORMEnum source, ORMEnum target, IEnumerable<ConversionSource> entities)
        => ConversionHandler.Convert(source, target,
            [.. entities, new ConversionSource { Name = "FindClients.jpql", ContentType = ConversionContentType.JpqlQuery, Content = Query }]);

    public static TheoryData<ORMEnum, ORMEnum, bool> Pairs()
    {
        var data = new TheoryData<ORMEnum, ORMEnum, bool>();
        foreach (var source in new[] { ORMEnum.Hibernate, ORMEnum.EclipseLink })
        {
            foreach (var target in new[] { ORMEnum.Dapper, ORMEnum.EFCore, ORMEnum.NHibernate, ORMEnum.Hibernate, ORMEnum.EclipseLink, ORMEnum.MyBatis })
            {
                data.Add(source, target, false);
                data.Add(source, target, true);
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Pairs))]
    public void TheQueryResolvesTheEntityNameToTheClassOverTheTableOfThatName(ORMEnum source, ORMEnum target, bool ormXml)
    {
        var result = Translate(source, target, ormXml ? Mapped : [Annotated]);

        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.DoesNotContain(result.Records, r => r.Reason.Contains("No entity was mapped to table", StringComparison.Ordinal));

        var artifacts = string.Join("\n", result.Sources.Select(s => s.Content));
        Assert.Contains("NamedClient", artifacts, StringComparison.Ordinal);
        Assert.Contains("ShopClient", artifacts, StringComparison.Ordinal);
        Assert.DoesNotContain("Set<NamedClient>", artifacts, StringComparison.Ordinal);
        Assert.DoesNotContain("Query<NamedClient>", artifacts, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(ORMEnum.Dapper)]
    [InlineData(ORMEnum.EFCore)]
    [InlineData(ORMEnum.NHibernate)]
    public void TheRowsAreThoseOfTheTableOfTheEntityName(ORMEnum target)
    {
        fixture.SkipIfUnavailable();
        var table = $"{fixture.SchemaName}.NamedClient";
        Execute($"""
            IF OBJECT_ID('{table}') IS NOT NULL DROP TABLE {table};
            CREATE TABLE {table} (ClientId int NOT NULL PRIMARY KEY, Name nvarchar(100) NOT NULL);
            INSERT INTO {table} VALUES (1, N'Ann'), (2, N'Bob'), (3, N'Cid');
            """);
        try
        {
            using var prepared = PreparedQuery.Prepare(
                $"JpaEntityName{Interlocked.Increment(ref assemblies)}", target, Translate(ORMEnum.Hibernate, target, [Annotated]), TestDatabase.ConnectionString!);
            var rows = prepared.Run("jpa-entity-name", [], ["ClientId", "Name"], projection: true);

            Assert.Equal(["2\t\"Bob\"", "3\t\"Cid\""], ResultRow.Sorted(rows.Select(row => ResultRow.Render(row, new ResultRow.RenderSettings()))));
        }
        finally
        {
            Execute($"IF OBJECT_ID('{table}') IS NOT NULL DROP TABLE {table};");
        }
    }

    private void Execute(string sql)
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
