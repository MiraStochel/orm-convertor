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
  <class name="LdbcSnb.Tag" table="Tag" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="256" not-null="true" />
    <property name="Url" column="Url" type="String" length="256" not-null="true" />
    <property name="TypeTagClassId" column="TypeTagClassId" type="Int64" not-null="true" />
  </class>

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
</hibernate-mapping>
```

FILE: LdbcBi18.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcBi18Query
{
    public static IQuery LdbcBi18(ISession session, string tag)
    {
        const string sql = """
            SELECT TOP (20)
                k1.Person1Id AS Person1Id,
                k2.Person2Id AS Person2Id,
                COUNT(DISTINCT k1.Person2Id) AS MutualFriendCount
            FROM [{{schema}}].[Tag] AS t
            JOIN [{{schema}}].[Person_hasInterest_Tag] AS i1
                ON i1.TagId = t.Id
            JOIN [{{schema}}].[Person_knows_Person] AS k1
                ON k1.Person1Id = i1.PersonId
            JOIN [{{schema}}].[Person_knows_Person] AS k2
                ON k2.Person1Id = k1.Person2Id
            JOIN [{{schema}}].[Person_hasInterest_Tag] AS i2
                ON i2.PersonId = k2.Person2Id
               AND i2.TagId = t.Id
            WHERE t.Name = :tag
              AND k2.Person2Id <> k1.Person1Id
              AND NOT EXISTS (
                  SELECT k3.Person2Id
                  FROM [{{schema}}].[Person_knows_Person] AS k3
                  WHERE k3.Person1Id = k1.Person1Id
                    AND k3.Person2Id = k2.Person2Id
              )
            GROUP BY k1.Person1Id, k2.Person2Id
            ORDER BY MutualFriendCount DESC,
                     k1.Person1Id ASC,
                     k2.Person2Id ASC
            """;

        return session.CreateSQLQuery(sql).SetParameter("tag", tag);
    }
}
```

FILE: LdbcBi18.sql | SqlQuery
```sql
SELECT TOP (20)
    k1.Person1Id AS Person1Id,
    k2.Person2Id AS Person2Id,
    COUNT(DISTINCT k1.Person2Id) AS MutualFriendCount
FROM [{{schema}}].[Tag] AS t
JOIN [{{schema}}].[Person_hasInterest_Tag] AS i1
    ON i1.TagId = t.Id
JOIN [{{schema}}].[Person_knows_Person] AS k1
    ON k1.Person1Id = i1.PersonId
JOIN [{{schema}}].[Person_knows_Person] AS k2
    ON k2.Person1Id = k1.Person2Id
JOIN [{{schema}}].[Person_hasInterest_Tag] AS i2
    ON i2.PersonId = k2.Person2Id
   AND i2.TagId = t.Id
WHERE t.Name = :tag
  AND k2.Person2Id <> k1.Person1Id
  AND NOT EXISTS (
      SELECT k3.Person2Id
      FROM [{{schema}}].[Person_knows_Person] AS k3
      WHERE k3.Person1Id = k1.Person1Id
        AND k3.Person2Id = k2.Person2Id
  )
GROUP BY k1.Person1Id, k2.Person2Id
ORDER BY MutualFriendCount DESC,
         k1.Person1Id ASC,
         k2.Person2Id ASC
```

REPORT:
```json
{
  "model": "OpenAI GPT-5 (exact version not disclosed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace LdbcSnb is retained for entities and query code.",
    "Native NHibernate SQL is used so that TOP, COUNT, grouping, ordering, and SQL Server result types remain identical to the source T-SQL; :tag is NHibernate's native-query named parameter placeholder while the public method parameter remains tag.",
    "Person_hasInterest_Tag and Person_knows_Person use their declared composite primary keys as NHibernate composite identifiers.",
    "Tag uses the assigned identifier generator because Id is not an identity column.",
    "The {{schema}} token is left verbatim in every mapping and SQL table reference for the caller's replacement.",
    "Without an explicit result transformer, the native SQL projection is returned as object arrays in select-list order, matching Person1Id, Person2Id, MutualFriendCount.",
    "No navigation associations are mapped because the input entities contain only scalar properties and the query accesses the key columns directly."
  ]
}
```