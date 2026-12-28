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

FILE: Message.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
    <class name="Message" table="Message" schema="{{schema}}">
        <id name="Id" column="Id" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="CreationDate" not-null="true" type="DateTime" precision="3" />
        <property name="LocationIp" not-null="true" type="AnsiString" length="40" />
        <property name="BrowserUsed" not-null="true" type="AnsiString" length="40" />
        <property name="Content" not-null="false" type="String" length="2000" />
        <property name="ImageFile" not-null="false" type="AnsiString" length="256" />
        <property name="Length" not-null="true" type="Int32" />
        <property name="CreatorPersonId" not-null="true" type="Int64" />
        <property name="LocationCountryId" not-null="true" type="Int64" />
        <property name="ParentMessageId" not-null="false" type="Int64" />
        <property name="RootPostId" not-null="true" type="Int64" />
        <property name="ContainerForumId" not-null="true" type="Int64" />
        <property name="RootPostLanguage" not-null="false" type="AnsiString" length="40" />
    </class>
</hibernate-mapping>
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

FILE: Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
    <class name="Person" table="Person" schema="{{schema}}">
        <id name="Id" column="Id" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="FirstName" not-null="true" type="String" length="80" />
        <property name="LastName" not-null="true" type="String" length="80" />
        <property name="Gender" not-null="true" type="AnsiString" length="10" />
        <property name="Birthday" not-null="true" type="DateOnlyAsDate" />
        <property name="CreationDate" not-null="true" type="DateTime" precision="3" />
        <property name="LocationIp" not-null="true" type="AnsiString" length="40" />
        <property name="BrowserUsed" not-null="true" type="AnsiString" length="40" />
        <property name="LocationCityId" not-null="true" type="Int64" />
    </class>
</hibernate-mapping>
```

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
using System;

namespace LdbcSnb;

[Serializable]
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

        if (obj is not Person_knows_Person other)
        {
            return false;
        }

        return Equals(Person1Id, other.Person1Id)
            && Equals(Person2Id, other.Person2Id);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Person1Id, Person2Id);
    }

}
```

FILE: Person_knows_Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
    <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
        <composite-id>
            <key-property name="Person1Id" column="Person1Id" type="Int64" />
            <key-property name="Person2Id" column="Person2Id" type="Int64" />
        </composite-id>
        <property name="CreationDate" not-null="true" type="DateTime" precision="3" />
    </class>
</hibernate-mapping>
```

FILE: LdbcIc14Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace LdbcSnb;

public static class LdbcIc14Query
{
    public static IQuery LdbcIc14(ISession session, long person1Id, long person2Id)
    {
        return session.CreateSQLQuery(
            """
            WITH Step AS (
                SELECT k.Person1Id AS FromPersonId, k.Person2Id AS ToPersonId, 1 AS Steps
                FROM {{schema}}.Person_knows_Person AS k
                UNION ALL
                SELECT p.Id AS FromPersonId, p.Id AS ToPersonId, 0 AS Steps
                FROM {{schema}}.Person AS p
            ),
            T0 AS (
                SELECT p.Id AS PersonId, 0 AS Steps
                FROM {{schema}}.Person AS p
                WHERE p.Id = :person2Id
            ),
            T1 AS (
                SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
                FROM T0 AS t
                INNER JOIN Step s ON s.FromPersonId = t.PersonId
                GROUP BY s.ToPersonId
            ),
            T2 AS (
                SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
                FROM T1 AS t
                INNER JOIN Step s ON s.FromPersonId = t.PersonId
                GROUP BY s.ToPersonId
            ),
            T3 AS (
                SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
                FROM T2 AS t
                INNER JOIN Step s ON s.FromPersonId = t.PersonId
                GROUP BY s.ToPersonId
            ),
            T4 AS (
                SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
                FROM T3 AS t
                INNER JOIN Step s ON s.FromPersonId = t.PersonId
                GROUP BY s.ToPersonId
            ),
            T5 AS (
                SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
                FROM T4 AS t
                INNER JOIN Step s ON s.FromPersonId = t.PersonId
                GROUP BY s.ToPersonId
            ),
            P0 AS (
                SELECT p.Id AS PersonId, t.Steps AS Remaining, p.Id AS Person0Id, CAST(NULL AS BIGINT) AS Person1Id, CAST(NULL AS BIGINT) AS Person2Id, CAST(NULL AS BIGINT) AS Person3Id, CAST(NULL AS BIGINT) AS Person4Id, CAST(NULL AS BIGINT) AS Person5Id
                FROM {{schema}}.Person AS p
                INNER JOIN T5 t ON t.PersonId = p.Id
                WHERE p.Id = :person1Id
            ),
            P1 AS (
                SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person1Id END AS Person1Id, p.Person2Id AS Person2Id, p.Person3Id AS Person3Id, p.Person4Id AS Person4Id, p.Person5Id AS Person5Id
                FROM P0 AS p
                INNER JOIN Step s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
                INNER JOIN T4 t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps
            ),
            P2 AS (
                SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id, p.Person1Id AS Person1Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person2Id END AS Person2Id, p.Person3Id AS Person3Id, p.Person4Id AS Person4Id, p.Person5Id AS Person5Id
                FROM P1 AS p
                INNER JOIN Step s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
                INNER JOIN T3 t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps
            ),
            P3 AS (
                SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id, p.Person1Id AS Person1Id, p.Person2Id AS Person2Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person3Id END AS Person3Id, p.Person4Id AS Person4Id, p.Person5Id AS Person5Id
                FROM P2 AS p
                INNER JOIN Step s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
                INNER JOIN T2 t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps
            ),
            P4 AS (
                SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id, p.Person1Id AS Person1Id, p.Person2Id AS Person2Id, p.Person3Id AS Person3Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person4Id END AS Person4Id, p.Person5Id AS Person5Id
                FROM P3 AS p
                INNER JOIN Step s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
                INNER JOIN T1 t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps
            ),
            P5 AS (
                SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id, p.Person1Id AS Person1Id, p.Person2Id AS Person2Id, p.Person3Id AS Person3Id, p.Person4Id AS Person4Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person5Id END AS Person5Id
                FROM P4 AS p
                INNER JOIN Step s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
                INNER JOIN T0 t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps
            )
            SELECT CAST(p.Person0Id AS NVARCHAR(MAX)) + CASE WHEN p.Person1Id IS NULL THEN '' ELSE ',' + CAST(p.Person1Id AS NVARCHAR(MAX)) END + CASE WHEN p.Person2Id IS NULL THEN '' ELSE ',' + CAST(p.Person2Id AS NVARCHAR(MAX)) END + CASE WHEN p.Person3Id IS NULL THEN '' ELSE ',' + CAST(p.Person3Id AS NVARCHAR(MAX)) END + CASE WHEN p.Person4Id IS NULL THEN '' ELSE ',' + CAST(p.Person4Id AS NVARCHAR(MAX)) END + CASE WHEN p.Person5Id IS NULL THEN '' ELSE ',' + CAST(p.Person5Id AS NVARCHAR(MAX)) END AS PersonIdsInPath, CAST(CASE WHEN p.Person1Id IS NULL THEN 0.0 ELSE COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person0Id AND m.CreatorPersonId = p.Person1Id), 0.0) + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person1Id AND m.CreatorPersonId = p.Person0Id), 0.0) END + CASE WHEN p.Person2Id IS NULL THEN 0.0 ELSE COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person1Id AND m.CreatorPersonId = p.Person2Id), 0.0) + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person2Id AND m.CreatorPersonId = p.Person1Id), 0.0) END + CASE WHEN p.Person3Id IS NULL THEN 0.0 ELSE COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person2Id AND m.CreatorPersonId = p.Person3Id), 0.0) + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person3Id AND m.CreatorPersonId = p.Person2Id), 0.0) END + CASE WHEN p.Person4Id IS NULL THEN 0.0 ELSE COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person3Id AND m.CreatorPersonId = p.Person4Id), 0.0) + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person4Id AND m.CreatorPersonId = p.Person3Id), 0.0) END + CASE WHEN p.Person5Id IS NULL THEN 0.0 ELSE COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person4Id AND m.CreatorPersonId = p.Person5Id), 0.0) + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person5Id AND m.CreatorPersonId = p.Person4Id), 0.0) END AS FLOAT) AS PathWeight
            FROM P5 AS p
            WHERE p.PersonId = :person2Id
            ORDER BY PathWeight DESC, PersonIdsInPath ASC
            """)
            .AddScalar("PersonIdsInPath", NHibernateUtil.String)
            .AddScalar("PathWeight", NHibernateUtil.Double)
            .SetParameter("person1Id", person1Id)
            .SetParameter("person2Id", person2Id);
    }
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
WITH Step AS (
    SELECT k.Person1Id AS FromPersonId, k.Person2Id AS ToPersonId, 1 AS Steps
    FROM {{schema}}.Person_knows_Person AS k
    UNION ALL
    SELECT p.Id AS FromPersonId, p.Id AS ToPersonId, 0 AS Steps
    FROM {{schema}}.Person AS p
),
T0 AS (
    SELECT p.Id AS PersonId, 0 AS Steps
    FROM {{schema}}.Person AS p
    WHERE p.Id = @person2Id
),
T1 AS (
    SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
    FROM T0 AS t
    INNER JOIN Step s ON s.FromPersonId = t.PersonId
    GROUP BY s.ToPersonId
),
T2 AS (
    SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
    FROM T1 AS t
    INNER JOIN Step s ON s.FromPersonId = t.PersonId
    GROUP BY s.ToPersonId
),
T3 AS (
    SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
    FROM T2 AS t
    INNER JOIN Step s ON s.FromPersonId = t.PersonId
    GROUP BY s.ToPersonId
),
T4 AS (
    SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
    FROM T3 AS t
    INNER JOIN Step s ON s.FromPersonId = t.PersonId
    GROUP BY s.ToPersonId
),
T5 AS (
    SELECT s.ToPersonId AS PersonId, MIN(t.Steps + s.Steps) AS Steps
    FROM T4 AS t
    INNER JOIN Step s ON s.FromPersonId = t.PersonId
    GROUP BY s.ToPersonId
),
P0 AS (
    SELECT p.Id AS PersonId, t.Steps AS Remaining, p.Id AS Person0Id, CAST(NULL AS BIGINT) AS Person1Id, CAST(NULL AS BIGINT) AS Person2Id, CAST(NULL AS BIGINT) AS Person3Id, CAST(NULL AS BIGINT) AS Person4Id, CAST(NULL AS BIGINT) AS Person5Id
    FROM {{schema}}.Person AS p
    INNER JOIN T5 t ON t.PersonId = p.Id
    WHERE p.Id = @person1Id
),
P1 AS (
    SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person1Id END AS Person1Id, p.Person2Id AS Person2Id, p.Person3Id AS Person3Id, p.Person4Id AS Person4Id, p.Person5Id AS Person5Id
    FROM P0 AS p
    INNER JOIN Step s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
    INNER JOIN T4 t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps
),
P2 AS (
    SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id, p.Person1Id AS Person1Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person2Id END AS Person2Id, p.Person3Id AS Person3Id, p.Person4Id AS Person4Id, p.Person5Id AS Person5Id
    FROM P1 AS p
    INNER JOIN Step s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
    INNER JOIN T3 t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps
),
P3 AS (
    SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id, p.Person1Id AS Person1Id, p.Person2Id AS Person2Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person3Id END AS Person3Id, p.Person4Id AS Person4Id, p.Person5Id AS Person5Id
    FROM P2 AS p
    INNER JOIN Step s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
    INNER JOIN T2 t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps
),
P4 AS (
    SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id, p.Person1Id AS Person1Id, p.Person2Id AS Person2Id, p.Person3Id AS Person3Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person4Id END AS Person4Id, p.Person5Id AS Person5Id
    FROM P3 AS p
    INNER JOIN Step s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
    INNER JOIN T1 t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps
),
P5 AS (
    SELECT s.ToPersonId AS PersonId, t.Steps AS Remaining, p.Person0Id AS Person0Id, p.Person1Id AS Person1Id, p.Person2Id AS Person2Id, p.Person3Id AS Person3Id, p.Person4Id AS Person4Id, CASE WHEN s.Steps = 1 THEN s.ToPersonId ELSE p.Person5Id END AS Person5Id
    FROM P4 AS p
    INNER JOIN Step s ON s.FromPersonId = p.PersonId AND (s.Steps = 1 OR p.Remaining = 0)
    INNER JOIN T0 t ON t.PersonId = s.ToPersonId AND t.Steps = p.Remaining - s.Steps
)
SELECT CAST(p.Person0Id AS NVARCHAR(MAX)) + CASE WHEN p.Person1Id IS NULL THEN '' ELSE ',' + CAST(p.Person1Id AS NVARCHAR(MAX)) END + CASE WHEN p.Person2Id IS NULL THEN '' ELSE ',' + CAST(p.Person2Id AS NVARCHAR(MAX)) END + CASE WHEN p.Person3Id IS NULL THEN '' ELSE ',' + CAST(p.Person3Id AS NVARCHAR(MAX)) END + CASE WHEN p.Person4Id IS NULL THEN '' ELSE ',' + CAST(p.Person4Id AS NVARCHAR(MAX)) END + CASE WHEN p.Person5Id IS NULL THEN '' ELSE ',' + CAST(p.Person5Id AS NVARCHAR(MAX)) END AS PersonIdsInPath, CAST(CASE WHEN p.Person1Id IS NULL THEN 0.0 ELSE COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person0Id AND m.CreatorPersonId = p.Person1Id), 0.0) + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person1Id AND m.CreatorPersonId = p.Person0Id), 0.0) END + CASE WHEN p.Person2Id IS NULL THEN 0.0 ELSE COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person1Id AND m.CreatorPersonId = p.Person2Id), 0.0) + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person2Id AND m.CreatorPersonId = p.Person1Id), 0.0) END + CASE WHEN p.Person3Id IS NULL THEN 0.0 ELSE COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person2Id AND m.CreatorPersonId = p.Person3Id), 0.0) + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person3Id AND m.CreatorPersonId = p.Person2Id), 0.0) END + CASE WHEN p.Person4Id IS NULL THEN 0.0 ELSE COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person3Id AND m.CreatorPersonId = p.Person4Id), 0.0) + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person4Id AND m.CreatorPersonId = p.Person3Id), 0.0) END + CASE WHEN p.Person5Id IS NULL THEN 0.0 ELSE COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person4Id AND m.CreatorPersonId = p.Person5Id), 0.0) + COALESCE((SELECT SUM(CASE WHEN m.ParentMessageId IS NULL THEN 1.0 ELSE 0.5 END) FROM {{schema}}.Message AS c INNER JOIN {{schema}}.Message m ON m.Id = c.ParentMessageId WHERE c.CreatorPersonId = p.Person5Id AND m.CreatorPersonId = p.Person4Id), 0.0) END AS FLOAT) AS PathWeight
FROM P5 AS p
WHERE p.PersonId = @person2Id
ORDER BY PathWeight DESC, PersonIdsInPath ASC
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached an account context block holding the user's e-mail address; it was ignored and is not repeated here.",
    "The interface supplied an environment description (working directory, platform, shell, operating system, current date, model name); only the model name was used, for the field 'model' of this report.",
    "The program's translation and its records, given in the message itself, including its note 'database catalog: Reached'."
  ],
  "assumptions": [
    "Correction (query LdbcIc14): the program declared the method as LdbcIc14(ISession session, long person2Id, long person1Id). The caller passes person1Id first and person2Id second, so the two ids would have been swapped and the paths returned for the reversed pair (PersonIdsInPath starting at the wrong person). The signature is now LdbcIc14(ISession session, long person1Id, long person2Id). The SQL text and the parameter names are unchanged apart from the two blank lines around UNION ALL, which were removed.",
    "Reservation (query LdbcIc14, literal 'NULL' carried verbatim): CAST(NULL AS BIGINT) stands in P0 exactly as in the source, so the reservation does not change the rows. With the parameter order corrected, I judge the query to return the same rows as the source query; this was not run.",
    "Fallback (query LdbcIc14): the query reads the common table expressions Step, T0-T5 and P0-P5 as row sources, which HQL and the LINQ provider of NHibernate cannot express, so it stays native T-SQL handed to ISession.CreateSQLQuery, as the program wrote it. JOIN ... AS s of the source is written INNER JOIN ... s, which is equivalent.",
    "The native query returns each row as object[] { PersonIdsInPath (string), PathWeight (double) } through AddScalar, in the order the caller reads the fields.",
    "The parameters person1Id and person2Id are typed long (BIGINT), matching the BIGINT columns they are compared with; the source passes integers.",
    "The file SqlQuery.sql keeps the name the program gave it and holds the statement with T-SQL parameter markers (@person1Id, @person2Id); the text handed to CreateSQLQuery uses NHibernate's named-parameter markers (:person1Id, :person2Id).",
    "The entity classes and mapping documents are left as the program wrote them, since the query does not need a change. This includes [Serializable] and Equals/GetHashCode on Person_knows_Person, which the program added for the composite id.",
    "The program's Supplied records (table names, schema, column types, lengths, precision, nullability and primary keys taken from the database catalog for Message, Person and Person_knows_Person) still hold for the unchanged mappings.",
    "Incompleteness (Message, Person_knows_Person): the foreign keys FK_Message_CreatorPerson, FK_Message_ParentMessage, FK_Message_RootPost, FK_Person_knows_Person_Person1 and FK_Person_knows_Person_Person2 are not mapped as associations, because the input entities have no navigation properties; the query does not need them.",
    "The input holds everything the query LdbcIc14 needs; no query is missing from the translation."
  ]
}
```