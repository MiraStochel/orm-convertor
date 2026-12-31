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

FILE: Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Person" schema="{{schema}}" table="Person">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" not-null="true" length="80" />
    <property name="LastName" column="LastName" not-null="true" length="80" />
    <property name="Gender" column="Gender" not-null="true" length="10" />
    <property name="Birthday" column="Birthday" not-null="true" />
    <property name="CreationDate" column="CreationDate" not-null="true" />
    <property name="LocationIp" column="LocationIp" not-null="true" length="40" />
    <property name="BrowserUsed" column="BrowserUsed" not-null="true" length="40" />
    <property name="LocationCityId" column="LocationCityId" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: LdbcIs1.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIs1Query
{
    public static IQuery LdbcIs1(ISession session, int personId)
    {
        const string hql = """
            select p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed,
                   p.LocationCityId as CityId, p.Gender, p.CreationDate
            from LdbcSnb.Person p
            where p.Id = :personId
            """;

        return session.CreateQuery(hql)
            .SetParameter("personId", personId);
    }
}
```

FILE: LdbcIs1.hql | HqlQuery
```hql
select p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed,
       p.LocationCityId as CityId, p.Gender, p.CreationDate
from LdbcSnb.Person p
where p.Id = :personId
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The personId argument is a C# int, as specified by the caller, and is bound as an Int32 parameter; SQL Server promotes it for comparison with the BIGINT Id column.",
    "NHibernate 5.7.0 natively maps DateOnly to SQL date and infers property mapping types from the CLR properties.",
    "The query is expressed in HQL so each projected row is returned as an object array in the listed field order, with the CityId alias preserved."
  ]
}
```