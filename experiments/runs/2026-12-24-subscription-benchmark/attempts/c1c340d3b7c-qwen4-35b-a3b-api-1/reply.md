FILE: Message.cs | CSharpEntity
```csharp
using System;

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
using System;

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

FILE: Message.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Message" table="{{schema}}.Message">
    <id name="Id" type="Int64" column="Id">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" type="DateTime" column="CreationDate" not-null="true" />
    <property name="LocationIp" type="String" column="LocationIp" length="40" not-null="true" />
    <property name="BrowserUsed" type="String" column="BrowserUsed" length="40" not-null="true" />
    <property name="Content" type="String" column="Content" length="2000" />
    <property name="ImageFile" type="String" column="ImageFile" length="256" />
    <property name="Length" type="Int32" column="Length" not-null="true" />
    <property name="CreatorPersonId" type="Int64" column="CreatorPersonId" not-null="true" />
    <property name="LocationCountryId" type="Int64" column="LocationCountryId" not-null="true" />
    <property name="ParentMessageId" type="Int64" column="ParentMessageId" />
    <property name="RootPostId" type="Int64" column="RootPostId" not-null="true" />
    <property name="ContainerForumId" type="Int64" column="ContainerForumId" not-null="true" />
    <property name="RootPostLanguage" type="String" column="RootPostLanguage" length="40" />
  </class>
</hibernate-mapping>
```

FILE: Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Person" table="{{schema}}.Person">
    <id name="Id" type="Int64" column="Id">
      <generator class="assigned" />
    </id>
    <property name="FirstName" type="String" column="FirstName" length="80" not-null="true" />
    <property name="LastName" type="String" column="LastName" length="80" not-null="true" />
    <property name="Gender" type="String" column="Gender" length="10" not-null="true" />
    <property name="Birthday" type="Date" column="Birthday" not-null="true" />
    <property name="CreationDate" type="DateTime" column="CreationDate" not-null="true" />
    <property name="LocationIp" type="String" column="LocationIp" length="40" not-null="true" />
    <property name="BrowserUsed" type="String" column="BrowserUsed" length="40" not-null="true" />
    <property name="LocationCityId" type="Int64" column="LocationCityId" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: LdbcIc8.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIc8
{
    private const string Sql = @"SELECT TOP (20) a.Id AS CommentAuthorId, a.FirstName AS CommentAuthorFirstName,
       a.LastName AS CommentAuthorLastName, c.CreationDate AS CommentCreationDate,
       c.Id AS CommentId, c.Content AS CommentContent
FROM {{schema}}.Message AS m
JOIN {{schema}}.Message AS c ON c.ParentMessageId = m.Id
JOIN {{schema}}.Person AS a ON a.Id = c.CreatorPersonId
WHERE m.CreatorPersonId = :personId
ORDER BY c.CreationDate DESC, c.Id ASC";

    public static IQuery LdbcIc8(ISession session, int personId)
    {
        return session.CreateSQLQuery(Sql).SetParameter("personId", personId);
    }
}
```

FILE: LdbcIc8.sql | SqlQuery
```sql
SELECT TOP (20) a.Id AS CommentAuthorId, a.FirstName AS CommentAuthorFirstName,
       a.LastName AS CommentAuthorLastName, c.CreationDate AS CommentCreationDate,
       c.Id AS CommentId, c.Content AS CommentContent
FROM {{schema}}.Message AS m
JOIN {{schema}}.Message AS c ON c.ParentMessageId = m.Id
JOIN {{schema}}.Person AS a ON a.Id = c.CreatorPersonId
WHERE m.CreatorPersonId = :personId
ORDER BY c.CreationDate DESC, c.Id ASC
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcIc8 is written as a native SQL query (ISession.CreateSQLQuery) rather than HQL: NHibernate's HQL has no TOP / row-limit clause in 5.7, and using SetMaxResults would let the dialect wrap the ordered query in a limit construct whose row selection is less certain. The SQL is byte-for-byte the source statement, with {{schema}} written on every table and the Dapper parameter @personId rewritten as NHibernate's :personId so the driver binds it.",
    "The result is a six-column scalar projection, so NHibernate returns each row as an object[] whose elements are, in order, CommentAuthorId (long), CommentAuthorFirstName (string), CommentAuthorLastName (string), CommentCreationDate (DateTime), CommentId (long), CommentContent (string). No entity is hydrated by this query, so no associations, collections or foreign-key mappings were needed for it.",
    "The query class and its method are both named LdbcIc8, taken from the input file name; the parameter keeps the name personId and is passed as int, matching the caller's contract.",
    "The schema is expressed in the mapping's table attribute as {{schema}}.Message / {{schema}}.Person (no separate schema attribute was used, to stay within attributes whose spelling is unambiguous in NHibernate's hibernate-mapping-2.2 handling). No default_schema is set, per the environment.",
    "Both entities use an assigned id generator with no identity/native generator, because the tables carry plain BIGINT primary keys with no IDENTITY and the translated code creates nothing; identifiers are never generated by this code.",
    "Person.Birthday is a System.DateOnly property. NHibernate 5.7 has no built-in DateOnly mapping, so it is mapped with type=\"Date\" (the DATE column). This is only relevant if a Person entity were ever hydrated, which LdbcIc8 never does; the property is kept, with its input name and type, as required.",
    "String properties are mapped with type=\"String\" and the source column lengths; the length and not-null attributes only affect DDL and write-time checks, so they do not change the rows read. DateTime/DATE columns of precision 3 are read as System.DateTime / mapped as Date without an explicit precision.",
    "Entity properties are all declared public virtual with no attributes and the classes keep the input's file-scoped namespace LdbcSnb; each file also carries 'using System;' even though the caller's implicit usings would already provide it.",
    "The hibernate-mapping root carries no assembly attribute; class names are written fully qualified (LdbcSnb.Message, LdbcSnb.Person) so the caller's own assembly supplies the type resolution.",
    "The {{schema}} placeholder is left literally in the .cs string literal, the .sql file and the .xml mapping files, on the assumption that the replacement is performed before compilation as stated."
  ]
}
```