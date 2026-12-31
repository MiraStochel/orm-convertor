FILE: Message.cs | CSharpEntity
```cs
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
```cs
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

FILE: Person_knows_Person.cs | CSharpEntity
```cs
using System;

namespace LdbcSnb;

public class Person_knows_Person
{
    public virtual long Person1Id { get; set; }

    public virtual long Person2Id { get; set; }

    public virtual DateTime CreationDate { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not Person_knows_Person other)
        {
            return false;
        }

        return Person1Id == other.Person1Id && Person2Id == other.Person2Id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Person1Id, Person2Id);
    }
}
```

FILE: Mappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="LdbcSnb">
  <class name="Message" table="Message" schema="{{schema}}">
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

  <class name="Person" table="Person" schema="{{schema}}">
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

  <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id>
      <key-property name="Person1Id" column="Person1Id" />
      <key-property name="Person2Id" column="Person2Id" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" />
  </class>
</hibernate-mapping>
```

FILE: LdbcIc9Query.cs | CSharpQuery
```cs
using System;
using NHibernate;

namespace LdbcSnb;

public static class LdbcIc9Query
{
    public static IQuery LdbcIc9(ISession session, int personId, DateTime maxDate)
    {
        const string hql = """
            select p.Id, p.FirstName, p.LastName, m.Id, coalesce(m.Content, m.ImageFile), m.CreationDate
            from LdbcSnb.Message m, LdbcSnb.Person p
            where p.Id = m.CreatorPersonId
              and m.CreationDate < :maxDate
              and p.Id <> :personId
              and (
                    p.Id in (
                        select k1.Person2Id
                        from LdbcSnb.Person_knows_Person k1
                        where k1.Person1Id = :personId
                    )
                    or p.Id in (
                        select k2.Person2Id
                        from LdbcSnb.Person_knows_Person k1, LdbcSnb.Person_knows_Person k2
                        where k1.Person1Id = :personId
                          and k2.Person1Id = k1.Person2Id
                    )
              )
            order by m.CreationDate desc, m.Id asc
            """;

        return session.CreateQuery(hql)
            .SetParameter("personId", personId)
            .SetParameter("maxDate", maxDate)
            .SetMaxResults(20);
    }
}
```

FILE: LdbcIc9.hql | HqlQuery
```hql
select p.Id, p.FirstName, p.LastName, m.Id, coalesce(m.Content, m.ImageFile), m.CreationDate
from LdbcSnb.Message m, LdbcSnb.Person p
where p.Id = m.CreatorPersonId
  and m.CreationDate < :maxDate
  and p.Id <> :personId
  and (
        p.Id in (
            select k1.Person2Id
            from LdbcSnb.Person_knows_Person k1
            where k1.Person1Id = :personId
        )
        or p.Id in (
            select k2.Person2Id
            from LdbcSnb.Person_knows_Person k1, LdbcSnb.Person_knows_Person k2
            where k1.Person1Id = :personId
              and k2.Person1Id = k1.Person2Id
        )
  )
order by m.CreationDate desc, m.Id asc
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query method is placed in the helper class LdbcIc9Query, with personId typed as int and maxDate typed as DateTime as indicated by the caller.",
    "The source TOP (20) is represented with SetMaxResults(20), retaining the source ORDER BY so the same twenty rows are selected.",
    "NHibernate 5.7.0's built-in DateOnly mapping is used by type inference for Person.Birthday.",
    "Person_knows_Person is mapped using a composite-id, and Equals/GetHashCode overrides are added to satisfy NHibernate's composite-id entity requirements.",
    "HQL was chosen rather than LINQ or native SQL, with the projection fields in the exact order specified by the caller."
  ]
}
```