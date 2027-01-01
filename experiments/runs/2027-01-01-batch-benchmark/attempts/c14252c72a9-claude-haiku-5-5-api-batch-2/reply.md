FILE: Person_hasInterest_Tag.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class Person_hasInterest_Tag
{
    public virtual long PersonId { get; set; }

    public virtual long TagId { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is Person_hasInterest_Tag other
            && PersonId == other.PersonId
            && TagId == other.TagId;
    }

    public override int GetHashCode() => HashCode.Combine(PersonId, TagId);
}
```

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class Person_knows_Person
{
    public virtual long Person1Id { get; set; }

    public virtual long Person2Id { get; set; }

    public virtual DateTime CreationDate { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is Person_knows_Person other
            && Person1Id == other.Person1Id
            && Person2Id == other.Person2Id;
    }

    public override int GetHashCode() => HashCode.Combine(Person1Id, Person2Id);
}
```

FILE: Tag.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class Tag
{
    public virtual long Id { get; set; }

    public virtual string Name { get; set; } = "";

    public virtual string Url { get; set; } = "";

    public virtual long TypeTagClassId { get; set; }
}
```

FILE: LdbcSnb.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">

  <class name="Person_hasInterest_Tag" table="Person_hasInterest_Tag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PersonId" column="PersonId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
  </class>

  <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="Person1Id" column="Person1Id" />
      <key-property name="Person2Id" column="Person2Id" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" not-null="true" />
  </class>

  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="256" not-null="true" />
    <property name="Url" column="Url" length="256" not-null="true" />
    <property name="TypeTagClassId" column="TypeTagClassId" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: LdbcBi18.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcBi18Query
{
    private const string Sql = """
        SELECT TOP (20) k1.Person1Id AS Person1Id, k2.Person2Id AS Person2Id, COUNT(DISTINCT k1.Person2Id) AS MutualFriendCount
        FROM {{schema}}.Tag AS t
        JOIN {{schema}}.Person_hasInterest_Tag AS i1 ON i1.TagId = t.Id
        JOIN {{schema}}.Person_knows_Person AS k1 ON k1.Person1Id = i1.PersonId
        JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
        JOIN {{schema}}.Person_hasInterest_Tag AS i2 ON i2.PersonId = k2.Person2Id AND i2.TagId = t.Id
        WHERE t.Name = :tag
          AND k2.Person2Id <> k1.Person1Id
          AND NOT EXISTS (
              SELECT k3.Person2Id FROM {{schema}}.Person_knows_Person AS k3
              WHERE k3.Person1Id = k1.Person1Id AND k3.Person2Id = k2.Person2Id)
        GROUP BY k1.Person1Id, k2.Person2Id
        ORDER BY MutualFriendCount DESC, k1.Person1Id ASC, k2.Person2Id ASC
        """;

    public static IQuery LdbcBi18(ISession session, string tag)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("Person1Id", NHibernateUtil.Int64)
            .AddScalar("Person2Id", NHibernateUtil.Int64)
            .AddScalar("MutualFriendCount", NHibernateUtil.Int32)
            .SetString("tag", tag);
    }
}
```

FILE: LdbcBi18.sql | SqlQuery
```sql
SELECT TOP (20) k1.Person1Id AS Person1Id, k2.Person2Id AS Person2Id, COUNT(DISTINCT k1.Person2Id) AS MutualFriendCount
FROM {{schema}}.Tag AS t
JOIN {{schema}}.Person_hasInterest_Tag AS i1 ON i1.TagId = t.Id
JOIN {{schema}}.Person_knows_Person AS k1 ON k1.Person1Id = i1.PersonId
JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
JOIN {{schema}}.Person_hasInterest_Tag AS i2 ON i2.PersonId = k2.Person2Id AND i2.TagId = t.Id
WHERE t.Name = :tag
  AND k2.Person2Id <> k1.Person1Id
  AND NOT EXISTS (
      SELECT k3.Person2Id FROM {{schema}}.Person_knows_Person AS k3
      WHERE k3.Person1Id = k1.Person1Id AND k3.Person2Id = k2.Person2Id)
GROUP BY k1.Person1Id, k2.Person2Id
ORDER BY MutualFriendCount DESC, k1.Person1Id ASC, k2.Person2Id ASC
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcBi18 is a native SQL query, so it is translated as session.CreateSQLQuery with the original T-SQL text, not as HQL or LINQ. This keeps TOP (20), COUNT(DISTINCT) and the correlated NOT EXISTS exactly as in the source.",
    "The named parameter is written as :tag instead of @tag, because NHibernate's native SQL parser recognises the colon form. The SQL text is otherwise unchanged. The same SQL is embedded as a constant in the C# file, so the .sql file is a copy for reference.",
    "The projection uses AddScalar: Person1Id and Person2Id as Int64 (BIGINT), MutualFriendCount as Int32 (COUNT returns int in SQL Server). Each row comes back as object[] in the order Person1Id, Person2Id, MutualFriendCount.",
    "The tag parameter is bound with SetString, so it is sent as nvarchar and compared with the column's BIN2 collation as in the Dapper original.",
    "The query class is named LdbcBi18Query, because a static class cannot have a member with the same name as itself (CS0542). The method keeps the name LdbcBi18, and the file is LdbcBi18.cs.",
    "Person_hasInterest_Tag and Person_knows_Person have composite primary keys. They are mapped with composite-id mapped=\"true\", so the entity class itself carries the key properties. Equals and GetHashCode are overridden on the key properties, as NHibernate needs for an entity used as its own identifier.",
    "Navigation properties are not added. The TagId, PersonId, Person1Id and Person2Id columns stay plain scalar properties, as in the input. The foreign key FK_Person_hasInterest_Tag_Tag is not mapped as a many-to-one.",
    "CreationDate (DATETIME2(3)) is mapped with the default NHibernate DateTime type, without sql-type or a custom type. The queries in scope never write it, so the read is the only concern.",
    "The Tag.Name and Tag.Url string properties are mapped with length 256 and not-null. Tag.Id uses the assigned generator, since the input sets ids itself and there is no generator in the source.",
    "The root element has no assembly attribute, as the task requires. Every class element carries schema=\"{{schema}}\", and the SQL text carries {{schema}} as well.",
    "The entity files and the query file use no using directives beyond the implicit ones the caller supplies (System, System.Collections.Generic, System.Linq), except the query file, which needs using NHibernate;."
  ]
}
```