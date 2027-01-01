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

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
using System;

namespace LdbcSnb;

public class Person_knows_Person
{
    public virtual long Person1Id { get; set; }

    public virtual long Person2Id { get; set; }

    public virtual DateTime CreationDate { get; set; }

    public override bool Equals(object? obj) =>
        obj is Person_knows_Person other
        && other.Person1Id == Person1Id
        && other.Person2Id == Person2Id;

    public override int GetHashCode() => HashCode.Combine(Person1Id, Person2Id);
}
```

FILE: LdbcSnb.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="String" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="String" not-null="true" />
    <property name="Content" column="Content" type="String" />
    <property name="ImageFile" column="ImageFile" type="String" />
    <property name="Length" column="Length" type="Int32" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" type="Int64" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" type="Int64" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" type="Int64" />
    <property name="RootPostId" column="RootPostId" type="Int64" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" type="Int64" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" type="String" />
  </class>

  <class name="LdbcSnb.Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="String" not-null="true" />
    <property name="LastName" column="LastName" type="String" not-null="true" />
    <property name="Gender" column="Gender" type="String" not-null="true" />
    <property name="Birthday" column="Birthday" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="String" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="String" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" type="Int64" not-null="true" />
  </class>

  <class name="LdbcSnb.Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="Person1Id" column="Person1Id" type="Int64" />
      <key-property name="Person2Id" column="Person2Id" type="Int64" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: LdbcIc9.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIc9Queries
{
    public static IQuery LdbcIc9(ISession session, long personId, DateTime maxDate)
    {
        const string hql = """
            select p.Id, p.FirstName, p.LastName, m.Id,
                   case when m.Content is not null then m.Content else m.ImageFile end,
                   m.CreationDate
            from Message m, Person p
            where p.Id = m.CreatorPersonId
              and m.CreationDate < :maxDate
              and p.Id <> :personId
              and (p.Id in (select k1.Person2Id from Person_knows_Person k1
                            where k1.Person1Id = :personId)
                   or p.Id in (select k2.Person2Id from Person_knows_Person k1, Person_knows_Person k2
                               where k2.Person1Id = k1.Person2Id
                                 and k1.Person1Id = :personId))
            order by m.CreationDate desc, m.Id asc
            """;

        return session.CreateQuery(hql)
            .SetDateTime("maxDate", maxDate)
            .SetInt64("personId", personId)
            .SetMaxResults(20);
    }
}
```

FILE: LdbcIc9.hql | HqlQuery
```hql
select p.Id, p.FirstName, p.LastName, m.Id,
       case when m.Content is not null then m.Content else m.ImageFile end,
       m.CreationDate
from Message m, Person p
where p.Id = m.CreatorPersonId
  and m.CreationDate < :maxDate
  and p.Id <> :personId
  and (p.Id in (select k1.Person2Id from Person_knows_Person k1
                where k1.Person1Id = :personId)
       or p.Id in (select k2.Person2Id from Person_knows_Person k1, Person_knows_Person k2
                   where k2.Person1Id = k1.Person2Id
                     and k1.Person1Id = :personId))
order by m.CreationDate desc, m.Id asc
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes map only plain scalar properties; no many-to-one associations are mapped, so the join Message-Person is written as an HQL theta join (from Message m, Person p where p.Id = m.CreatorPersonId), which is an inner join like the source JOIN.",
    "All ids are assigned by the application (generator 'assigned'); the translation performs reads only.",
    "Person_knows_Person uses a composite id with mapped='true' (the entity is its own identifier); Equals and GetHashCode are overridden on its two key properties so that identity handling is well defined.",
    "Birthday (DATE, input type DateOnly) has no explicit NHibernate type; the assumption is that NHibernate 5.7 maps DateOnly with its built-in DateOnly type.",
    "Entity files carry 'using System;' because the input uses DateTime and DateOnly and the caller's implicit usings are named only for the query shapes.",
    "The mapping is one file, LdbcSnb.hbm.xml, with fully qualified class names (LdbcSnb.Message etc.); HQL uses the unqualified entity names through auto-import. The root element has no assembly attribute.",
    "The mapping uses the schema placeholder {{schema}} on every table; the HQL text refers only to entity names and needs no schema.",
    "LdbcIc9 is translated to HQL. The source's COALESCE is written as a searched CASE expression (case when m.Content is not null then m.Content else m.ImageFile end), which has the same result and avoids depending on HQL coalesce support.",
    "TOP (20) is translated to SetMaxResults(20); the ORDER BY clause (CreationDate DESC, Id ASC) is kept, so the selected 20 rows are the same as in the source.",
    "The HQL text is written both as a C# raw string constant inside the query method and as the separate .hql file; the two are identical apart from indentation.",
    "The personId parameter is typed as long (BIGINT column); a caller passing an int is accepted through implicit conversion. maxDate is a DateTime bound with SetDateTime.",
    "The query class is named LdbcIc9Queries, holding the public static method LdbcIc9 as the required shape demands.",
    "Date and time values are read as stored (DATETIME2(3), no time-zone conversion), consistent with the UTC environment of the caller.",
    "Unmapped columns do not exist: every column of the three tables is mapped, with types chosen to match the C# property types."
  ]
}
```