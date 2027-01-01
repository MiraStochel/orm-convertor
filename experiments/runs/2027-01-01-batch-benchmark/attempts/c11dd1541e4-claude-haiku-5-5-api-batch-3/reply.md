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
    // Backing field for Birthday: NHibernate maps the DATE column through this
    // DateTime field (access "field.camelcase-underscore"), because NHibernate 5.7
    // has no mapping for DateOnly.
    private DateTime _birthday;

    public virtual long Id { get; set; }

    public virtual string FirstName { get; set; } = "";

    public virtual string LastName { get; set; } = "";

    public virtual string Gender { get; set; } = "";

    public virtual DateOnly Birthday
    {
        get => DateOnly.FromDateTime(_birthday);
        set => _birthday = value.ToDateTime(TimeOnly.MinValue);
    }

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

    // The composite identifier is the entity itself (composite-id mapped="true"),
    // so value equality is defined over the key properties.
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

  <class name="Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="String" length="80" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="80" not-null="true" />
    <property name="Gender" column="Gender" type="AnsiString" length="10" not-null="true" />
    <property name="Birthday" access="field.camelcase-underscore" column="Birthday" type="DateTime" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" length="40" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" type="Int64" not-null="true" />
  </class>

  <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="Person1Id" column="Person1Id" type="Int64" />
      <key-property name="Person2Id" column="Person2Id" type="Int64" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: LdbcIs7.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIs7Query
{
    private const string Sql = """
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
        """;

    public static IQuery LdbcIs7(ISession session, long messageId)
    {
        return session.CreateSQLQuery(Sql)
            .SetParameter("messageId", messageId);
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
  "model": "Claude, Anthropic model (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcIs7 is translated as native SQL (session.CreateSQLQuery) rather than HQL or LINQ, because the correlated EXISTS inside the CASE of the select list is not reliably expressible in HQL or the LINQ provider; the SQL file is the same statement as the source.",
    "NHibernate binds named parameters only with ':name', so @messageId is written as :messageId in the SQL text; the parameter is still named messageId and is set with SetParameter.",
    "The LdbcIs7 result is an object[] per row in the order CommentId, CommentContent, CommentCreationDate, ReplyAuthorId, ReplyAuthorFirstName, ReplyAuthorLastName, ReplyAuthorKnowsOriginalMessageAuthor; the CASE yields an int (1 or 0).",
    "The query method is named LdbcIs7 and sits in the static class LdbcIs7Query, because a class cannot have a member with its own name.",
    "messageId is typed long, since Message.Id is BIGINT and the source gives only 'an integer'.",
    "NHibernate 5.7 has no DateOnly mapping. Person.Birthday (DATE) is mapped through a private DateTime backing field _birthday using access field.camelcase-underscore; the public DateOnly property converts to and from it. The DateTime value written is midnight, which SQL Server stores in the DATE column unchanged.",
    "Varchar columns (LocationIp, BrowserUsed, Gender, ImageFile, RootPostLanguage) are mapped with type AnsiString and explicit length, so they are sent as VARCHAR; nvarchar columns use the default String type.",
    "Foreign-key columns (CreatorPersonId, LocationCountryId, ParentMessageId, RootPostId, ContainerForumId, LocationCityId, Person1Id, Person2Id) are mapped as scalar properties, not as associations, because the source entities declare them as scalars.",
    "Message.Id and Person.Id use the assigned generator, since the tables have no identity column.",
    "Person_knows_Person uses a composite identifier with mapped=\"true\" (the entity is its own identifier), and the entity overrides Equals and GetHashCode over its two key properties.",
    "Entity properties are public virtual without attributes, with the source's initializers kept; the Person backing field is the only non-property member added.",
    "The mapping root has no assembly attribute, as the rules require; the namespace attribute is LdbcSnb so that the short class names resolve.",
    "The mapping file is one document named LdbcSnb.hbm.xml covering all three entities.",
    "No identifier of the tables is a T-SQL reserved word, so no quoting is needed with hbm2ddl.keywords = none.",
    "The native SQL result relies on NHibernate returning raw ADO.NET values for unmapped columns (DATETIME2 as DateTime, BIGINT as long, NVARCHAR as string, CASE int as int32)."
  ]
}
```