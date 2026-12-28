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
public static IQuery LdbcIc14(ISession session, long person2Id, long person1Id)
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
        .SetParameter("person2Id", person2Id)
        .SetParameter("person1Id", person1Id);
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
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (Message): Table name 'Message' supplied by the database catalog.",
    "Supplied (Message): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Message.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Length 40 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Length 40 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Length 2000 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Length 256 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Length): Database type Integer supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Length): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreatorPersonId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreatorPersonId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationCountryId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationCountryId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ParentMessageId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ParentMessageId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ContainerForumId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ContainerForumId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Length 40 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message): Primary key (Id) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Person): Table name 'Person' supplied by the database catalog.",
    "Supplied (Person): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Length 80 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Length 80 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Length 10 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Birthday): Database type Date supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Birthday): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Length 40 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Length 40 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationCityId): Database type BigInt supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationCityId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person): Primary key (Id) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person_knows_Person): Table name 'Person_knows_Person' supplied by the database catalog.",
    "Supplied (Person_knows_Person): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person_knows_Person.Person1Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person1Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person2Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person2Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person): Primary key (Person1Id, Person2Id) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_CreatorPerson towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_ParentMessage towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_RootPost towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_knows_Person): The catalog states the foreign key FK_Person_knows_Person_Person1 towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_knows_Person): The catalog states the foreign key FK_Person_knows_Person_Person2 towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Supplied (Person_knows_Person): The whole primary key of '{{schema}}.Person_knows_Person' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Incompleteness (query LdbcIc14, unit LdbcIc14.sql, artifact SqlQuery): The literal 'NULL' has no counterpart in the scalar vocabulary; it is carried verbatim.",
    "Incompleteness (query LdbcIc14, unit LdbcIc14.sql, artifact SqlQuery): The literal 'NULL' has no counterpart in the scalar vocabulary; it is carried verbatim.",
    "Incompleteness (query LdbcIc14, unit LdbcIc14.sql, artifact SqlQuery): The literal 'NULL' has no counterpart in the scalar vocabulary; it is carried verbatim.",
    "Incompleteness (query LdbcIc14, unit LdbcIc14.sql, artifact SqlQuery): The literal 'NULL' has no counterpart in the scalar vocabulary; it is carried verbatim.",
    "Incompleteness (query LdbcIc14, unit LdbcIc14.sql, artifact SqlQuery): The literal 'NULL' has no counterpart in the scalar vocabulary; it is carried verbatim.",
    "Fallback (query LdbcIc14, unit LdbcIc14.sql, artifact CSharpQuery): The query reads the intermediate results 'Step', 'T0', 'T1', 'T2', 'T3', 'T4', 'T5', 'P0', 'P1', 'P2', 'P3', 'P4', 'P5' as sources of rows - common table expressions or derived tables - which the query language of NHibernate cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect."
  ]
}
```
