using Microsoft.Data.SqlClient;
using Tests.Database;
using Tests.Verification;

namespace Tests.NHibernate;

/// <summary>
/// Which rows HQL of NHibernate 5.7.0 hands over where the mapping or the join says something
/// the query representation does not carry, measured by running the source over SQL Server -
/// temporary tables on the connection of the suite. The facts three refusals and one reading
/// rest on: a <c>where</c> of a class leaves rows out of every query over the entity, a
/// <c>where</c> of a collection out of every join through it, and a <c>&lt;filter&gt;</c> of
/// either does once the session enables it, which no query says (decision 225); a
/// <c>property-ref</c> joins the foreign key onto another column than the key (decision 226);
/// and a join over a collection repeats the root once per element with <c>fetch</c> as
/// without it, so the fetch changes no rows (decision 227); a subclass reads the rows its
/// discriminator names (decision 230), and a projected association is the associated entity
/// through an inner join, row by row.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class NHibernateRowsProviderTest(TestSchemaFixture fixture)
{
    private const string Entities = """
        using System.Collections.Generic;

        namespace HqlRows;

        public class Owner
        {
            public virtual int Id { get; set; }
            public virtual int Code { get; set; }
            public virtual IList<Item> Items { get; set; } = new List<Item>();
            public virtual IList<Item> LiveItems { get; set; } = new List<Item>();
            public virtual IList<Item> TenantItems { get; set; } = new List<Item>();
        }

        public class Item
        {
            public virtual int Id { get; set; }
            public virtual Owner Owner { get; set; }
            public virtual Owner OwnerByCode { get; set; }
        }

        public class LiveItem
        {
            public virtual int Id { get; set; }
        }

        public class TenantItem
        {
            public virtual int Id { get; set; }
        }

        public class Party
        {
            public virtual int Id { get; set; }
        }

        public class Buyer : Party
        {
        }

        public class Note
        {
            public virtual int Id { get; set; }
            public virtual Owner Owner { get; set; }
        }
        """;

    private const string Mapping = """
        <?xml version="1.0" encoding="utf-8" ?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="HqlRows">
          <class name="Owner" table="#HqlRowsOwners">
            <id name="Id" type="Int32"><generator class="assigned" /></id>
            <property name="Code" type="Int32" unique="true" />
            <bag name="Items" inverse="true">
              <key column="OwnerId" />
              <one-to-many class="Item" />
            </bag>
            <bag name="LiveItems" inverse="true" where="Deleted = 0">
              <key column="OwnerId" />
              <one-to-many class="Item" />
            </bag>
            <bag name="TenantItems" inverse="true">
              <key column="OwnerId" />
              <one-to-many class="Item" />
              <filter name="tenant" condition="CompanyId = :company" />
            </bag>
          </class>
          <class name="Item" table="#HqlRowsItems">
            <id name="Id" type="Int32"><generator class="assigned" /></id>
            <many-to-one name="Owner" class="Owner" column="OwnerId" insert="false" update="false" />
            <many-to-one name="OwnerByCode" class="Owner" column="OwnerCode" property-ref="Code" />
          </class>
          <class name="LiveItem" table="#HqlRowsItems" where="Deleted = 0">
            <id name="Id" type="Int32"><generator class="assigned" /></id>
          </class>
          <class name="TenantItem" table="#HqlRowsItems">
            <id name="Id" type="Int32"><generator class="assigned" /></id>
            <filter name="tenant" condition="CompanyId = :company" />
          </class>
          <class name="Party" table="#HqlRowsParties" discriminator-value="P">
            <id name="Id" type="Int32"><generator class="assigned" /></id>
            <discriminator column="Kind" type="String" />
            <subclass name="Buyer" discriminator-value="B" />
          </class>
          <class name="Note" table="#HqlRowsNotes">
            <id name="Id" type="Int32"><generator class="assigned" /></id>
            <many-to-one name="Owner" class="Owner" column="OwnerId" />
          </class>
          <filter-def name="tenant">
            <filter-param name="company" type="Int32" />
          </filter-def>
        </hibernate-mapping>
        """;

    /// <summary>
    /// Owner 1 has the code 2 and owner 2 the code 1. Owner 1 has the items 10 (company 1),
    /// 11 (company 2, deleted) and 12 (company 2), each of which references the code 1 - owner 2.
    /// Parties 1 and 3 are buyers, party 2 is not. Notes 20 and 21 belong to owner 1, note 22
    /// to nobody.
    /// </summary>
    private const string Tables = """
        CREATE TABLE #HqlRowsOwners (Id int PRIMARY KEY, Code int NOT NULL UNIQUE);
        CREATE TABLE #HqlRowsItems (Id int PRIMARY KEY, OwnerId int NOT NULL, OwnerCode int NOT NULL, CompanyId int NOT NULL, Deleted bit NOT NULL);
        INSERT INTO #HqlRowsOwners VALUES (1, 2), (2, 1);
        INSERT INTO #HqlRowsItems VALUES (10, 1, 1, 1, 0), (11, 1, 1, 2, 1), (12, 1, 1, 2, 0);
        CREATE TABLE #HqlRowsParties (Id int PRIMARY KEY, Kind varchar(1) NOT NULL);
        INSERT INTO #HqlRowsParties VALUES (1, 'B'), (2, 'P'), (3, 'B');
        CREATE TABLE #HqlRowsNotes (Id int PRIMARY KEY, OwnerId int NULL);
        INSERT INTO #HqlRowsNotes VALUES (20, 1), (21, 1), (22, NULL);
        """;

    private List<int> Ids(string hql, bool filtered = false)
    {
        var compiled = GeneratedEntityCompiler.CompileOrFail("NHibernateHqlRows", [Entities], GeneratedEntityCompiler.NHibernateConsumerReferences);
        var ids = new List<int>();

        NHibernateAcceptance.UseSessionFactory(compiled, [Mapping], (factory, _) =>
        {
            using var connection = fixture.OpenConnection();
            using (var create = new SqlCommand(Tables, connection))
            {
                create.ExecuteNonQuery();
            }

            using var session = factory.WithOptions().Connection(connection).OpenSession();
            if (filtered)
            {
                session.EnableFilter("tenant").SetParameter("company", 1);
            }

            foreach (var row in session.CreateQuery(hql).List())
            {
                ids.Add(row is int id ? id : (int)((dynamic)row!).Id);
            }
        });

        return ids;
    }

    [Fact]
    public void AWhereOfTheClassLeavesRowsOutOfEveryQuery()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal([10, 11, 12], Ids("select i.Id from Item i order by i.Id"));
        Assert.Equal([10, 12], Ids("select i.Id from LiveItem i order by i.Id"));
        Assert.Equal([10, 12], Ids("select l.Id from Item i inner join LiveItem l with l.Id = i.Id order by l.Id"));
    }

    [Fact]
    public void AWhereOfTheCollectionLeavesRowsOutOfAJoinThroughIt()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal([10, 11, 12], Ids("select i.Id from Owner o join o.Items i order by i.Id"));
        Assert.Equal([10, 12], Ids("select i.Id from Owner o join o.LiveItems i order by i.Id"));
    }

    [Fact]
    public void AFilterRestrictsOnceTheSessionEnablesIt()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal([10, 11, 12], Ids("select i.Id from TenantItem i order by i.Id"));
        Assert.Equal([10], Ids("select i.Id from TenantItem i order by i.Id", filtered: true));
        Assert.Equal([10, 11, 12], Ids("select i.Id from Owner o join o.TenantItems i order by i.Id"));
        Assert.Equal([10], Ids("select i.Id from Owner o join o.TenantItems i order by i.Id", filtered: true));
    }

    [Fact]
    public void APropertyRefJoinsOntoTheReferencedProperty()
    {
        fixture.SkipIfUnavailable();

        // Through the key the items belong to owner 1, through the code they reference to owner 2.
        Assert.Equal([1], Ids("select distinct o.Id from Item i join i.Owner o"));
        Assert.Equal([2], Ids("select distinct o.Id from Item i join i.OwnerByCode o"));
        Assert.Equal([2, 2, 2], Ids("select i.OwnerByCode.Id from Item i"));
    }

    [Fact]
    public void AJoinOfACollectionRepeatsTheRootWithFetchAsWithoutIt()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal([1, 1, 1], Ids("select o from Owner o join o.Items i order by o.Id"));
        Assert.Equal([1, 1, 1], Ids("select o from Owner o join fetch o.Items order by o.Id"));
        Assert.Equal([1, 1, 1, 2], Ids("select o from Owner o left join fetch o.Items order by o.Id"));
    }

    /// <summary>
    /// A query over a subclass reads the rows of the hierarchy's table its discriminator
    /// names, a query over the base class every row (decision 230): read as a flat class, the
    /// subclass would be a table of its own name.
    /// </summary>
    [Fact]
    public void ASubclassReadsTheRowsOfItsDiscriminator()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal([1, 3], Ids("select b.Id from Buyer b order by b.Id"));
        Assert.Equal([1, 2, 3], Ids("select p.Id from Party p order by p.Id"));
    }

    /// <summary>
    /// A path that ends in a single-valued association in the select list is the associated
    /// entity through an inner join, once for each row that has one - row by row, where
    /// Hibernate hands each entity over once (decision 227).
    /// </summary>
    [Fact]
    public void AProjectedAssociationIsTheAssociatedEntityOncePerRowThatHasOne()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal([1, 1], Ids("select n.Owner from Note n"));
        Assert.Equal([20, 21, 22], Ids("select n.Id from Note n order by n.Id"));
    }
}
