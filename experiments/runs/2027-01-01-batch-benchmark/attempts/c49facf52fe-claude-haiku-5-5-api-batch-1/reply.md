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
using NHibernate.SqlTypes;
using NHibernate.UserTypes;

namespace LdbcSnb;

public class DateOnlyUserType : IUserType
{
    public System.Type ReturnedType => typeof(DateOnly);

    public SqlType[] SqlTypes => new[] { new SqlType(DbType.Date) };

    public bool IsMutable => false;

    public object? NullSafeGet(DbDataReader rs, string[] names, object owner)
    {
        int ordinal = rs.GetOrdinal(names[0]);
        if (rs.IsDBNull(ordinal))
        {
            return null;
        }
        return DateOnly.FromDateTime(rs.GetDateTime(ordinal));
    }

    public void NullSafeSet(DbCommand cmd, object? value, int index)
    {
        var parameter = (DbParameter)cmd.Parameters[index];
        parameter.Value = value is DateOnly date
            ? (object)date.ToDateTime(TimeOnly.MinValue)
            : DBNull.Value;
    }

    public object? DeepCopy(object? value) => value;

    public object? Replace(object? original, object? target, object? owner) => original;

    public object? Assemble(object? cached, object? owner) => cached;

    public object? Disassemble(object? value) => value;

    public new bool Equals(object? x, object? y) => object.Equals(x, y);

    public int GetHashCode(object? x) => x?.GetHashCode() ?? 0;
}
```

FILE: Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id" type="long">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="string" length="80" not-null="true" />
    <property name="LastName" column="LastName" type="string" length="80" not-null="true" />
    <property name="Gender" column="Gender" type="string" length="10" not-null="true" />
    <property name="Birthday" column="Birthday" type="LdbcSnb.DateOnlyUserType" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="string" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="string" length="40" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" type="long" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: LdbcIs1.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIs1Queries
{
    public static IQuery LdbcIs1(ISession session, long personId)
    {
        const string hql = """
            select p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed,
                   p.LocationCityId, p.Gender, p.CreationDate
            from Person p
            where p.Id = :personId
            """;
        return session.CreateQuery(hql).SetParameter("personId", personId);
    }
}
```

FILE: LdbcIs1.hql | HqlQuery
```text
select p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed,
       p.LocationCityId, p.Gender, p.CreationDate
from Person p
where p.Id = :personId
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Birthday is DateOnly, which NHibernate 5.7 does not map natively. It is mapped through DateOnlyUserType (an IUserType over SQL DATE), referenced in the mapping by its type name without an assembly part. I assume NHibernate resolves that name in the caller's assembly. DateOnlyUserType is a helper class, not an entity; it is placed in a CSharpEntity file because the role list offers no other role for C# code.",
    "The type mapping for DateOnlyUserType follows the classic IUserType signatures (DbDataReader, DbCommand, no session parameter) of NHibernate 5.x.",
    "The query holder class is named LdbcIs1Queries because a class cannot contain a method of its own name; the method is LdbcIs1, as the query name requires.",
    "The query is written in HQL, so no SqlQuery file and no LINQ file are produced. The HQL text is embedded as a raw string literal in LdbcIs1.cs and also given in LdbcIs1.hql.",
    "The HQL entity name Person resolves through the default auto-import of the unqualified class name.",
    "CreationDate is mapped with type DateTime; the DATETIME2(3) column is read into DateTime, so no sql-type is written.",
    "Id uses the assigned generator, since the translation only reads rows and creates no Person.",
    "Property length attributes and not-null flags reflect the column definitions. They affect only DDL, which the caller does not run.",
    "The entity keeps the default initializers of the input (empty strings for the string properties).",
    "The class name in the mapping is LdbcSnb.Person with no assembly attribute on the root, as the caller's build supplies the assembly name.",
    "The mapping file is one document, Person.hbm.xml, covering the single entity.",
    "The input's column-name comparison, collations and the ANSI settings of the session do not change the result of a query that filters on the integer key and projects columns."
  ]
}
```