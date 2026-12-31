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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
  <class name="Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" not-null="true" />
    <property name="LocationIp" column="LocationIp" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" length="40" not-null="true" />
    <property name="Content" column="Content" length="2000" />
    <property name="ImageFile" column="ImageFile" length="256" />
    <property name="Length" column="Length" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" />
    <property name="RootPostId" column="RootPostId" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" length="40" />
  </class>
</hibernate-mapping>
```

FILE: Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
  <class name="Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" length="80" not-null="true" />
    <property name="LastName" column="LastName" length="80" not-null="true" />
    <property name="Gender" column="Gender" length="10" not-null="true" />
    <property name="Birthday" column="Birthday" not-null="true" />
    <property name="CreationDate" column="CreationDate" not-null="true" />
    <property name="LocationIp" column="LocationIp" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" length="40" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: Person_knows_Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
  <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id>
      <key-property name="Person1Id" column="Person1Id" not-null="true" />
      <key-property name="Person2Id" column="Person2Id" not-null="true" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: LdbcIs7.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIs7Query
{
    public static IQuery LdbcIs7(ISession session, long messageId)
    {
        const string sql = """
            SELECT c.Id AS CommentId, c.Content AS CommentContent, c.CreationDate AS CommentCreationDate,
                   ra.Id AS ReplyAuthorId, ra.FirstName AS ReplyAuthorFirstName, ra.LastName AS ReplyAuthorLastName,
                   CASE WHEN EXISTS (SELECT k.Person1Id FROM [{{schema}}].[Person_knows_Person] AS k
                                     WHERE k.Person1Id = m.CreatorPersonId AND k.Person2Id = c.CreatorPersonId)
                        THEN 1 ELSE 0 END AS ReplyAuthorKnowsOriginalMessageAuthor
            FROM [{{schema}}].[Message] AS m
            JOIN [{{schema}}].[Message] AS c ON c.ParentMessageId = m.Id
            JOIN [{{schema}}].[Person] AS ra ON ra.Id = c.CreatorPersonId
            WHERE m.Id = :messageId
            ORDER BY c.CreationDate DESC, ra.Id ASC
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("CommentId", NHibernateUtil.Int64)
            .AddScalar("CommentContent", NHibernateUtil.String)
            .AddScalar("CommentCreationDate", NHibernateUtil.DateTime)
            .AddScalar("ReplyAuthorId", NHibernateUtil.Int64)
            .AddScalar("ReplyAuthorFirstName", NHibernateUtil.String)
            .AddScalar("ReplyAuthorLastName", NHibernateUtil.String)
            .AddScalar("ReplyAuthorKnowsOriginalMessageAuthor", NHibernateUtil.Int32)
            .SetInt64("messageId", messageId);
    }
}
```

FILE: LdbcIs7.sql | SqlQuery
```sql
SELECT c.Id AS CommentId, c.Content AS CommentContent, c.CreationDate AS CommentCreationDate,
       ra.Id AS ReplyAuthorId, ra.FirstName AS ReplyAuthorFirstName, ra.LastName AS ReplyAuthorLastName,
       CASE WHEN EXISTS (SELECT k.Person1Id FROM [{{schema}}].[Person_knows_Person] AS k
                         WHERE k.Person1Id = m.CreatorPersonId AND k.Person2Id = c.CreatorPersonId)
            THEN 1 ELSE 0 END AS ReplyAuthorKnowsOriginalMessageAuthor
FROM [{{schema}}].[Message] AS m
JOIN [{{schema}}].[Message] AS c ON c.ParentMessageId = m.Id
JOIN [{{schema}}].[Person] AS ra ON ra.Id = c.CreatorPersonId
WHERE m.Id = :messageId
ORDER BY c.CreationDate DESC, ra.Id ASC
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The messageId parameter is typed as long because Message.Id is BIGINT; callers passing an int can widen implicitly.",
    "Assigned generators are used for single-column identifiers, and Person_knows_Person uses a composite identifier, because all tables already exist and are never modified.",
    "Person.Birthday is mapped without an explicit XML type so NHibernate 5.7.0 infers its DateOnly mapping from the entity property type.",
    "Native SQL with explicit scalar aliases is used for LdbcIs7 to preserve the original SQL Server EXISTS/CASE semantics and projection order exactly."
  ]
}
```