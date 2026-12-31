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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Message" table="{{schema}}.Message">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned"/>
    </id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true"/>
    <property name="LocationIp" column="LocationIp" type="String" not-null="true"/>
    <property name="BrowserUsed" column="BrowserUsed" type="String" not-null="true"/>
    <property name="Content" column="Content" type="String"/>
    <property name="ImageFile" column="ImageFile" type="String"/>
    <property name="Length" column="Length" type="Int32" not-null="true"/>
    <property name="CreatorPersonId" column="CreatorPersonId" type="Int64" not-null="true"/>
    <property name="LocationCountryId" column="LocationCountryId" type="Int64" not-null="true"/>
    <property name="ParentMessageId" column="ParentMessageId" type="Int64"/>
    <property name="RootPostId" column="RootPostId" type="Int64" not-null="true"/>
    <property name="ContainerForumId" column="ContainerForumId" type="Int64" not-null="true"/>
    <property name="RootPostLanguage" column="RootPostLanguage" type="String"/>
  </class>
</hibernate-mapping>
```

FILE: Person.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Person" table="{{schema}}.Person">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned"/>
    </id>
    <property name="FirstName" column="FirstName" type="String" not-null="true"/>
    <property name="LastName" column="LastName" type="String" not-null="true"/>
    <property name="Gender" column="Gender" type="String" not-null="true"/>
    <property name="Birthday" column="Birthday" type="Date" not-null="true"/>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true"/>
    <property name="LocationIp" column="LocationIp" type="String" not-null="true"/>
    <property name="BrowserUsed" column="BrowserUsed" type="String" not-null="true"/>
    <property name="LocationCityId" column="LocationCityId" type="Int64" not-null="true"/>
  </class>
</hibernate-mapping>
```

FILE: Person_knows_Person.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Person_knows_Person" table="{{schema}}.Person_knows_Person">
    <composite-id>
      <key-property name="Person1Id" column="Person1Id" type="Int64"/>
      <key-property name="Person2Id" column="Person2Id" type="Int64"/>
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true"/>
  </class>
</hibernate-mapping>
```

FILE: LdbcIs7.cs | CSharpQuery

```csharp
using NHibernate;

namespace LdbcSnb;

/// <summary>
/// NHibernate translation of the Dapper query of LdbcIs7.sql.
/// The statement itself is sent unchanged ({{schema}} included); only the
/// parameter placeholder is written in NHibernate's named form, which the
/// driver rewrites back to @messageId for Microsoft.Data.SqlClient.
/// </summary>
public static class Queries
{
    private const string LdbcIs7Sql = @"SELECT c.Id AS CommentId, c.Content AS CommentContent, c.CreationDate AS CommentCreationDate,
       ra.Id AS ReplyAuthorId, ra.FirstName AS ReplyAuthorFirstName, ra.LastName AS ReplyAuthorLastName,
       CASE WHEN EXISTS (SELECT k.Person1Id FROM {{schema}}.Person_knows_Person AS k
                         WHERE k.Person1Id = m.CreatorPersonId AND k.Person2Id = c.CreatorPersonId)
            THEN 1 ELSE 0 END AS ReplyAuthorKnowsOriginalMessageAuthor
FROM {{schema}}.Message AS m
JOIN {{schema}}.Message AS c ON c.ParentMessageId = m.Id
JOIN {{schema}}.Person AS ra ON ra.Id = c.CreatorPersonId
WHERE m.Id = :messageId
ORDER BY c.CreationDate DESC, ra.Id ASC";

    public static IQuery LdbcIs7(ISession session, long messageId)
    {
        return session.CreateSQLQuery(LdbcIs7Sql)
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
WHERE m.Id = @messageId
ORDER BY c.CreationDate DESC, ra.Id ASC
```

REPORT:

```json
{
  "model": "Anthropic Claude (Opus 4.x series); the exact model/version string is not exposed to me at runtime, so I name the family and series only",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcIs7 is translated as native SQL with ISession.CreateSQLQuery, because the projection contains a correlated EXISTS test inside a CASE expression and the source column types must be reproduced exactly (CommentId/ReplyAuthorId BIGINT -> long, the CASE flag as SQL Server int 1/0). NHibernate's HQL grammar is not certain to accept CASE WHEN in a select list, and a count-based rewrite would return Int64 instead of Int32, so the statement is sent unchanged. Assumption: the caller reads the alias-keyed result rows (IDictionary<string, object>) of a native SQL query, the aliases being exactly CommentId, CommentContent, CommentCreationDate, ReplyAuthorId, ReplyAuthorFirstName, ReplyAuthorLastName, ReplyAuthorKnowsOriginalMessageAuthor.",
    "In the C# text the parameter placeholder is written :messageId (NHibernate's named-parameter form for native SQL); the driver rewrites it to the SqlClient parameter @messageId, so the statement actually executed is the source statement. The standalone .sql file shows the executed form with @messageId.",
    "messageId is typed long: Message.Id is BIGINT and LDBC SNB identifiers exceed the Int32 range; a call site that passes an int converts implicitly to long.",
    "Person.Birthday keeps its CLR type DateOnly from the input but is mapped with NHibernate's Date type, because NHibernate 5.7 registers no dedicated DateOnly type and a custom user type is forbidden by the caller. The mapping is descriptive only here: no schema generation or validation runs and the LdbcIs7 query never hydrates a Person entity, so no DateTime-to-DateOnly conversion is attempted.",
    "The schema is written as {{schema}} in every table reference: inside the mapping table attributes (as a schema-qualified table name, {{schema}}.Message, which is valid T-SQL whether or not NHibernate splits it) and verbatim in the SQL text.",
    "Mapping class names are fully qualified (LdbcSnb.Message, ...) and the hibernate-mapping root carries no assembly attribute, per the answer form; the caller's build supplies the assembly.",
    "Identifiers are mapped as assigned (Message, Person) and as a <composite-id> taken from the entity's own properties (Person_knows_Person), since the tables already exist, nothing is inserted, and no key class exists in the input.",
    "Every column of every table of the input is mapped, with the column names and nullability of the DDL; not-null and type metadata affect only schema tooling, which the caller does not run.",
    "The container class for the query method is named Queries; the answer form fixes the method name and signature but not the class name, so a reflection-based or generated call site finds LdbcSnb.Queries.LdbcIs7(ISession, long).",
    "The method returns IQuery with the parameter already set, as required; the caller performs the listing and reads the rows. Row order is not compared by the caller, but the source ORDER BY is preserved anyway."
  ]
}
```