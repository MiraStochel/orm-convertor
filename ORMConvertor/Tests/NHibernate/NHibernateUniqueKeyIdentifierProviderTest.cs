using Microsoft.Data.SqlClient;
using Tests.Database;
using Tests.Verification;

namespace Tests.NHibernate;

/// <summary>
/// What NHibernate 5.7.0 does with an identifier mapped over a unique constraint of a table
/// that has no primary key, measured by running it over SQL Server - temporary tables on the
/// connection of the suite, in the shapes the builder writes (an assigned <c>&lt;id&gt;</c>, a
/// <c>&lt;composite-id&gt;</c> of key properties on a serializable class that overrides
/// <c>Equals</c> and <c>GetHashCode</c>). The fact decision 261 rests on: over columns that
/// admit no NULL, every row comes back as its own entity, by a query over the entity, a lookup
/// by the identifier and a projection alike; over a column that admits NULL, the row whose
/// identifier is NULL - wholly or in one part of a composite one - is handed over as no entity
/// at all, while a projection of the same rows still counts it.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class NHibernateUniqueKeyIdentifierProviderTest(TestSchemaFixture fixture)
{
    private const string Entities = """
        using System;

        namespace UniqueKeyId;

        public class Sole
        {
            public virtual int Code { get; set; }
            public virtual string Name { get; set; }
        }

        [Serializable]
        public class Pair
        {
            public virtual int A { get; set; }
            public virtual int B { get; set; }
            public virtual string Name { get; set; }

            public override bool Equals(object obj) => obj is Pair other && other.A == A && other.B == B;
            public override int GetHashCode() => HashCode.Combine(A, B);
        }

        public class NullableSole
        {
            public virtual int? Code { get; set; }
            public virtual string Name { get; set; }
        }

        [Serializable]
        public class NullablePair
        {
            public virtual int A { get; set; }
            public virtual int? B { get; set; }
            public virtual string Name { get; set; }

            public override bool Equals(object obj) => obj is NullablePair other && other.A == A && other.B == B;
            public override int GetHashCode() => HashCode.Combine(A, B);
        }
        """;

    private const string Mapping = """
        <?xml version="1.0" encoding="utf-8" ?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="UniqueKeyId">
          <class name="Sole" table="#UqSoles">
            <id name="Code" column="Code" type="Int32"><generator class="assigned" /></id>
            <property name="Name" type="String" />
          </class>
          <class name="Pair" table="#UqPairs">
            <composite-id>
              <key-property name="A" column="A" type="Int32" />
              <key-property name="B" column="B" type="Int32" />
            </composite-id>
            <property name="Name" type="String" />
          </class>
          <class name="NullableSole" table="#UqNullableSoles">
            <id name="Code" column="Code" type="Int32"><generator class="assigned" /></id>
            <property name="Name" type="String" />
          </class>
          <class name="NullablePair" table="#UqNullablePairs">
            <composite-id>
              <key-property name="A" column="A" type="Int32" />
              <key-property name="B" column="B" type="Int32" />
            </composite-id>
            <property name="Name" type="String" />
          </class>
        </hibernate-mapping>
        """;

    /// <summary>
    /// No table has a primary key; each has a unique constraint. Over NOT NULL columns in the
    /// first two, over a column that admits NULL in the other two, each of which holds one row
    /// whose constraint columns are NULL (SQL Server lets a unique constraint hold one).
    /// </summary>
    private const string Tables = """
        CREATE TABLE #UqSoles (Code int NOT NULL CONSTRAINT UQ_UqSoles UNIQUE, Name nvarchar(20) NOT NULL);
        INSERT INTO #UqSoles VALUES (1, N'one'), (2, N'two'), (3, N'three');
        CREATE TABLE #UqPairs (A int NOT NULL, B int NOT NULL, Name nvarchar(20) NOT NULL, CONSTRAINT UQ_UqPairs UNIQUE (A, B));
        INSERT INTO #UqPairs VALUES (1, 1, N'one-one'), (1, 2, N'one-two'), (2, 1, N'two-one');
        CREATE TABLE #UqNullableSoles (Code int NULL CONSTRAINT UQ_UqNullableSoles UNIQUE, Name nvarchar(20) NOT NULL);
        INSERT INTO #UqNullableSoles VALUES (1, N'one'), (NULL, N'none');
        CREATE TABLE #UqNullablePairs (A int NOT NULL, B int NULL, Name nvarchar(20) NOT NULL, CONSTRAINT UQ_UqNullablePairs UNIQUE (A, B));
        INSERT INTO #UqNullablePairs VALUES (1, 1, N'one-one'), (1, NULL, N'one-none');
        """;

    private T Use<T>(Func<global::NHibernate.ISession, T> use)
    {
        var compiled = GeneratedEntityCompiler.CompileOrFail("NHibernateUniqueKeyId", [Entities], GeneratedEntityCompiler.NHibernateConsumerReferences);
        T result = default!;

        NHibernateAcceptance.UseSessionFactory(compiled, [Mapping], (factory, _) =>
        {
            using var connection = fixture.OpenConnection();
            using (var create = new SqlCommand(Tables, connection))
            {
                create.ExecuteNonQuery();
            }

            using var session = factory.WithOptions().Connection(connection).OpenSession();
            result = use(session);
        });

        return result;
    }

    /// <summary>The names of the entities a query over the entity hands over, a null entity as null.</summary>
    private static List<string?> Names(global::NHibernate.ISession session, string hql)
        => [.. session.CreateQuery(hql).List().Cast<object?>().Select(row => row is null ? null : (string)((dynamic)row).Name)];

    [Fact]
    public void ASingleColumnIdentifierOverAUniqueNotNullColumnHandsOverEveryRow()
    {
        fixture.SkipIfUnavailable();

        var (all, filtered, loaded, count) = Use(session => (
            Names(session, "from Sole s order by s.Code"),
            Names(session, "from Sole s where s.Code > 1 order by s.Code"),
            (string)((dynamic)session.Get("UniqueKeyId.Sole", 2)).Name,
            session.CreateQuery("select count(s.Name) from Sole s").UniqueResult<long>()));

        Assert.Equal(["one", "two", "three"], all);
        Assert.Equal(["two", "three"], filtered);
        Assert.Equal("two", loaded);
        Assert.Equal(3, count);
    }

    [Fact]
    public void ACompositeIdentifierOverAUniqueNotNullConstraintHandsOverEveryRow()
    {
        fixture.SkipIfUnavailable();

        var (all, filtered, count) = Use(session => (
            Names(session, "from Pair p order by p.A, p.B"),
            Names(session, "from Pair p where p.A = 1 order by p.B"),
            session.CreateQuery("select count(p.Name) from Pair p").UniqueResult<long>()));

        Assert.Equal(["one-one", "one-two", "two-one"], all);
        Assert.Equal(["one-one", "one-two"], filtered);
        Assert.Equal(3, count);
    }

    [Fact]
    public void ARowWhoseSingleColumnIdentifierIsNullIsHandedOverAsNoEntity()
    {
        fixture.SkipIfUnavailable();

        var (all, projected) = Use(session => (
            Names(session, "from NullableSole s order by s.Name"),
            session.CreateQuery("select s.Name from NullableSole s order by s.Name").List<string>().ToList()));

        // The projection reads both rows; the query over the entity hands the row with the
        // NULL identifier over as null in its place.
        Assert.Equal(["none", "one"], projected);
        Assert.Equal([null, "one"], all);
    }

    [Fact]
    public void ARowWithNullInAPartOfACompositeIdentifierIsHandedOverAsNoEntity()
    {
        fixture.SkipIfUnavailable();

        var (all, projected) = Use(session => (
            Names(session, "from NullablePair p order by p.Name"),
            session.CreateQuery("select p.Name from NullablePair p order by p.Name").List<string>().ToList()));

        Assert.Equal(["one-none", "one-one"], projected);
        Assert.Equal([null, "one-one"], all);
    }
}
