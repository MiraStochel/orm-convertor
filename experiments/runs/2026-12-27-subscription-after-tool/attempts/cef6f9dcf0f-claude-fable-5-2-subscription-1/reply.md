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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Sede">
    <class name="Users" table="Users" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="Reputation" not-null="false" type="Int32" />
        <property name="CreationDate" type="DateTime">
            <column name="CreationDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="DisplayName" not-null="false" type="String" length="40" />
        <property name="LastAccessDate" type="DateTime">
            <column name="LastAccessDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="WebsiteUrl" not-null="false" type="String" length="200" />
        <property name="Location" not-null="false" type="String" length="100" />
        <property name="AboutMe" not-null="false" type="String" />
        <property name="Views" not-null="false" type="Int32" />
        <property name="UpVotes" not-null="false" type="Int32" />
        <property name="DownVotes" not-null="false" type="Int32" />
        <property name="ProfileImageUrl" not-null="false" type="String" length="200" />
        <property name="EmailHash" not-null="false" type="AnsiString" length="32" />
        <property name="AccountId" not-null="false" type="Int32" />
    </class>
</hibernate-mapping>
```

FILE: Sede664978Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Sede;

public static class Sede664978Query
{
public static IQuery Sede664978(ISession session)
{
    return session.CreateQuery(
        """
        select count(*) as count_min_rep
        from Users users
        where users.Reputation = '1'
        """);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select count(*) as count_min_rep
from Users users
where users.Reputation = '1'
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (Users): Table name 'Users' supplied by the database catalog.",
    "Supplied (Users): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Users.Id): Database type Integer supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.Reputation): Database type Integer supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.Reputation): Nullability (NULL) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.CreationDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.DisplayName): Database type VarChar supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.DisplayName): Length 40 supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.DisplayName): Nullability (NULL) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.LastAccessDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.LastAccessDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.LastAccessDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.WebsiteUrl): Database type VarChar supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.WebsiteUrl): Length 200 supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.WebsiteUrl): Nullability (NULL) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.Location): Database type VarChar supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.Location): Length 100 supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.Location): Nullability (NULL) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.AboutMe): Database type VarChar supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.AboutMe): Nullability (NULL) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.Views): Database type Integer supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.Views): Nullability (NULL) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.UpVotes): Database type Integer supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.UpVotes): Nullability (NULL) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.DownVotes): Database type Integer supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.DownVotes): Nullability (NULL) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.ProfileImageUrl): Database type VarChar supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.ProfileImageUrl): Length 200 supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.ProfileImageUrl): Nullability (NULL) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.EmailHash): Database type VarChar supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.EmailHash): Length 32 supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.EmailHash): Nullability (NULL) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.AccountId): Database type Integer supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.AccountId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users): Primary key (Id) supplied by the database catalog from '{{schema}}.Users'.",
    "Omitted (query Sede664978, unit Sede664978.sql, artifact CSharpLinqQuery): COUNT is projected without a grouping, and NHibernate 5.7.0 has no chain measured to answer with the one row of such a query over no rows, so the query has no LINQ form and the HQL form stands alone."
  ]
}
```
