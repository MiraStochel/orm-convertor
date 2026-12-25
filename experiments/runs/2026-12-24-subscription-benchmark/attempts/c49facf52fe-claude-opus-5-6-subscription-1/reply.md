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

FILE: LdbcIs1.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIs1Query
{
    private const string Hql = @"
select p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed,
       p.LocationCityId as CityId, p.Gender, p.CreationDate
from Person as p
where p.Id = :personId";

    public static IQuery LdbcIs1(ISession session, long personId)
    {
        return session.CreateQuery(Hql)
            .SetInt64("personId", personId);
    }
}
```

FILE: LdbcIs1.hql | HqlQuery
```sql
select p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed,
       p.LocationCityId as CityId, p.Gender, p.CreationDate
from Person as p
where p.Id = :personId
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied a system prompt with environment details (working directory, operating system, shell, current date, model name) and general instructions, including one about time estimates; only the model name was used, for this report."
  ],
  "assumptions": [
    "Person.Birthday is declared as DateTime instead of DateOnly and mapped with the NHibernate type Date: I was not certain that NHibernate 5.7.0 has a built-in mapping for DateOnly, and the caller registers no user type. The query returns the same calendar date as a DateTime at midnight.",
    "The parameter personId is typed long because it is compared with the BIGINT column Id; an int argument converts implicitly.",
    "The identifier uses the generator 'assigned', because the column Id is not an identity column.",
    "CreationDate is mapped with the NHibernate type DateTime, which on this dialect corresponds to datetime2 and keeps the milliseconds of the DATETIME2(3) column.",
    "The VARCHAR columns are mapped as AnsiString and the NVARCHAR columns as String.",
    "The static class is named LdbcIs1Query because a C# class cannot contain a method with its own name; the method keeps the query name LdbcIs1.",
    "The caller's build supplies the assembly name in the mapping document; the document names only the namespace LdbcSnb.",
    "The code was neither compiled nor run."
  ]
}
```