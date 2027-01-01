FILE: Person_hasInterest_Tag.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class Person_hasInterest_Tag
{
    public virtual long PersonId { get; set; }

    public virtual long TagId { get; set; }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Person_hasInterest_Tag" table="Person_hasInterest_Tag" schema="{{schema}}">
    <composite-id>
      <key-property name="PersonId" column="PersonId" type="Int64" />
      <key-property name="TagId" column="TagId" type="Int64" />
    </composite-id>
  </class>

  <class name="LdbcSnb.Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id>
      <key-property name="Person1Id" column="Person1Id" type="Int64" />
      <key-property name="Person2Id" column="Person2Id" type="Int64" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
  </class>

  <class name="LdbcSnb.Tag" table="Tag" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="256" not-null="true" />
    <property name="Url" column="Url" type="String" length="256" not-null="true" />
    <property name="TypeTagClassId" column="TypeTagClassId" type="Int64" not-null="true" />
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
            .SetParameter("tag", tag, NHibernateUtil.String);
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
  "model": "Claude (Anthropic), exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcBi18 is translated as native SQL (session.CreateSQLQuery), not HQL or LINQ, because it uses TOP, COUNT(DISTINCT), a NOT EXISTS subquery and a self-join over three tables with composite keys, and its ORDER BY refers to a select alias. The SQL text is kept as in the input, with @tag written as the NHibernate named parameter :tag.",
    "The query class is named LdbcBi18Query because a static class cannot have a member with the same name as itself; the method is LdbcBi18 as the query name requires. The caller must call LdbcSnb.LdbcBi18Query.LdbcBi18.",
    "The SQL text is embedded as a constant in the C# file and also given as the SqlQuery file LdbcBi18.sql; both carry identical text.",
    "AddScalar gives the types of the three result columns: Person1Id and Person2Id as Int64, MutualFriendCount as Int32 (COUNT returns int). Each row is an object[] in the order Person1Id, Person2Id, MutualFriendCount.",
    "The entity classes are not used by the query; they are mapped so that the session factory builds and so that the mapping matches the tables.",
    "Person_hasInterest_Tag and Person_knows_Person use composite-id without a separate key class, so the entity class itself is the identifier component (mapped=false). No Equals/GetHashCode overrides were added because the entity classes must carry no extra members beyond the mapped properties and the queries return scalars only.",
    "Tag uses the assigned generator, since the input has no identity definition and the table has no identity column.",
    "The foreign key FK_Person_hasInterest_Tag_Tag is not mapped as a many-to-one association, because the input entity has only the TagId property and the query does not use associations.",
    "CreationDate is mapped with type DateTime, which reads the DATETIME2(3) column as a .NET DateTime.",
    "String properties are mapped with type String and length 256, matching NVARCHAR(256); the mapping document has no assembly attribute on its root element.",
    "The mapping of all three entities is in one document, LdbcSnb.hbm.xml, with schema=\"{{schema}}\" on every class.",
    "The namespace LdbcSnb is kept from the input; the entity and query files use file-scoped namespaces.",
    "The query file has no entity-namespace dependency beyond using NHibernate; the caller's implicit usings are not relied on for any other name."
  ]
}
```