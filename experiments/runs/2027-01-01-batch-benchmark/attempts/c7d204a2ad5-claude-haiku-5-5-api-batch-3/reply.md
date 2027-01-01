FILE: Message.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class Message
{
    public virtual long Id { get; set; }

    public virtual DateTime CreationDate { get; set; }

    public virtual string LocationIp { get; set; } = "";

    public virtual string BrowserUsed { get; set; } = "";

    public virtual string? Content { get; set; }

    public virtual string? ImageFile { get; set; }

    public virtual int Length { get; set; }

    public virtual long CreatorPersonId { get; set; }

    public virtual long LocationCountryId { get; set; }

    public virtual long? ParentMessageId { get; set; }

    public virtual long RootPostId { get; set; }

    public virtual long ContainerForumId { get; set; }

    public virtual string? RootPostLanguage { get; set; }
}
```

FILE: Person.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class Person
{
    public virtual long Id { get; set; }

    public virtual string FirstName { get; set; } = "";

    public virtual string LastName { get; set; } = "";

    public virtual string Gender { get; set; } = "";

    public virtual DateOnly Birthday { get; set; }

    public virtual DateTime CreationDate { get; set; }

    public virtual string LocationIp { get; set; } = "";

    public virtual string BrowserUsed { get; set; } = "";

    public virtual long LocationCityId { get; set; }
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

    public override bool Equals(object? obj) =>
        obj is Person_knows_Person other
        && Person1Id == other.Person1Id
        && Person2Id == other.Person2Id;

    public override int GetHashCode() => HashCode.Combine(Person1Id, Person2Id);
}
```

FILE: LdbcSnb.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
  <class name="Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" not-null="true" />
    <property name="LocationIp" column="LocationIp" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" not-null="true" />
    <property name="Content" column="Content" />
    <property name="ImageFile" column="ImageFile" />
    <property name="Length" column="Length" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" />
    <property name="RootPostId" column="RootPostId" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" />
  </class>

  <class name="Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" not-null="true" />
    <property name="LastName" column="LastName" not-null="true" />
    <property name="Gender" column="Gender" not-null="true" />
    <property name="Birthday" column="Birthday" not-null="true" />
    <property name="CreationDate" column="CreationDate" not-null="true" />
    <property name="LocationIp" column="LocationIp" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" not-null="true" />
  </class>

  <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="Person1Id" column="Person1Id" />
      <key-property name="Person2Id" column="Person2Id" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: LdbcIc14.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIc14Query
{
    private const string Sql = @"WITH Step AS (
    SELECT k.Person1Id AS FromPersonId, k.Person2Id AS ToPersonId, 1 AS Steps
    FROM {{schema}}.Person_knows_Person AS k
    UNION ALL
    SELECT p.Id AS FromPersonId, p.Id AS ToPersonId, 0 AS Steps
    FROM {{schema}}.Person AS p),
T0 AS (
    SELECT p.Id AS PersonId, 0 AS Steps
    FROM {{schema}}.Person AS p
    WHERE p.Id = :person2Id),
T1 AS (
    SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
    FROM T0 AS t
    JOIN Step AS s ON s.FromPersonId = t.PersonId
    GROUP BY s.ToPersonId),
T2 AS (
    SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
    FROM T1 AS t
    JOIN Step AS s ON s.FromPersonId = t.PersonId
    GROUP BY s.ToPersonId),
T3 AS (
    SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
    FROM T2 AS t
    JOIN Step AS s ON s.FromPersonId = t.PersonId
    GROUP BY s.ToPersonId),
T4 AS (
    SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
    FROM T3 AS t
    JOIN Step AS s ON s.FromPersonId = t.PersonId
    GROUP BY s.ToPersonId),
T5 AS (
    SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
    FROM T4 AS t
    JOIN Step AS s ON s.FromPersonId = t.PersonId
    GROUP BY s.ToPersonId),
P0 AS (
    SELECT p.Id AS PersonId, t.Steps AS Remaining, p.Id AS Person0Id,
           CAST(NULL AS BIGINT) AS Person1Id, CAST(NULL AS BIGINT) AS Person2Id, CAST(NULL AS BIGINT) AS Person3Id,
           CAST(NULL AS BIGINT) AS Person4Id, CAST(NULL AS BIGINT) AS Person5Id
    FROM {{schema}}.Person AS p
    JOIN T5 AS t ON t.PersonId = p.Id
    WHERE p.Id = :person1Id),
P1 AS (
    SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id,
           CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person1Id END AS Person1Id, p.Person2Id AS Person2Id, p.Person3Id AS Person3Id,
           p.Person4Id AS Person4Id, p.Person5Id AS Person5Id
    FROM P0 AS p
    JOIN Step AS s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
    JOIN T4 AS t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps),
P2 AS (
    SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id,
           p.Person1Id AS Person1Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person2Id END AS Person2Id, p.Person3Id AS Person3Id,
           p.Person4Id AS Person4Id, p.Person5Id AS Person5Id
    FROM P1 AS p
    JOIN Step AS s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
    JOIN T3 AS t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps),
P3 AS (
    SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id,
           p.Person1Id AS Person1Id, p.Person2Id AS Person2Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person3Id END AS Person3Id,
           p.Person4Id AS Person4Id, p.Person5Id AS Person5Id
    FROM P2 AS p
    JOIN Step AS s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
    JOIN T2 AS t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps),
P4 AS (
    SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id,
           p.Person1Id AS Person1Id, p.Person2Id AS Person2Id, p.Person3Id AS Person3Id,
           CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person4Id END AS Person4Id, p.Person5Id AS Person5Id
    FROM P3 AS p
    JOIN Step AS s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
    JOIN T1 AS t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps),
P5 AS (
    SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id,
           p.Person1Id AS Person1Id, p.Person2Id AS Person2Id, p.Person3Id AS Person3Id,
           p.Person4Id AS Person4Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person5Id END AS Person5Id
    FROM P4 AS p
    JOIN Step AS s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
    JOIN T0 AS t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps)
SELECT CAST(p.Person0Id AS NVARCHAR(MAX))
           + CASE WHEN p.Person1Id IS NULL THEN '' ELSE ',' + CAST(p.Person1Id AS NVARCHAR(MAX)) END + CASE WHEN p.Person2Id IS NULL THEN '' ELSE ',' + CAST(p.Person2Id AS NVARCHAR(MAX)) END
           + CASE WHEN p.Person3Id IS NULL THEN '' ELSE ',' + CAST(p.Person3Id AS NVARCHAR(MAX)) END + CASE WHEN p.Person4Id IS NULL THEN '' ELSE ',' + CAST(p.Person4Id AS NVARCHAR(MAX)) END
           + CASE WHEN p.Person5Id IS NULL THEN '' ELSE ',' + CAST(p.Person5Id AS NVARCHAR(MAX)) END AS PersonIdsInPath,
       CAST(CASE WHEN p.Person1Id IS NULL THEN 0.0 ELSE
                COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person0Id AND m.CreatorPersonId = p.Person1Id), 0.0)
              + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person1Id AND m.CreatorPersonId = p.Person0Id), 0.0) END
          + CASE WHEN p.Person2Id IS NULL THEN 0.0 ELSE
                COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person1Id AND m.CreatorPersonId = p.Person2Id), 0.0)
              + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person2Id AND m.CreatorPersonId = p.Person1Id), 0.0) END
          + CASE WHEN p.Person3Id IS NULL THEN 0.0 ELSE
                COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person2Id AND m.CreatorPersonId = p.Person3Id), 0.0)
              + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person3Id AND m.CreatorPersonId = p.Person2Id), 0.0) END
          + CASE WHEN p.Person4Id IS NULL THEN 0.0 ELSE
                COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person3Id AND m.CreatorPersonId = p.Person4Id), 0.0)
              + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person4Id AND m.CreatorPersonId = p.Person3Id), 0.0) END
          + CASE WHEN p.Person5Id IS NULL THEN 0.0 ELSE
                COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person4Id AND m.CreatorPersonId = p.Person5Id), 0.0)
              + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person5Id AND m.CreatorPersonId = p.Person4Id), 0.0) END AS FLOAT) AS PathWeight
FROM P5 AS p
WHERE p.PersonId = :person2Id
ORDER BY PathWeight DESC, PersonIdsInPath ASC
";

    public static IQuery LdbcIc14(ISession session, long person1Id, long person2Id)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("PersonIdsInPath", NHibernateUtil.String)
            .AddScalar("PathWeight", NHibernateUtil.Double)
            .SetInt64("person1Id", person1Id)
            .SetInt64("person2Id", person2Id);
    }
}
```

FILE: LdbcIc14.sql | SqlQuery
```sql
WITH Step AS (
    SELECT k.Person1Id AS FromPersonId, k.Person2Id AS ToPersonId, 1 AS Steps
    FROM {{schema}}.Person_knows_Person AS k
    UNION ALL
    SELECT p.Id AS FromPersonId, p.Id AS ToPersonId, 0 AS Steps
    FROM {{schema}}.Person AS p),
T0 AS (
    SELECT p.Id AS PersonId, 0 AS Steps
    FROM {{schema}}.Person AS p
    WHERE p.Id = :person2Id),
T1 AS (
    SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
    FROM T0 AS t
    JOIN Step AS s ON s.FromPersonId = t.PersonId
    GROUP BY s.ToPersonId),
T2 AS (
    SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
    FROM T1 AS t
    JOIN Step AS s ON s.FromPersonId = t.PersonId
    GROUP BY s.ToPersonId),
T3 AS (
    SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
    FROM T2 AS t
    JOIN Step AS s ON s.FromPersonId = t.PersonId
    GROUP BY s.ToPersonId),
T4 AS (
    SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
    FROM T3 AS t
    JOIN Step AS s ON s.FromPersonId = t.PersonId
    GROUP BY s.ToPersonId),
T5 AS (
    SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
    FROM T4 AS t
    JOIN Step AS s ON s.FromPersonId = t.PersonId
    GROUP BY s.ToPersonId),
P0 AS (
    SELECT p.Id AS PersonId, t.Steps AS Remaining, p.Id AS Person0Id,
           CAST(NULL AS BIGINT) AS Person1Id, CAST(NULL AS BIGINT) AS Person2Id, CAST(NULL AS BIGINT) AS Person3Id,
           CAST(NULL AS BIGINT) AS Person4Id, CAST(NULL AS BIGINT) AS Person5Id
    FROM {{schema}}.Person AS p
    JOIN T5 AS t ON t.PersonId = p.Id
    WHERE p.Id = :person1Id),
P1 AS (
    SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id,
           CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person1Id END AS Person1Id, p.Person2Id AS Person2Id, p.Person3Id AS Person3Id,
           p.Person4Id AS Person4Id, p.Person5Id AS Person5Id
    FROM P0 AS p
    JOIN Step AS s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
    JOIN T4 AS t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps),
P2 AS (
    SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id,
           p.Person1Id AS Person1Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person2Id END AS Person2Id, p.Person3Id AS Person3Id,
           p.Person4Id AS Person4Id, p.Person5Id AS Person5Id
    FROM P1 AS p
    JOIN Step AS s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
    JOIN T3 AS t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps),
P3 AS (
    SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id,
           p.Person1Id AS Person1Id, p.Person2Id AS Person2Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person3Id END AS Person3Id,
           p.Person4Id AS Person4Id, p.Person5Id AS Person5Id
    FROM P2 AS p
    JOIN Step AS s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
    JOIN T2 AS t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps),
P4 AS (
    SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id,
           p.Person1Id AS Person1Id, p.Person2Id AS Person2Id, p.Person3Id AS Person3Id,
           CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person4Id END AS Person4Id, p.Person5Id AS Person5Id
    FROM P3 AS p
    JOIN Step AS s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
    JOIN T1 AS t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps),
P5 AS (
    SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id,
           p.Person1Id AS Person1Id, p.Person2Id AS Person2Id, p.Person3Id AS Person3Id,
           p.Person4Id AS Person4Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person5Id END AS Person5Id
    FROM P4 AS p
    JOIN Step AS s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
    JOIN T0 AS t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps)
SELECT CAST(p.Person0Id AS NVARCHAR(MAX))
           + CASE WHEN p.Person1Id IS NULL THEN '' ELSE ',' + CAST(p.Person1Id AS NVARCHAR(MAX)) END + CASE WHEN p.Person2Id IS NULL THEN '' ELSE ',' + CAST(p.Person2Id AS NVARCHAR(MAX)) END
           + CASE WHEN p.Person3Id IS NULL THEN '' ELSE ',' + CAST(p.Person3Id AS NVARCHAR(MAX)) END + CASE WHEN p.Person4Id IS NULL THEN '' ELSE ',' + CAST(p.Person4Id AS NVARCHAR(MAX)) END
           + CASE WHEN p.Person5Id IS NULL THEN '' ELSE ',' + CAST(p.Person5Id AS NVARCHAR(MAX)) END AS PersonIdsInPath,
       CAST(CASE WHEN p.Person1Id IS NULL THEN 0.0 ELSE
                COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person0Id AND m.CreatorPersonId = p.Person1Id), 0.0)
              + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person1Id AND m.CreatorPersonId = p.Person0Id), 0.0) END
          + CASE WHEN p.Person2Id IS NULL THEN 0.0 ELSE
                COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person1Id AND m.CreatorPersonId = p.Person2Id), 0.0)
              + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person2Id AND m.CreatorPersonId = p.Person1Id), 0.0) END
          + CASE WHEN p.Person3Id IS NULL THEN 0.0 ELSE
                COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person2Id AND m.CreatorPersonId = p.Person3Id), 0.0)
              + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person3Id AND m.CreatorPersonId = p.Person2Id), 0.0) END
          + CASE WHEN p.Person4Id IS NULL THEN 0.0 ELSE
                COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person3Id AND m.CreatorPersonId = p.Person4Id), 0.0)
              + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person4Id AND m.CreatorPersonId = p.Person3Id), 0.0) END
          + CASE WHEN p.Person5Id IS NULL THEN 0.0 ELSE
                COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person4Id AND m.CreatorPersonId = p.Person5Id), 0.0)
              + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c JOIN {{schema}}.Message AS m ON m.Id = c.ParentMessageId
                          WHERE c.CreatorPersonId = p.Person5Id AND m.CreatorPersonId = p.Person4Id), 0.0) END AS FLOAT) AS PathWeight
FROM P5 AS p
WHERE p.PersonId = :person2Id
ORDER BY PathWeight DESC, PersonIdsInPath ASC
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcIc14 is translated as native SQL through session.CreateSQLQuery, because its recursive-style CTE chain cannot be expressed in HQL or the LINQ provider. Its rows are read with AddScalar: PersonIdsInPath as NHibernateUtil.String (NVARCHAR(MAX)) and PathWeight as NHibernateUtil.Double (FLOAT).",
    "The SQL parameters are written as :person1Id and :person2Id, because NHibernate recognises the colon prefix in native SQL and not @. The parameter names are unchanged. The SQL text is kept in a verbatim C# constant and also given as LdbcIc14.sql with the same content; the SQL contains no double quotes, so the verbatim string needs no escaping.",
    "The two integer arguments are typed long and bound with SetInt64, matching the BIGINT columns. A caller passing an int converts implicitly.",
    "The C# class holding the query method is named LdbcIc14Query, because C# does not allow a method to have the same name as its enclosing type. The method itself is LdbcIc14, as the source name requires.",
    "The entity namespace LdbcSnb is taken from the input. The query file and the entity files use file-scoped namespaces.",
    "Person_knows_Person has a composite key of Person1Id and Person2Id, mapped with composite-id mapped=\"true\". The entity therefore overrides Equals and GetHashCode over the two key properties. The input has no navigation properties, so no many-to-one or associations are added; the foreign keys of the database are not mapped.",
    "Birthday (DateOnly) and the DateTime properties have no type attribute and are mapped by NHibernate's reflection-based type inference. I assume NHibernate 5.7 infers DateOnly (added in NHibernate 5.3) to DATE without an explicit type name.",
    "Identifiers are mapped with the assigned generator, because the tables have no identity columns and the source performs no inserts.",
    "Columns marked NOT NULL in the database have not-null=\"true\" in the mapping; nullable columns do not. Lengths and SQL types are not declared, since the caller creates no schema and the mapping is used for reads.",
    "The root element has no assembly attribute, as the rules require. The schema {{schema}} is written on every class element and the class names are resolved through the namespace attribute.",
    "Column names in the mapping are the names of the database columns, which equal the property names in the input. No reserved-word quoting is added, since hbm2ddl.keywords is none and none of the names is a T-SQL reserved word.",
    "Entity property initialisers from the input (for example = \"\") are kept; all mapped properties are declared virtual, as the rules require, with nullable reference annotations kept as in the input."
  ]
}
```