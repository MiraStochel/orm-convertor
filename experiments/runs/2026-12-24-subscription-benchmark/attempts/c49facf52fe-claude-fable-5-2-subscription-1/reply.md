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
    public static IQuery LdbcIs1(ISession session, long personId)
    {
        const string hql =
            "select p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed, " +
            "p.LocationCityId as CityId, p.Gender, p.CreationDate " +
            "from Person p " +
            "where p.Id = :personId";

        IQuery query = session.CreateQuery(hql);
        query.SetInt64("personId", personId);
        return query;
    }
}
```

FILE: LdbcIs1.hql | HqlQuery
```hql
select p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed, p.LocationCityId as CityId, p.Gender, p.CreationDate
from Person p
where p.Id = :personId
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system reminder holding the e-mail address of the user's account; it was ignored and is not used anywhere in the translation.",
    "The interface supplied a description of its environment (working directory, platform, shell, operating system version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Person.Birthday is declared as System.DateTime instead of System.DateOnly and mapped with the NHibernate type Date, because I could not confirm from memory that NHibernate 5.7.0 maps System.DateOnly without a user type. The query therefore returns Birthday as a DateTime at midnight with the same calendar date; the caller is assumed to compare it as a date.",
    "CreationDate is mapped with the NHibernate type DateTime, which MsSql2012Dialect reads from DATETIME2 without cutting the milliseconds, and comes back with DateTimeKind.Unspecified.",
    "The parameter personId is declared as long, because Person.Id is BIGINT; an int argument converts implicitly.",
    "The static class is named LdbcIs1Query, because a C# class cannot have a member with its own name; the method is named LdbcIs1 as required.",
    "The HQL select clause keeps the alias CityId for p.LocationCityId; each row is an object array in the order FirstName, LastName, Birthday, LocationIp, BrowserUsed, CityId, Gender, CreationDate.",
    "Schema, table and column names are written without quoting, as in the source SQL; none is a reserved word in T-SQL, and the schema placeholder {{schema}} is assumed to be replaced by an identifier that needs no quoting, as the unquoted source SQL already assumes.",
    "The VARCHAR columns are mapped as AnsiString and the NVARCHAR columns as String; the binary collations of the columns do not affect this query, which filters only on the numeric key.",
    "The identifier uses the generator assigned, because the table has no identity column and the translation writes nothing."
  ]
}
```