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

FILE: DateOnlyUserType.cs | CSharpEntity
```csharp
using System.Data;
using System.Data.Common;
using NHibernate.Engine;
using NHibernate.SqlTypes;
using NHibernate.UserTypes;

namespace LdbcSnb;

public class DateOnlyUserType : IUserType
{
    private static readonly SqlType[] SqlTypeArray = new SqlType[] { new SqlType(DbType.Date) };

    public SqlType[] SqlTypes => SqlTypeArray;

    public Type ReturnedType => typeof(DateOnly);

    public bool IsMutable => false;

    public object? NullSafeGet(DbDataReader rs, string[] names, ISessionImplementor session, object owner)
    {
        object value = rs[names[0]];
        if (value is null || value is DBNull)
        {
            return null;
        }

        return DateOnly.FromDateTime(Convert.ToDateTime(value));
    }

    public void NullSafeSet(DbCommand cmd, object? value, int index, ISessionImplementor session)
    {
        DbParameter parameter = (DbParameter)cmd.Parameters[index];
        parameter.Value = value is DateOnly date
            ? (object)date.ToDateTime(TimeOnly.MinValue)
            : DBNull.Value;
    }

    public object? DeepCopy(object? value) => value;

    public object? Disassemble(object? value) => value;

    public object? Assemble(object? cached, object owner) => cached;

    public object? Replace(object? original, object? target, object owner) => original;

    public new bool Equals(object? x, object? y) => object.Equals(x, y);

    public int GetHashCode(object? x) => x?.GetHashCode() ?? 0;
}
```

FILE: Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="String" length="80" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="80" not-null="true" />
    <property name="Gender" column="Gender" type="AnsiString" length="10" not-null="true" />
    <property name="Birthday" column="Birthday" type="LdbcSnb.DateOnlyUserType" not-null="true" />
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
    private const string Hql =
        "select p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed, p.LocationCityId, p.Gender, p.CreationDate from Person p where p.Id = :personId";

    public static IQuery LdbcIs1(ISession session, long personId)
    {
        return session.CreateQuery(Hql)
            .SetInt64("personId", personId);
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
  "model": "Claude (Anthropic large language model; exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "NHibernate 5.7 has no native DateOnly type, so Person.Birthday (DateOnly) is mapped through a public IUserType implementation, DateOnlyUserType, which reads and writes a DATE column via DbType.Date. The type is referenced by its unqualified full name in the mapping, relying on NHibernate resolving it from the caller's loaded assemblies; no assembly name is written, and the caller registers nothing.",
    "DateOnlyUserType is placed in a file with role CSharpEntity because the role list has no other fitting role; it is not an entity and carries its own using directives for System.Data, System.Data.Common, NHibernate.Engine, NHibernate.SqlTypes and NHibernate.UserTypes. System is implicit and not repeated.",
    "The mapping's class name 'LdbcSnb.Person' and type name 'LdbcSnb.DateOnlyUserType' have no assembly part, because the root element carries no assembly attribute.",
    "The query class is named LdbcIs1Query, not LdbcIs1, because a type may not contain a member with its own name and the method must be named LdbcIs1 after the query.",
    "The query is written in HQL, so no LINQ form and no SqlQuery file exist. The HQL entity name is the unqualified class name 'Person' (auto-import default). The select clause lists the fields in the required order, so each row is an object array; no HQL aliases are used, and 'CityId' exists only as the name in the contract, not as a clause alias.",
    "Id uses the 'assigned' generator because the value is supplied by the caller and the table has no identity.",
    "VARCHAR columns (Gender, LocationIp, BrowserUsed) map to AnsiString; NVARCHAR columns map to String; DATE maps via the user type; DATETIME2(3) CreationDate maps to DateTime, which NHibernate reads without changing the value. Lengths follow the column definitions.",
    "Birthday is read as DateOnly from the DATE value and written as midnight of that date; the process runs in UTC, so no time-zone shift applies.",
    "Entity properties are public virtual with no attributes, and the entity is not sealed so that NHibernate proxies can be created; default lazy loading is kept.",
    "The translation was not compiled or run against a database; the correctness of the user-type name resolution and of the IUserType member signatures for NHibernate 5.7 is based on my knowledge of that API."
  ]
}
```