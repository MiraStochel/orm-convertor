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

    public virtual DateTime Birthday { get; set; }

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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is Person_knows_Person other
            && Person1Id == other.Person1Id
            && Person2Id == other.Person2Id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Person1Id, Person2Id);
    }
}
```

FILE: Message.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
  <class name="Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" length="40" not-null="true" />
    <property name="Content" column="Content" type="String" length="2000" />
    <property name="ImageFile" column="ImageFile" type="AnsiString" length="256" />
    <property name="Length" column="Length" type="Int32" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" type="Int64" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" type="Int64" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" type="Int64" />
    <property name="RootPostId" column="RootPostId" type="Int64" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" type="Int64" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" type="AnsiString" length="40" />
  </class>
</hibernate-mapping>
```

FILE: Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
  <class name="Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="String" length="80" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="80" not-null="true" />
    <property name="Gender" column="Gender" type="AnsiString" length="10" not-null="true" />
    <property name="Birthday" column="Birthday" type="Date" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" length="40" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" type="Int64" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: Person_knows_Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
  <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id>
      <key-property name="Person1Id" column="Person1Id" type="Int64" />
      <key-property name="Person2Id" column="Person2Id" type="Int64" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: LdbcIc14.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIc14Query
{
    private const string Sql = """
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
        """;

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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A context block supplied by the interface (Claude Code) with the user's e-mail address; not used in the translation",
    "System prompt of the interface: agent identity, a note on time estimates, and environment details (working directory, platform, shell, OS version, file and curl handling notes, model name, current date); used only to name the model in this report"
  ],
  "assumptions": [
    "The query is written as native SQL (CreateSQLQuery) because HQL and NHibernate's LINQ provider have no common table expressions, which the stepwise shortest-path search depends on. The statement is the source SQL with @person1Id and @person2Id respelled as :person1Id and :person2Id.",
    "The two result columns are declared with AddScalar as String and Double, so each row is an object array in the order PersonIdsInPath, PathWeight.",
    "Both parameters are declared as long, because the key columns they are compared with are BIGINT.",
    "Person.Birthday is changed from DateOnly to DateTime, mapped with the NHibernate type Date (time part always midnight), because I was not certain that NHibernate 5.7.0 maps DateOnly without a custom type. The query does not read this property.",
    "Foreign keys stay plain scalar properties as in the input; no associations were added.",
    "Keys use the assigned generator, because the tables have no identity columns. Person_knows_Person is mapped with a composite-id over Person1Id and Person2Id, and its class overrides Equals and GetHashCode as NHibernate requires for composite keys.",
    "VARCHAR columns are mapped as AnsiString and NVARCHAR columns as String.",
    "The static class is named LdbcIc14Query because a C# class cannot contain a method with its own name; the method keeps the query name LdbcIc14.",
    "The replacement for {{schema}} is assumed to be an identifier that is valid without quoting, as the source SQL also writes it unquoted.",
    "The code was neither compiled nor run."
  ]
}
```