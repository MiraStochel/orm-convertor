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

FILE: Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">

  <class name="Person" table="{{schema}}.Person">

    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>

    <property name="FirstName" column="FirstName" type="String" length="80" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="80" not-null="true" />
    <property name="Gender" column="Gender" type="String" length="10" not-null="true" />
    <property name="Birthday" column="Birthday" type="Date" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="String" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="String" length="40" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" type="Int64" not-null="true" />

  </class>

</hibernate-mapping>
```

FILE: LdbcIs1.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIs1
{
    private const string Hql =
        "select p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed, p.LocationCityId, p.Gender, p.CreationDate " +
        "from Person p " +
        "where p.Id = :personId";

    public static IQuery LdbcIs1(ISession session, int personId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("personId", personId);
    }
}
```

FILE: LdbcIs1.hql | HqlQuery
```hql
select p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed, p.LocationCityId, p.Gender, p.CreationDate from Person p where p.Id = :personId
```

REPORT:

```json
{
  "model": "Claude Opus 4 (claude-opus-4-1)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input is LdbcSnb, so the entity class and the query class are both declared in namespace LdbcSnb (the query file needs no using for it).",
    "The input names the query LdbcIs1 but not a containing class, so the public static class is named LdbcIs1 and holds the single public static method LdbcIs1(ISession, int).",
    "NHibernate 5.7 has no built-in basic type for System.DateOnly, and no user type may be registered by the answer, so the Birthday property is mapped with the built-in Date type (SQL date). The HQL projection therefore materialises that column as System.DateTime rather than DateOnly; the values and the column position are unchanged, only the CLR type of that one element differs from the Dapper result.",
    "Person.Id is a plain BIGINT with no IDENTITY in the DDL, so the identifier is mapped with the assigned generator; this affects writes only, not the read projection.",
    "The alias CityId of the source SQL is not expressible as a select-list alias in HQL, so the projection lists LocationCityId in the position where the source lists CityId; the column order of the result array is exactly the one the caller reads.",
    "CreationDate (DATETIME2(3)) is mapped with the built-in DateTime type, which reads DATETIME2 values as System.DateTime, as Dapper does.",
    "The schema qualifier is written into the mapping as table=\"{{schema}}.Person\"; the HQL names only the entity, so no schema appears in the query text. With hbm2ddl.keywords=none no reserved word is quoted, and none of the table or column names is a reserved word.",
    "Class resolution relies on the root namespace attribute (namespace=\"LdbcSnb\") together with <class name=\"Person\">; no assembly attribute is written, as the rules require.",
    "The personId argument is passed as int and bound with SetParameter(\"personId\", personId); SQL Server implicitly converts the int parameter to the BIGINT column, so the returned rows are the same.",
    "The query is written as HQL over session.CreateQuery (role CSharpQuery plus an .hql file) rather than as a native SQL query or a LINQ query, because it is a scalar projection read from a single table."
  ]
}
```