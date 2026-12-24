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
        return obj is Person_knows_Person other
            && other.Person1Id == Person1Id
            && other.Person2Id == Person2Id;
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb" schema="{{schema}}">

  <class name="Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" length="40" not-null="true" />
    <property name="Content" column="Content" type="String" length="2000" not-null="false" />
    <property name="ImageFile" column="ImageFile" type="AnsiString" length="256" not-null="false" />
    <property name="Length" column="Length" type="Int32" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" type="Int64" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" type="Int64" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" type="Int64" not-null="false" />
    <property name="RootPostId" column="RootPostId" type="Int64" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" type="Int64" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" type="AnsiString" length="40" not-null="false" />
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
    public static IQuery LdbcIc9(ISession session, long personId, DateTime maxDate)
    {
        const string hql = @"select p.Id as OtherPersonId, p.FirstName as OtherPersonFirstName, p.LastName as OtherPersonLastName,
       m.Id as MessageId, coalesce(m.Content, m.ImageFile) as MessageContent,
       m.CreationDate as MessageCreationDate
from Message m, Person p
where p.Id = m.CreatorPersonId
  and m.CreationDate < :maxDate
  and p.Id <> :personId
  and (p.Id in (select k0.Person2Id from Person_knows_Person k0 where k0.Person1Id = :personId)
       or p.Id in (select k2.Person2Id from Person_knows_Person k1, Person_knows_Person k2
                   where k2.Person1Id = k1.Person2Id and k1.Person1Id = :personId))
order by m.CreationDate desc, m.Id asc
take 20";

        return session.CreateQuery(hql)
            .SetInt64("personId", personId)
            .SetDateTime("maxDate", maxDate);
    }
}
```

FILE: LdbcIc9.hql | HqlQuery
```hql
select p.Id as OtherPersonId, p.FirstName as OtherPersonFirstName, p.LastName as OtherPersonLastName,
       m.Id as MessageId, coalesce(m.Content, m.ImageFile) as MessageContent,
       m.CreationDate as MessageCreationDate
from Message m, Person p
where p.Id = m.CreatorPersonId
  and m.CreationDate < :maxDate
  and p.Id <> :personId
  and (p.Id in (select k0.Person2Id from Person_knows_Person k0 where k0.Person1Id = :personId)
       or p.Id in (select k2.Person2Id from Person_knows_Person k1, Person_knows_Person k2
                   where k2.Person1Id = k1.Person2Id and k1.Person1Id = :personId))
order by m.CreationDate desc, m.Id asc
take 20
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface containing the user's e-mail address (ignored; not used in the translation)",
    "An environment description supplied by the interface: working directory, platform, shell, OS version, current date, model identity (ignored except for naming the model in this report)"
  ],
  "assumptions": [
    "NHibernate 5.x is assumed to have no built-in mapping type for System.DateOnly, so Person.Birthday is declared as DateTime and mapped with the NHibernate type 'Date' (column DATE); the property name is unchanged and the query does not use it.",
    "The entity classes keep the scalar foreign-key properties of the input (no associations); the inner join Message-Person and the self-join of Person_knows_Person are therefore written as theta joins (from A a, B b where ...), which are equivalent to the inner joins of the source.",
    "Person_knows_Person is mapped with an embedded composite-id (Person1Id, Person2Id) matching the primary key; the class additionally overrides Equals and GetHashCode, as NHibernate expects for composite identifiers.",
    "TOP (20) is expressed by the HQL clause 'take 20', which the MsSql2012Dialect renders as TOP when there is no offset; the ordering (CreationDate desc, Id asc) is total, so the same 20 rows are chosen.",
    "personId is declared as long (the columns are BIGINT); maxDate is declared as DateTime and bound with SetDateTime, which the driver sends as datetime2. If the source caller binds maxDate through Dapper's default DbType.DateTime (legacy datetime, 1/300 s rounding), results could differ only for maxDate values with a millisecond part that is not exactly representable in datetime and rows lying within that rounding window.",
    "VARCHAR columns are mapped as AnsiString and NVARCHAR columns as String; identifiers are not quoted because none of the table or column names is a T-SQL reserved word.",
    "The schema placeholder {{schema}} is written unquoted on the hibernate-mapping root and on every class element, as the source SQL also uses it unquoted.",
    "The mapping document has no assembly attribute; the unqualified class names are resolved through namespace=\"LdbcSnb\" and the assembly name supplied by the caller's build.",
    "The static class holding the query method is named LdbcIc9Query because a C# member cannot carry the name of its enclosing type; the method itself is named LdbcIc9.",
    "Each C# file carries 'using System;' explicitly in case the implicit usings are not applied to it.",
    "Select aliases in the HQL (as OtherPersonId, ...) are informational only; rows are returned as object arrays in the required field order."
  ]
}
```