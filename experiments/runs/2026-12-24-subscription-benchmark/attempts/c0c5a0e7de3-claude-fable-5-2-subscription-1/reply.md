FILE: Users.cs | CSharpEntity
```csharp
using System;

namespace Sede;

public class Users
{
    public virtual int Id { get; set; }

    public virtual int? Reputation { get; set; }

    public virtual DateTime? CreationDate { get; set; }

    public virtual string? DisplayName { get; set; }

    public virtual DateTime? LastAccessDate { get; set; }

    public virtual string? WebsiteUrl { get; set; }

    public virtual string? Location { get; set; }

    public virtual string? AboutMe { get; set; }

    public virtual int? Views { get; set; }

    public virtual int? UpVotes { get; set; }

    public virtual int? DownVotes { get; set; }

    public virtual string? ProfileImageUrl { get; set; }

    public virtual string? EmailHash { get; set; }

    public virtual int? AccountId { get; set; }
}
```

FILE: Users.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Sede" auto-import="true">
  <class name="Users" table="Users" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Reputation" column="Reputation" type="Int32" not-null="false" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="false" />
    <property name="DisplayName" column="DisplayName" type="String" length="40" not-null="false" />
    <property name="LastAccessDate" column="LastAccessDate" type="DateTime" not-null="false" />
    <property name="WebsiteUrl" column="WebsiteUrl" type="String" length="200" not-null="false" />
    <property name="Location" column="Location" type="String" length="100" not-null="false" />
    <property name="AboutMe" column="AboutMe" type="StringClob" not-null="false" />
    <property name="Views" column="Views" type="Int32" not-null="false" />
    <property name="UpVotes" column="UpVotes" type="Int32" not-null="false" />
    <property name="DownVotes" column="DownVotes" type="Int32" not-null="false" />
    <property name="ProfileImageUrl" column="ProfileImageUrl" type="String" length="200" not-null="false" />
    <property name="EmailHash" column="EmailHash" type="AnsiString" length="32" not-null="false" />
    <property name="AccountId" column="AccountId" type="Int32" not-null="false" />
  </class>
</hibernate-mapping>
```

FILE: Sede664978.cs | CSharpQuery
```csharp
using NHibernate;

namespace Sede;

public static class Sede664978Query
{
    public static IQuery Sede664978(ISession session)
    {
        const string hql = "select cast(count(*) as int) from Users u where u.Reputation = 1";
        return session.CreateQuery(hql);
    }
}
```

FILE: Sede664978.hql | HqlQuery
```hql
select cast(count(*) as int) from Users u where u.Reputation = 1
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context note with the user's account e-mail address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The source predicate reputation = '1' compares an INT column with a string literal, which SQL Server converts to the integer 1; the HQL therefore compares Reputation with the integer literal 1.",
    "T-SQL count(*) returns INT, while HQL count(*) returns a 64-bit value; the HQL casts the count to int so that count_min_rep comes back as Int32, as in the source.",
    "The query selects a single value, so NHibernate returns each row as that scalar value (count_min_rep) and not as an object array; the single field is in the required position.",
    "The static class holding the query method is named Sede664978Query, because C# does not allow a method to carry the name of its enclosing type; the method itself is named Sede664978.",
    "The table is mapped as Users in the schema {{schema}}; the source writes users in lower case, which is the same table under the case-insensitive collation.",
    "Id is mapped with the generator 'assigned' because the column is a plain INT primary key without IDENTITY.",
    "AboutMe (NVARCHAR(MAX)) is mapped as StringClob and EmailHash (VARCHAR(32)) as AnsiString; the DATETIME columns are mapped with the NHibernate type DateTime. None of these columns takes part in the query.",
    "No code was compiled or run; the translation is untested."
  ]
}
```