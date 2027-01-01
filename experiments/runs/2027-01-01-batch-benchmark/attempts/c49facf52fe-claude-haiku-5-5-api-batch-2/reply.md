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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
  <class name="Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="String" length="80" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="80" not-null="true" />
    <property name="Gender" column="Gender" type="AnsiString" length="10" not-null="true" />
    <property name="Birthday" column="Birthday" not-null="true" />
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

public static class LdbcIs1Queries
{
    private const string Hql =
        "select p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed, " +
        "p.LocationCityId as CityId, p.Gender, p.CreationDate " +
        "from Person as p where p.Id = :personId";

    public static IQuery LdbcIs1(ISession session, long personId)
    {
        return session.CreateQuery(Hql)
            .SetInt64("personId", personId);
    }
}
```

FILE: LdbcIs1.hql | HqlQuery
```hql
select p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed, p.LocationCityId as CityId, p.Gender, p.CreationDate from Person as p where p.Id = :personId
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is written in HQL (LdbcIs1.hql with the same text embedded in the C# method), not as LINQ or native SQL, so no SqlQuery file is produced.",
    "The entity name in HQL is Person; the mapping's namespace attribute plus default auto-import make the short name resolve.",
    "The method's personId parameter is typed long, matching the BIGINT key and the Id property; it is bound with SetInt64.",
    "The projection returns an object[] per row in the order FirstName, LastName, Birthday, LocationIp, BrowserUsed, CityId, Gender, CreationDate, as the source requires.",
    "The root hibernate-mapping element has no assembly attribute, as required; only the namespace attribute is set.",
    "The Birthday property has no explicit type attribute and relies on NHibernate's default mapping for DateOnly (NHibernate 5.7 is assumed to provide a DateOnly type mapping to a SQL DATE column).",
    "VARCHAR columns (Gender, LocationIp, BrowserUsed) are mapped as AnsiString, and NVARCHAR columns as String; CreationDate is mapped as DateTime and BIGINT columns as Int64.",
    "The Id is assigned by the application (generator class assigned), since the source defines no generator and the table has no identity.",
    "Column names equal property names, and no column name is a reserved word that needs quoting, so hbm2ddl.keywords = none causes no problem.",
    "The query class is named LdbcIs1Queries because a C# class cannot share its name with the method it holds.",
    "Entity properties are declared virtual with the source's default initializers kept, so that NHibernate can create proxies and the entity stays close to the input."
  ]
}
```