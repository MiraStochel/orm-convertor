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

    public virtual DateTime Birthday { get; set; }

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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is Person_knows_Person other
            && Person1Id == other.Person1Id
            && Person2Id == other.Person2Id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Person1Id, Person2Id);
    }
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
    <property name="Birthday" column="Birthday" type="Date" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" length="40" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" type="Int64" not-null="true" />
  </class>

  <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id>
      <key-property name="Person1Id" column="Person1Id" type="Int64" />
      <key-property name="Person2Id" column="Person2Id" type="Int64" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: LdbcIc9.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace LdbcSnb;

public static class LdbcIc9Query
{
    private const string Hql = """
        select p.Id as OtherPersonId,
               p.FirstName as OtherPersonFirstName,
               p.LastName as OtherPersonLastName,
               m.Id as MessageId,
               coalesce(m.Content, m.ImageFile) as MessageContent,
               m.CreationDate as MessageCreationDate
        from Message m, Person p
        where p.Id = m.CreatorPersonId
          and m.CreationDate < :maxDate
          and p.Id <> :personId
          and (p.Id in (select k1.Person2Id
                        from Person_knows_Person k1
                        where k1.Person1Id = :personId)
               or p.Id in (select k3.Person2Id
                           from Person_knows_Person k2, Person_knows_Person k3
                           where k3.Person1Id = k2.Person2Id
                             and k2.Person1Id = :personId))
        order by m.CreationDate desc, m.Id asc
        """;

    public static IQuery LdbcIc9(ISession session, long personId, DateTime maxDate)
    {
        return session.CreateQuery(Hql)
            .SetInt64("personId", personId)
            .SetDateTime("maxDate", maxDate)
            .SetMaxResults(20);
    }
}
```

FILE: LdbcIc9.hql | HqlQuery
```
select p.Id as OtherPersonId,
       p.FirstName as OtherPersonFirstName,
       p.LastName as OtherPersonLastName,
       m.Id as MessageId,
       coalesce(m.Content, m.ImageFile) as MessageContent,
       m.CreationDate as MessageCreationDate
from Message m, Person p
where p.Id = m.CreatorPersonId
  and m.CreationDate < :maxDate
  and p.Id <> :personId
  and (p.Id in (select k1.Person2Id
                from Person_knows_Person k1
                where k1.Person1Id = :personId)
       or p.Id in (select k3.Person2Id
                   from Person_knows_Person k2, Person_knows_Person k3
                   where k3.Person1Id = k2.Person2Id
                     and k2.Person1Id = :personId))
order by m.CreationDate desc, m.Id asc
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Supplied by the interface, not used for the translation: the user's email address (value omitted here because it is marked private)",
    "Supplied by the interface, not used for the translation: environment details (working directory, platform, shell, OS version, current date) and general agent instructions, including a note on the model's writing speed",
    "Supplied by the interface, used only to fill in the model field of this report: the model name and ID"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate alone.",
    "Person.Birthday is changed from DateOnly to DateTime and mapped with the NHibernate type Date, because I was not certain that NHibernate 5.7.0 maps DateOnly without a custom type. The column stays DATE and the query does not read it.",
    "TOP (20) is expressed with SetMaxResults(20) in the query method, so LdbcIc9.hql alone does not contain the row limit.",
    "The inner joins are written as HQL theta joins (comma-separated entities with the join condition in the where clause), which is equivalent. The aliases of the second subquery are renamed to k2 and k3 so that no alias repeats.",
    "personId is declared as long, matching the BIGINT columns.",
    "maxDate is bound with SetDateTime, which this dialect is expected to send as datetime2, while Dapper by default sends a DateTime as datetime, rounded to 1/300 second. The results can differ only if maxDate has a fractional second and a message was created within a few milliseconds of it; for whole-second values they are the same.",
    "Foreign keys are kept as scalar properties, as in the input, and no associations are mapped.",
    "Person_knows_Person is mapped with an embedded composite-id over Person1Id and Person2Id, so the class overrides Equals and GetHashCode.",
    "The identifiers use the assigned generator, because the tables have no identity columns.",
    "The static class is named LdbcIc9Query because a C# class cannot contain a method with its own name; the method is named LdbcIc9."
  ]
}
```