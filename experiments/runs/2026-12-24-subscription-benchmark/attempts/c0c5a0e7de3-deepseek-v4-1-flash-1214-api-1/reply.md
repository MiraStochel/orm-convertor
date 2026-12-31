FILE: Users.cs | CSharpEntity
```csharp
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
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Sede.Users" table="Users" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Reputation" column="Reputation" type="Int32" />
    <property name="CreationDate" column="CreationDate" type="DateTime" />
    <property name="DisplayName" column="DisplayName" type="String" length="40" />
    <property name="LastAccessDate" column="LastAccessDate" type="DateTime" />
    <property name="WebsiteUrl" column="WebsiteUrl" type="String" length="200" />
    <property name="Location" column="Location" type="String" length="100" />
    <property name="AboutMe" column="AboutMe" type="StringClob" />
    <property name="Views" column="Views" type="Int32" />
    <property name="UpVotes" column="UpVotes" type="Int32" />
    <property name="DownVotes" column="DownVotes" type="Int32" />
    <property name="ProfileImageUrl" column="ProfileImageUrl" type="String" length="200" />
    <property name="EmailHash" column="EmailHash" type="AnsiString" length="32" />
    <property name="AccountId" column="AccountId" type="Int32" />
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
        return session.CreateSQLQuery("SELECT count(*) count_min_rep FROM {{schema}}.users WHERE reputation = '1'")
            .AddScalar("count_min_rep", NHibernateUtil.Int32);
    }
}
```

FILE: Sede664978.sql | SqlQuery
```sql
SELECT count(*) count_min_rep
FROM {{schema}}.users
WHERE reputation = '1'
```

REPORT:
```json
{
  "model": "OpenAI API assistant (exact model version not provided in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table has no identity column, so the mapped identifier uses NHibernate's assigned generator.",
    "Column types and lengths are taken from the supplied SQL Server DDL; AboutMe is mapped as a string CLOB for NVARCHAR(MAX), and EmailHash as an ANSI string for VARCHAR(32).",
    "Native SQL is used for the query so that the original T-SQL comparison, count semantics, column alias, and SQL Server count result type are preserved; the result is explicitly typed as Int32.",
    "The {{schema}} placeholder is retained literally in the mapping and SQL so the caller can substitute the real schema before compilation."
  ]
}
```