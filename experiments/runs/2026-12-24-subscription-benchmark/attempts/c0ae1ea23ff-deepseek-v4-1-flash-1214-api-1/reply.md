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

FILE: Message_hasTag_Tag.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class Message_hasTag_Tag
{
    public virtual long MessageId { get; set; }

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

FILE: Message_hasTag_Tag.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
  <class name="Message_hasTag_Tag" table="Message_hasTag_Tag" schema="{{schema}}">
    <composite-id>
      <key-property name="MessageId" column="MessageId" type="Int64" />
      <key-property name="TagId" column="TagId" type="Int64" />
    </composite-id>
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

FILE: Tag.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="256" not-null="true" />
    <property name="Url" column="Url" type="String" length="256" not-null="true" />
    <property name="TypeTagClassId" column="TypeTagClassId" type="Int64" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: LdbcIc6.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIc6Query
{
    private const string Sql = """
        SELECT TOP (10) ot.Name AS OtherTagName, COUNT(DISTINCT m.Id) AS PostCount
        FROM {{schema}}.Message AS m
        JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
        JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
        JOIN {{schema}}.Message_hasTag_Tag AS mo ON mo.MessageId = m.Id
        JOIN {{schema}}.Tag AS ot ON ot.Id = mo.TagId
        WHERE t.Name = :tagName
          AND ot.Id <> t.Id
          AND m.ParentMessageId IS NULL
          AND m.CreatorPersonId <> :personId
          AND (m.CreatorPersonId IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = :personId)
               OR m.CreatorPersonId IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                                        JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                                        WHERE k1.Person1Id = :personId))
        GROUP BY ot.Name
        ORDER BY PostCount DESC, ot.Name ASC
        """;

    public static IQuery LdbcIc6(ISession session, long personId, string tagName)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("OtherTagName", NHibernateUtil.String)
            .AddScalar("PostCount", NHibernateUtil.Int32)
            .SetParameter("personId", personId)
            .SetParameter("tagName", tagName);
    }
}
```

FILE: LdbcIc6.sql | SqlQuery
```sql
SELECT TOP (10) ot.Name AS OtherTagName, COUNT(DISTINCT m.Id) AS PostCount
FROM {{schema}}.Message AS m
JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
JOIN {{schema}}.Message_hasTag_Tag AS mo ON mo.MessageId = m.Id
JOIN {{schema}}.Tag AS ot ON ot.Id = mo.TagId
WHERE t.Name = :tagName
  AND ot.Id <> t.Id
  AND m.ParentMessageId IS NULL
  AND m.CreatorPersonId <> :personId
  AND (m.CreatorPersonId IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = :personId)
       OR m.CreatorPersonId IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                                JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                                WHERE k1.Person1Id = :personId))
GROUP BY ot.Name
ORDER BY PostCount DESC, ot.Name ASC
```

REPORT:
```json
{
  "model": "OpenAI GPT-4.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query parameter personId is declared as long because the compared database columns are BIGINT.",
    "The join-table entities use NHibernate composite-id mappings for their composite primary keys, and foreign-key columns are mapped as scalar properties because the source entity classes expose scalar IDs.",
    "The query is implemented with NHibernate native SQL to preserve the source T-SQL semantics, TOP selection, grouping, ordering, and SQL Server COUNT result type.",
    "NHibernate native-SQL named parameters use the required colon spelling (:personId and :tagName) instead of the source T-SQL @ spelling.",
    "The query file and embedded SQL use AddScalar so OtherTagName is returned as a string and PostCount as a 32-bit integer, matching the source SQL projection."
  ]
}
```