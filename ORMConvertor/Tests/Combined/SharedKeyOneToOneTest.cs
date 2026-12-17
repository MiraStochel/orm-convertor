using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;
using Tests.Database;
using Tests.Differential;

namespace Tests.Combined;

/// <summary>
/// NHibernate's shared primary key: a constrained &lt;one-to-one&gt; without property-ref on
/// the entity whose identifier the generator foreign takes from the other, and a bare
/// &lt;one-to-one&gt; back. NHibernate joins the two keys (decision 012), so the columns of the
/// constrained side are its identifier's and the inverse side takes its pairs from it; a join
/// along either reads the rows of the source in every target, without a catalog.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class SharedKeyOneToOneTest(TestSchemaFixture fixture)
{
    private static int assemblies;

    private const string Classes = """
        namespace Shop;

        public class SkCustomer
        {
            public virtual int CustomerId { get; set; }
            public virtual string Name { get; set; }
            public virtual SkProfile Profile { get; set; }
        }

        public class SkProfile
        {
            public virtual int ProfileId { get; set; }
            public virtual string Nickname { get; set; }
            public virtual SkCustomer Customer { get; set; }
        }
        """;

    private string Mapping => $"""
        <?xml version="1.0" encoding="utf-8"?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
          <class name="SkCustomer" table="SkCustomers" schema="{fixture.SchemaName}">
            <id name="CustomerId" column="CustomerId" type="Int32"><generator class="assigned" /></id>
            <property name="Name" column="Name" type="String" length="50" not-null="true" />
            <one-to-one name="Profile" class="SkProfile" />
          </class>
          <class name="SkProfile" table="SkProfiles" schema="{fixture.SchemaName}">
            <id name="ProfileId" column="ProfileId" type="Int32">
              <generator class="foreign"><param name="property">Customer</param></generator>
            </id>
            <property name="Nickname" column="Nickname" type="String" length="50" />
            <one-to-one name="Customer" class="SkCustomer" constrained="true" />
          </class>
        </hibernate-mapping>
        """;

    private const string FromCustomer = "select c.Name as Name, p.Nickname as Nickname from SkCustomer c join c.Profile p";

    private const string FromProfile = "select c.Name as Name, p.Nickname as Nickname from SkProfile p join p.Customer c";

    private ConversionResult Translate(ORMEnum target, string hql)
        => ConversionHandler.Convert(ORMEnum.NHibernate, target,
        [
            new() { Name = "Shop.cs", ContentType = ConversionContentType.CSharp, Content = Classes },
            new() { Name = "Shop.hbm.xml", ContentType = ConversionContentType.XML, Content = Mapping },
            new() { Name = "FindNicknames.hql", ContentType = ConversionContentType.HqlQuery, Content = hql },
        ]);

    [Theory]
    [InlineData(ORMEnum.Dapper)]
    [InlineData(ORMEnum.EFCore)]
    [InlineData(ORMEnum.NHibernate)]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.EclipseLink)]
    [InlineData(ORMEnum.MyBatis)]
    public void AJoinAlongTheSharedKeyIsDerivedFromBothSides(ORMEnum target)
    {
        foreach (var hql in new[] { FromCustomer, FromProfile })
        {
            var result = Translate(target, hql);

            Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
            Assert.Contains(result.Sources, s => s.ContentType.IsQuery());
        }
    }

    /// <summary>Two customers with a profile and one without: the inner join reads the two.</summary>
    [Theory]
    [InlineData(ORMEnum.Dapper)]
    [InlineData(ORMEnum.EFCore)]
    [InlineData(ORMEnum.NHibernate)]
    public void TheRowsAreThoseOfTheKeysJoined(ORMEnum target)
    {
        fixture.SkipIfUnavailable();
        var s = fixture.SchemaName;
        Execute($"""
            IF OBJECT_ID('{s}.SkProfiles') IS NOT NULL DROP TABLE {s}.SkProfiles;
            IF OBJECT_ID('{s}.SkCustomers') IS NOT NULL DROP TABLE {s}.SkCustomers;
            CREATE TABLE {s}.SkCustomers (CustomerId int NOT NULL PRIMARY KEY, Name nvarchar(50) NOT NULL);
            CREATE TABLE {s}.SkProfiles (ProfileId int NOT NULL PRIMARY KEY REFERENCES {s}.SkCustomers (CustomerId), Nickname nvarchar(50) NULL);
            INSERT INTO {s}.SkCustomers VALUES (1, N'Alice'), (2, N'Bob'), (3, N'Cyril');
            INSERT INTO {s}.SkProfiles VALUES (1, N'al'), (3, N'cy');
            """);
        try
        {
            foreach (var hql in new[] { FromCustomer, FromProfile })
            {
                using var prepared = PreparedQuery.Prepare(
                    $"SharedKeyOneToOne{Interlocked.Increment(ref assemblies)}", target, Translate(target, hql), TestDatabase.ConnectionString!);
                var rows = prepared.Run("shared-key-one-to-one", [], ["Name", "Nickname"], projection: true);

                Assert.Equal(["\"Alice\"\t\"al\"", "\"Cyril\"\t\"cy\""], ResultRow.Sorted(rows.Select(row => ResultRow.Render(row, new ResultRow.RenderSettings()))));
            }
        }
        finally
        {
            Execute($"""
                IF OBJECT_ID('{s}.SkProfiles') IS NOT NULL DROP TABLE {s}.SkProfiles;
                IF OBJECT_ID('{s}.SkCustomers') IS NOT NULL DROP TABLE {s}.SkCustomers;
                """);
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
