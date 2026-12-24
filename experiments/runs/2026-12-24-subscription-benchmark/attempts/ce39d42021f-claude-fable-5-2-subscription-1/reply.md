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

FILE: LdbcSnb.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">

  <class name="Message" table="`Message`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="`CreationDate`" type="DateTime" not-null="true" />
    <property name="LocationIp" column="`LocationIp`" type="AnsiString" not-null="true" />
    <property name="BrowserUsed" column="`BrowserUsed`" type="AnsiString" not-null="true" />
    <property name="Content" column="`Content`" type="String" not-null="false" />
    <property name="ImageFile" column="`ImageFile`" type="AnsiString" not-null="false" />
    <property name="Length" column="`Length`" type="Int32" not-null="true" />
    <property name="CreatorPersonId" column="`CreatorPersonId`" type="Int64" not-null="true" />
    <property name="LocationCountryId" column="`LocationCountryId`" type="Int64" not-null="true" />
    <property name="ParentMessageId" column="`ParentMessageId`" type="Int64" not-null="false" />
    <property name="RootPostId" column="`RootPostId`" type="Int64" not-null="true" />
    <property name="ContainerForumId" column="`ContainerForumId`" type="Int64" not-null="true" />
    <property name="RootPostLanguage" column="`RootPostLanguage`" type="AnsiString" not-null="false" />
  </class>

  <class name="Person" table="`Person`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="`FirstName`" type="String" not-null="true" />
    <property name="LastName" column="`LastName`" type="String" not-null="true" />
    <property name="Gender" column="`Gender`" type="AnsiString" not-null="true" />
    <property name="Birthday" column="`Birthday`" type="Date" not-null="true" />
    <property name="CreationDate" column="`CreationDate`" type="DateTime" not-null="true" />
    <property name="LocationIp" column="`LocationIp`" type="AnsiString" not-null="true" />
    <property name="BrowserUsed" column="`BrowserUsed`" type="AnsiString" not-null="true" />
    <property name="LocationCityId" column="`LocationCityId`" type="Int64" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: LdbcIs2.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIs2Query
{
    public static IQuery LdbcIs2(ISession session, long personId)
    {
        const string hql = """
            select m.Id as MessageId, coalesce(m.Content, m.ImageFile) as MessageContent, m.CreationDate as MessageCreationDate, r.Id as OriginalPostId, a.Id as OriginalPostAuthorId, a.FirstName as OriginalPostAuthorFirstName, a.LastName as OriginalPostAuthorLastName
            from Message m, Message r, Person a
            where r.Id = m.RootPostId and a.Id = r.CreatorPersonId and m.CreatorPersonId = :personId
            order by m.CreationDate desc, m.Id desc
            take 10
            """;

        return session.CreateQuery(hql)
            .SetInt64("personId", personId);
    }
}
```

FILE: LdbcIs2.hql | HqlQuery
```hql
select m.Id as MessageId, coalesce(m.Content, m.ImageFile) as MessageContent, m.CreationDate as MessageCreationDate, r.Id as OriginalPostId, a.Id as OriginalPostAuthorId, a.FirstName as OriginalPostAuthorFirstName, a.LastName as OriginalPostAuthorLastName
from Message m, Message r, Person a
where r.Id = m.RootPostId and a.Id = r.CreatorPersonId and m.CreatorPersonId = :personId
order by m.CreationDate desc, m.Id desc
take 10
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface containing the user's e-mail address; ignored and not used in the translation.",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, current date, model name); ignored except for the model name reported here."
  ],
  "assumptions": [
    "Person.Birthday is declared as DateTime instead of DateOnly and mapped with the NHibernate type Date, because I am not certain that NHibernate 5.7.0 maps System.DateOnly without a custom user type; the property name is unchanged and the query does not use it.",
    "The foreign-key columns stay scalar properties (CreatorPersonId, RootPostId, ParentMessageId) as in the input and no associations are mapped; the two inner joins are therefore written as HQL theta joins (from Message m, Message r, Person a where ...), which return the same rows as the INNER JOINs of the source.",
    "TOP (10) is expressed by the HQL clause 'take 10', so the limit is part of the HQL text; the method does not call SetMaxResults.",
    "The parameter personId is declared as long (the column CreatorPersonId is BIGINT) and bound with SetInt64; an int argument converts implicitly.",
    "The static class is named LdbcIs2Query because a C# class cannot contain a method with the class's own name; the method is named LdbcIs2.",
    "Table and column names are quoted with backticks in the mapping (emitted as [..] by the dialect); the schema is written unquoted as {{schema}}, as in the source SQL.",
    "VARCHAR columns are mapped as AnsiString and NVARCHAR columns as String; coalesce(m.Content, m.ImageFile) returns a string, as in the source.",
    "DATETIME2(3) columns are mapped with the NHibernate type DateTime, read as DateTime with Kind Unspecified.",
    "Both classes are in one mapping document without an assembly attribute, with namespace=\"LdbcSnb\"; identifiers use the generator 'assigned' because the tables have no identity columns.",
    "The select clause carries the source aliases; rows come back as object[] in the order MessageId, MessageContent, MessageCreationDate, OriginalPostId, OriginalPostAuthorId, OriginalPostAuthorFirstName, OriginalPostAuthorLastName.",
    "Nothing was compiled or run, so the translation is untested."
  ]
}
```