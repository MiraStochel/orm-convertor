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

FILE: Message.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="LdbcSnb.Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="String" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="String" length="40" not-null="true" />
    <property name="Content" column="Content" type="String" length="2000" />
    <property name="ImageFile" column="ImageFile" type="String" length="256" />
    <property name="Length" column="Length" type="Int32" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" type="Int64" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" type="Int64" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" type="Int64" />
    <property name="RootPostId" column="RootPostId" type="Int64" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" type="Int64" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" type="String" length="40" />
  </class>

</hibernate-mapping>
```

FILE: Person.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="LdbcSnb.Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="String" length="80" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="80" not-null="true" />
    <property name="Gender" column="Gender" type="String" length="10" not-null="true" />
    <property name="Birthday" column="Birthday" type="Date" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="String" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="String" length="40" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" type="Int64" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: LdbcIs2.cs | CSharpQuery

```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIs2Query
{
    private const string Sql = @"SELECT TOP (10) m.Id AS MessageId, COALESCE(m.Content, m.ImageFile) AS MessageContent,
       m.CreationDate AS MessageCreationDate, r.Id AS OriginalPostId,
       a.Id AS OriginalPostAuthorId, a.FirstName AS OriginalPostAuthorFirstName,
       a.LastName AS OriginalPostAuthorLastName
FROM {{schema}}.Message AS m
JOIN {{schema}}.Message AS r ON r.Id = m.RootPostId
JOIN {{schema}}.Person AS a ON a.Id = r.CreatorPersonId
WHERE m.CreatorPersonId = @personId
ORDER BY m.CreationDate DESC, m.Id DESC";

    public static IQuery LdbcIs2(ISession session, int personId)
    {
        var query = session.CreateSQLQuery(Sql);
        query.SetParameter("personId", personId);
        return query;
    }
}
```

FILE: LdbcIs2.sql | SqlQuery

```sql
SELECT TOP (10) m.Id AS MessageId, COALESCE(m.Content, m.ImageFile) AS MessageContent,
       m.CreationDate AS MessageCreationDate, r.Id AS OriginalPostId,
       a.Id AS OriginalPostAuthorId, a.FirstName AS OriginalPostAuthorFirstName,
       a.LastName AS OriginalPostAuthorLastName
FROM {{schema}}.Message AS m
JOIN {{schema}}.Message AS r ON r.Id = m.RootPostId
JOIN {{schema}}.Person AS a ON a.Id = r.CreatorPersonId
WHERE m.CreatorPersonId = @personId
ORDER BY m.CreationDate DESC, m.Id DESC
```

REPORT:

```json
{
  "model": "Claude Opus 5 (reasoning high)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is translated as native SQL (session.CreateSQLQuery) with the source T-SQL kept verbatim, so that the returned rows are exactly the rows the source query returns. NHibernate's HQL function support for COALESCE could not be verified from this message alone, and a native statement removes that uncertainty; the row shape is the same object[] of seven values in the listed order that the HQL form would produce (no result transformer is applied, so the reader gets positional values, as described for the HQL projection).",
    "TOP (10) is kept in the SQL text rather than expressed through IQuery.SetMaxResults, because the statement is passed through unchanged; the ORDER BY makes the first ten rows deterministic (Message.Id is the primary key).",
    "Person.Birthday is typed DateTime instead of DateOnly: NHibernate 5.7 has no built-in IType for System.DateOnly and the caller registers no user type, so the property is mapped with the built-in Date type onto the same DATE column. No query reads Birthday, so no result differs.",
    "The primary keys are assigned (the DDL has no identity), so both <id> elements use <generator class=\"assigned\" />.",
    "No associations are mapped: CreatorPersonId, ParentMessageId, RootPostId, ContainerForumId and LocationCountryId stay plain Int64 properties, so the query's joins are written explicitly, as in the source.",
    "Every table carries the schema {{schema}} in its mapping (table + schema attributes); the SQL text also carries {{schema}} before each table name.",
    "Column lengths and nullability of the DDL are recorded in the mapping (length / not-null). The NVARCHAR vs VARCHAR distinction is not material for reads, so all string properties use the built-in String type.",
    "The query class was named LdbcIs2Query (only the method name LdbcIs2 is fixed by the task); it lives in the entity namespace LdbcSnb.",
    "The parameter is bound as an int, exactly as the Dapper source sends it; SQL Server widens it to BIGINT for the comparison with Message.CreatorPersonId."
  ]
}
```