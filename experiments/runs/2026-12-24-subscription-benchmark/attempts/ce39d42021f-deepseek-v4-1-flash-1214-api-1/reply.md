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

FILE: Message.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" />
    <property name="LocationIp" column="LocationIp" />
    <property name="BrowserUsed" column="BrowserUsed" />
    <property name="Content" column="Content" />
    <property name="ImageFile" column="ImageFile" />
    <property name="Length" column="Length" />
    <property name="CreatorPersonId" column="CreatorPersonId" />
    <property name="LocationCountryId" column="LocationCountryId" />
    <property name="ParentMessageId" column="ParentMessageId" />
    <property name="RootPostId" column="RootPostId" />
    <property name="ContainerForumId" column="ContainerForumId" />
    <property name="RootPostLanguage" column="RootPostLanguage" />
  </class>
</hibernate-mapping>
```

FILE: Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" />
    <property name="LastName" column="LastName" />
    <property name="Gender" column="Gender" />
    <property name="Birthday" column="Birthday" />
    <property name="CreationDate" column="CreationDate" />
    <property name="LocationIp" column="LocationIp" />
    <property name="BrowserUsed" column="BrowserUsed" />
    <property name="LocationCityId" column="LocationCityId" />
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
        return session.CreateQuery(@"
select m.Id,
       coalesce(m.Content, m.ImageFile),
       m.CreationDate,
       r.Id,
       a.Id,
       a.FirstName,
       a.LastName
from LdbcSnb.Message m, LdbcSnb.Message r, LdbcSnb.Person a
where r.Id = m.RootPostId
  and a.Id = r.CreatorPersonId
  and m.CreatorPersonId = :personId
order by m.CreationDate desc, m.Id desc
")
        .SetParameter("personId", personId)
        .SetMaxResults(10);
    }
}
```

FILE: LdbcIs2.hql | HqlQuery
```hql
select m.Id,
       coalesce(m.Content, m.ImageFile),
       m.CreationDate,
       r.Id,
       a.Id,
       a.FirstName,
       a.LastName
from LdbcSnb.Message m, LdbcSnb.Message r, LdbcSnb.Person a
where r.Id = m.RootPostId
  and a.Id = r.CreatorPersonId
  and m.CreatorPersonId = :personId
order by m.CreationDate desc, m.Id desc
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "personId is declared as long because CreatorPersonId is BIGINT; an int argument can widen implicitly.",
    "The source TOP (10) is represented by SetMaxResults(10) together with the same ORDER BY.",
    "The joins are expressed as HQL theta joins because the entities map the foreign-key columns directly rather than associations.",
    "The DateOnly property relies on NHibernate 5.7's built-in mapping for SQL date values.",
    "The schema placeholder {{schema}} is used verbatim in the mapping schema attributes."
  ]
}
```