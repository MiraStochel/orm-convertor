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
}
```

FILE: Message.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb" auto-import="true">
  <class name="Message" table="Message" schema="{{schema}}">
    <id name="Id" type="Int64">
      <column name="Id" />
      <generator class="assigned" />
    </id>
    <property name="CreationDate" type="DateTime" not-null="true">
      <column name="CreationDate" />
    </property>
    <property name="LocationIp" type="AnsiString" length="40" not-null="true">
      <column name="LocationIp" />
    </property>
    <property name="BrowserUsed" type="AnsiString" length="40" not-null="true">
      <column name="BrowserUsed" />
    </property>
    <property name="Content" type="String" length="2000">
      <column name="Content" />
    </property>
    <property name="ImageFile" type="AnsiString" length="256">
      <column name="ImageFile" />
    </property>
    <property name="Length" type="Int32" not-null="true">
      <column name="Length" />
    </property>
    <property name="CreatorPersonId" type="Int64" not-null="true">
      <column name="CreatorPersonId" />
    </property>
    <property name="LocationCountryId" type="Int64" not-null="true">
      <column name="LocationCountryId" />
    </property>
    <property name="ParentMessageId" type="Int64">
      <column name="ParentMessageId" />
    </property>
    <property name="RootPostId" type="Int64" not-null="true">
      <column name="RootPostId" />
    </property>
    <property name="ContainerForumId" type="Int64" not-null="true">
      <column name="ContainerForumId" />
    </property>
    <property name="RootPostLanguage" type="AnsiString" length="40">
      <column name="RootPostLanguage" />
    </property>
  </class>
</hibernate-mapping>
```

FILE: Person.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb" auto-import="true">
  <class name="Person" table="Person" schema="{{schema}}">
    <id name="Id" type="Int64">
      <column name="Id" />
      <generator class="assigned" />
    </id>
    <property name="FirstName" type="String" length="80" not-null="true">
      <column name="FirstName" />
    </property>
    <property name="LastName" type="String" length="80" not-null="true">
      <column name="LastName" />
    </property>
    <property name="Gender" type="AnsiString" length="10" not-null="true">
      <column name="Gender" />
    </property>
    <property name="Birthday" type="Date" not-null="true">
      <column name="Birthday" />
    </property>
    <property name="CreationDate" type="DateTime" not-null="true">
      <column name="CreationDate" />
    </property>
    <property name="LocationIp" type="AnsiString" length="40" not-null="true">
      <column name="LocationIp" />
    </property>
    <property name="BrowserUsed" type="AnsiString" length="40" not-null="true">
      <column name="BrowserUsed" />
    </property>
    <property name="LocationCityId" type="Int64" not-null="true">
      <column name="LocationCityId" />
    </property>
  </class>
</hibernate-mapping>
```

FILE: Person_knows_Person.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb" auto-import="true">
  <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <id name="Person1Id" type="Int64">
      <column name="Person1Id" />
      <generator class="assigned" />
    </id>
    <property name="Person2Id" type="Int64" not-null="true">
      <column name="Person2Id" />
    </property>
    <property name="CreationDate" type="DateTime" not-null="true">
      <column name="CreationDate" />
    </property>
  </class>
</hibernate-mapping>
```

FILE: LdbcIc14.cs | CSharpQuery

```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIc14Queries
{
    private const string LdbcIc14Sql = @"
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
ORDER BY PathWeight DESC, PersonIdsInPath ASC";

    public static IQuery LdbcIc14(ISession session, int person1Id, int person2Id)
    {
        return session.CreateSQLQuery(LdbcIc14Sql)
            .SetParameter("person1Id", person1Id)
            .SetParameter("person2Id", person2Id);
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
  "model": "Claude Opus 4.1 (claude-opus-4-1)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcIc14 is a T-SQL query built on CTEs, an unrolled six-level breadth-first search, MIN/GROUP BY aggregation, string concatenation and ten correlated sub-queries over Message. HQL and the NHibernate LINQ provider cannot express it (no CTEs, no derived tables in the FROM clause), so it was translated as native SQL through ISession.CreateSQLQuery, with the statement also given as a SqlQuery file.",
    "The input's T-SQL parameter markers @person1Id and @person2Id were rewritten to NHibernate's named-parameter form :person1Id and :person2Id, and the values are bound with SetParameter under the unchanged names person1Id and person2Id. NHibernate's native-SQL parameter parser is assumed to recognise the ':' marker and to rewrite it to the driver's positional placeholder.",
    "Because only C# files are compiled, the SQL statement is duplicated as a verbatim string constant inside LdbcIc14.cs; LdbcIc14.sql carries the same statement. {{schema}} is written literally in both and is replaced with the real schema before compilation, as required.",
    "The result of the query is the plain NHibernate object[] per row (no AddScalar/AddEntity mapping), so each row holds PersonIdsInPath at index 0 and PathWeight at index 1, in the order of the SELECT list; SQL float comes back as System.Double.",
    "Person_knows_Person has a composite primary key (Person1Id, Person2Id). A composite identifier needs a separate key class (or a self-referencing key mapping) and no such class exists in the input, so Person1Id is mapped as the single identifier property and Person2Id as an ordinary property. All three columns of the table are still mapped; no query in the translation loads this entity, so the query results are unaffected.",
    "All three entities use the 'assigned' identifier generator: none of the three tables has an IDENTITY or sequence column, and the workload only reads.",
    "Person.Birthday is System.DateOnly, which NHibernate 5.7 has no built-in basic type for; the property is mapped explicitly with type=\"Date\" (a DATE column) so that the mapping binds without type inference. No query materialises Person entities.",
    "Column types were chosen from the DDL: AnsiString for VARCHAR columns, String for NVARCHAR columns, Int32/Int64/DateTime/Date for the rest; lengths and not-null flags mirror the DDL. No SQL types, defaults, or schema objects are created or altered.",
    "Following the instruction, the hibernate-mapping root carries no assembly attribute; namespace=\"LdbcSnb\" is set on each root and the class names are unqualified, so the caller's build supplies the assembly.",
    "The query helper class was named LdbcIc14Queries (the input names no query class); its single method keeps the query name LdbcIc14 and the parameter names person1Id and person2Id, taking the ISession first.",
    "No tool, web access, repository, file or extra context was used; everything above comes from this message alone."
  ]
}
```