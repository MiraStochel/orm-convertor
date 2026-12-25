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

FILE: LdbcIc8.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIc8Query
{
    private const string Hql = """
        select a.Id as CommentAuthorId, a.FirstName as CommentAuthorFirstName,
               a.LastName as CommentAuthorLastName, c.CreationDate as CommentCreationDate,
               c.Id as CommentId, c.Content as CommentContent
        from Message as m
        inner join Message as c with c.ParentMessageId = m.Id
        inner join Person as a with a.Id = c.CreatorPersonId
        where m.CreatorPersonId = :personId
        order by c.CreationDate desc, c.Id asc
        """;

    public static IQuery LdbcIc8(ISession session, long personId)
    {
        return session.CreateQuery(Hql)
            .SetInt64("personId", personId)
            .SetMaxResults(20);
    }
}
```

FILE: LdbcIc8.hql | HqlQuery
```sql
select a.Id as CommentAuthorId, a.FirstName as CommentAuthorFirstName,
       a.LastName as CommentAuthorLastName, c.CreationDate as CommentCreationDate,
       c.Id as CommentId, c.Content as CommentContent
from Message as m
inner join Message as c with c.ParentMessageId = m.Id
inner join Person as a with a.Id = c.CreatorPersonId
where m.CreatorPersonId = :personId
order by c.CreationDate desc, c.Id asc
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address as automatic context; it was ignored and not used in the translation.",
    "The interface supplied a system prompt with environment information (working directory, operating system, shell, current date, model name) and general instructions on time estimates and on handling downloaded files; only the model name was used, for this report."
  ],
  "assumptions": [
    "Person.Birthday is declared as DateTime with the NHibernate type Date instead of DateOnly, because I could not confirm from memory that NHibernate 5.7.0 maps DateOnly without a custom user type. The column stays DATE and the query does not read it.",
    "TOP (20) is translated as SetMaxResults(20) on the IQuery, so the row limit is in the C# method and not in the HQL text file.",
    "The foreign keys stay scalar properties as in the input; the joins are written as HQL entity joins with a 'with' condition, and no associations are mapped.",
    "The parameter personId is typed long, because it is compared with the BIGINT column CreatorPersonId; an int argument converts implicitly.",
    "The identifiers use the generator 'assigned', because the Id columns are not IDENTITY columns.",
    "VARCHAR columns are mapped as AnsiString and NVARCHAR columns as String.",
    "The static class is named LdbcIc8Query, because a C# class cannot contain a method with its own name; the method keeps the query name LdbcIc8."
  ]
}
```