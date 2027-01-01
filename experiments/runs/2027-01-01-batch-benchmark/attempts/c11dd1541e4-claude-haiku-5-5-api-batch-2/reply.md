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

    public override bool Equals(object? obj)
    {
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
    <composite-id mapped="true">
      <key-property name="Person1Id" column="Person1Id" />
      <key-property name="Person2Id" column="Person2Id" />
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
        const string sql = @"
SELECT c.Id AS CommentId, c.Content AS CommentContent, c.CreationDate AS CommentCreationDate,
       ra.Id AS ReplyAuthorId, ra.FirstName AS ReplyAuthorFirstName, ra.LastName AS ReplyAuthorLastName,
       CASE WHEN EXISTS (SELECT k.Person1Id FROM {{schema}}.Person_knows_Person AS k
                         WHERE k.Person1Id = m.CreatorPersonId AND k.Person2Id = c.CreatorPersonId)
            THEN 1 ELSE 0 END AS ReplyAuthorKnowsOriginalMessageAuthor
FROM {{schema}}.Message AS m
JOIN {{schema}}.Message AS c ON c.ParentMessageId = m.Id
JOIN {{schema}}.Person AS ra ON ra.Id = c.CreatorPersonId
WHERE m.Id = :messageId
ORDER BY c.CreationDate DESC, ra.Id ASC
";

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
       CASE WHEN EXISTS (SELECT k.Person1Id FROM {{schema}}.Person_knows_Person AS k
                         WHERE k.Person1Id = m.CreatorPersonId AND k.Person2Id = c.CreatorPersonId)
            THEN 1 ELSE 0 END AS ReplyAuthorKnowsOriginalMessageAuthor
FROM {{schema}}.Message AS m
JOIN {{schema}}.Message AS c ON c.ParentMessageId = m.Id
JOIN {{schema}}.Person AS ra ON ra.Id = c.CreatorPersonId
WHERE m.Id = :messageId
ORDER BY c.CreationDate DESC, ra.Id ASC
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcIs7 is written as native SQL (session.CreateSQLQuery), because the correlated EXISTS inside the CASE of the select list is not expressed reliably in HQL or in the LINQ provider. The SQL text is embedded in the C# method and also given as LdbcIs7.sql.",
    "The @messageId parameter of the source SQL is written as :messageId, which is NHibernate's named-parameter syntax for native SQL; it is bound with SetInt64 as a 64-bit integer, since Message.Id is BIGINT.",
    "Each returned column is typed with AddScalar (Int64, String, DateTime, Int64, String, String, Int32), so every row comes back as an object array in the order of the select list. The CASE expression yields an int, hence Int32.",
    "The C# method is named LdbcIs7 and sits in the class LdbcIs7Query, because C# does not allow a member to have the same name as its enclosing class.",
    "Foreign-key columns (CreatorPersonId, LocationCountryId, ParentMessageId, RootPostId, ContainerForumId, LocationCityId) are mapped as plain scalar properties, as in the input entities; no many-to-one associations are mapped, which avoids association cycles and keeps the mapping equal to the table model.",
    "Person_knows_Person has a composite key, mapped with composite-id mapped=\"true\", so the entity is its own identifier. Equals and GetHashCode are overridden on the two key properties, as NHibernate expects for this mapping.",
    "Birthday is a DateOnly property with no type attribute; the mapping relies on NHibernate 5.7's built-in DateOnly support, which maps to SQL Server DATE.",
    "Identifiers use the assigned generator, because the table has no identity column and the caller only reads the data.",
    "The root element has no assembly attribute, as the rules require; class names are resolved through the namespace attribute LdbcSnb.",
    "Each mapping document carries the schema {{schema}} on its class element, and the SQL text carries it on every table reference.",
    "Nullable reference types are used for the nullable columns Content, ImageFile, RootPostLanguage and the nullable foreign key ParentMessageId (long?), matching the input.",
    "Tables are mapped one document per entity, with the property and column names the same as in the input."
  ]
}
```