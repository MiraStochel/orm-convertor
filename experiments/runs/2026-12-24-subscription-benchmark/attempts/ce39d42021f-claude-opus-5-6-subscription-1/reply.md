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

FILE: Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
  <class name="Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="String" length="80" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="80" not-null="true" />
    <property name="Gender" column="Gender" type="AnsiString" length="10" not-null="true" />
    <property name="Birthday" column="Birthday" type="Date" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" length="40" not-null="true" />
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
    private const string Hql = """
        select m.Id as MessageId,
               coalesce(m.Content, m.ImageFile) as MessageContent,
               m.CreationDate as MessageCreationDate,
               r.Id as OriginalPostId,
               a.Id as OriginalPostAuthorId,
               a.FirstName as OriginalPostAuthorFirstName,
               a.LastName as OriginalPostAuthorLastName
        from Message m, Message r, Person a
        where r.Id = m.RootPostId
          and a.Id = r.CreatorPersonId
          and m.CreatorPersonId = :personId
        order by m.CreationDate desc, m.Id desc
        """;

    public static IQuery LdbcIs2(ISession session, long personId)
    {
        return session.CreateQuery(Hql)
            .SetInt64("personId", personId)
            .SetMaxResults(10);
    }
}
```

FILE: LdbcIs2.hql | HqlQuery
```hql
select m.Id as MessageId,
       coalesce(m.Content, m.ImageFile) as MessageContent,
       m.CreationDate as MessageCreationDate,
       r.Id as OriginalPostId,
       a.Id as OriginalPostAuthorId,
       a.FirstName as OriginalPostAuthorFirstName,
       a.LastName as OriginalPostAuthorLastName
from Message m, Message r, Person a
where r.Id = m.RootPostId
  and a.Id = r.CreatorPersonId
  and m.CreatorPersonId = :personId
order by m.CreationDate desc, m.Id desc
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Supplied by the interface, not used for the translation: a system prompt describing the agent environment (working directory, operating system, shell, current date, model name, general instructions on handling files and on time estimates). Only the model name was used, for this report.",
    "Supplied by the interface and ignored: a context note containing the email address of the user's account."
  ],
  "assumptions": [
    "TOP (10) is expressed with SetMaxResults(10) in the query method, so the text in LdbcIs2.hql does not contain the row limit by itself.",
    "The two inner joins are written as an HQL from list with the join conditions in the where clause, because the input entities carry scalar foreign key properties and no associations; this is equivalent to the inner joins of the source.",
    "Person.Birthday is declared as DateTime and mapped with the NHibernate type Date instead of DateOnly, because I could not verify built-in DateOnly support in NHibernate 5.7.0 without consulting sources. The column stays DATE and the property is not used by the query.",
    "personId is typed as long, because the column CreatorPersonId is BIGINT.",
    "The primary keys are mapped with the generator 'assigned', because the Id columns are not identity columns.",
    "VARCHAR columns are mapped as AnsiString and NVARCHAR columns as String.",
    "The mapping documents carry a namespace attribute but no assembly attribute, relying on the caller's build to supply the assembly name.",
    "The code was neither compiled nor run."
  ]
}
```