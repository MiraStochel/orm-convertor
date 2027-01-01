FILE: Message.cs | CSharpEntity
```csharp
using System;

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
using System;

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
using System;

namespace LdbcSnb;

public class Person_knows_Person
{
    public virtual long Person1Id { get; set; }

    public virtual long Person2Id { get; set; }

    public virtual DateTime CreationDate { get; set; }
}
```

FILE: LdbcSnb.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">

  <class name="Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" type="DateTime">
      <column name="CreationDate" sql-type="DATETIME2(3)" not-null="true" />
    </property>
    <property name="LocationIp" column="LocationIp" type="String" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="String" length="40" not-null="true" />
    <property name="Content" column="Content" type="String" length="2000" not-null="false" />
    <property name="ImageFile" column="ImageFile" type="String" length="256" not-null="false" />
    <property name="Length" column="Length" type="Int32" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" type="Int64" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" type="Int64" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" type="Int64" not-null="false" />
    <property name="RootPostId" column="RootPostId" type="Int64" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" type="Int64" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" type="String" length="40" not-null="false" />
  </class>

  <class name="Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="String" length="80" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="80" not-null="true" />
    <property name="Gender" column="Gender" type="String" length="10" not-null="true" />
    <property name="Birthday" type="NHibernate.Type.DateOnlyType, NHibernate">
      <column name="Birthday" sql-type="DATE" not-null="true" />
    </property>
    <property name="CreationDate" type="DateTime">
      <column name="CreationDate" sql-type="DATETIME2(3)" not-null="true" />
    </property>
    <property name="LocationIp" column="LocationIp" type="String" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="String" length="40" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" type="Int64" not-null="true" />
  </class>

  <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id>
      <key-property name="Person1Id" column="Person1Id" type="Int64" />
      <key-property name="Person2Id" column="Person2Id" type="Int64" />
    </composite-id>
    <property name="CreationDate" type="DateTime">
      <column name="CreationDate" sql-type="DATETIME2(3)" not-null="true" />
    </property>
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
ORDER BY PathWeight DESC, PersonIdsInPath ASC";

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
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcIc14 is a recursive-style CTE with T-SQL-specific constructs (CAST, COALESCE, correlated subqueries, aggregated MIN across CTE levels) and has no practical HQL or LINQ equivalent, so it is translated as a native SQL query via session.CreateSQLQuery with AddScalar for PersonIdsInPath (string) and PathWeight (double).",
    "NHibernate named parameters in native SQL are written as :person1Id and :person2Id; the T-SQL @ prefix is replaced by the colon form. Parameter names are unchanged.",
    "The SQL text is embedded as a constant in LdbcIc14.cs so that the query file compiles on its own; the LdbcIc14.sql file holds the identical statement and is not loaded at runtime.",
    "The integer parameters person1Id and person2Id are typed as long, matching BIGINT keys, and are bound with SetInt64.",
    "Namespace LdbcSnb is used for entities, mapping and the query class; the query class is named LdbcIc14Query because a member may not carry the name of its enclosing type, and the method is named LdbcIc14 as the query file.",
    "Person_knows_Person is mapped with a composite-id made of its two key properties directly on the entity, with no separate identifier class; no Equals/GetHashCode overrides were added.",
    "Entities map plain columns only; no many-to-one or collection associations are mapped, since the input declares no navigation properties.",
    "DATETIME2(3) and DATE columns are given explicit sql-type values; Birthday (DateOnly) uses the type NHibernate.Type.DateOnlyType from the NHibernate assembly, assumed to exist in NHibernate 5.7.0.",
    "Nullable CLR properties (long?, string?) are mapped with not-null=false; NOT NULL columns with not-null=true.",
    "The mapping root carries namespace=\"LdbcSnb\" and no assembly attribute, as required; all classes are mapped in one file LdbcSnb.hbm.xml.",
    "Entity classes carry the using System; directive so that DateOnly and DateTime resolve without relying on implicit usings.",
    "The input's identifiers are kept as they are (Message, Person, Person_knows_Person and their property names); the placeholder {{schema}} is written in all table annotations and SQL texts."
  ]
}
```