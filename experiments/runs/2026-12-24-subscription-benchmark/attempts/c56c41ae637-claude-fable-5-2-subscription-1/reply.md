FILE: Message.cs | CSharpEntity
```csharp
using System;

namespace LdbcSnb;

public class Message
{
    public virtual long Id { get; set; }

    public virtual DateTime CreationDate { get; set; }

    public virtual string LocationIp { get; set; } = "";

    public virtual string BrowserUsed { get; set; } = "";

    public virtual string? Content { get; set; }

    public virtual string? ImageFile { get; set; }

    public virtual int Length { get; set; }

    public virtual long CreatorPersonId { get; set; }

    public virtual long LocationCountryId { get; set; }

    public virtual long? ParentMessageId { get; set; }

    public virtual long RootPostId { get; set; }

    public virtual long ContainerForumId { get; set; }

    public virtual string? RootPostLanguage { get; set; }
}
```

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

FILE: Person_likes_Message.cs | CSharpEntity
```csharp
using System;

namespace LdbcSnb;

public class Person_likes_Message
{
    public virtual long PersonId { get; set; }

    public virtual long MessageId { get; set; }

    public virtual DateTime CreationDate { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is Person_likes_Message other
            && PersonId == other.PersonId
            && MessageId == other.MessageId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PersonId, MessageId);
    }
}
```

FILE: Place.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class Place
{
    public virtual long Id { get; set; }

    public virtual string Name { get; set; } = "";

    public virtual string Url { get; set; } = "";

    public virtual string Type { get; set; } = "";

    public virtual long? PartOfPlaceId { get; set; }
}
```

FILE: LdbcSnb.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">

  <class name="Message" table="`Message`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="`CreationDate`" type="DateTime" not-null="true" />
    <property name="LocationIp" column="`LocationIp`" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="`BrowserUsed`" type="AnsiString" length="40" not-null="true" />
    <property name="Content" column="`Content`" type="String" length="2000" not-null="false" />
    <property name="ImageFile" column="`ImageFile`" type="AnsiString" length="256" not-null="false" />
    <property name="Length" column="`Length`" type="Int32" not-null="true" />
    <property name="CreatorPersonId" column="`CreatorPersonId`" type="Int64" not-null="true" />
    <property name="LocationCountryId" column="`LocationCountryId`" type="Int64" not-null="true" />
    <property name="ParentMessageId" column="`ParentMessageId`" type="Int64" not-null="false" />
    <property name="RootPostId" column="`RootPostId`" type="Int64" not-null="true" />
    <property name="ContainerForumId" column="`ContainerForumId`" type="Int64" not-null="true" />
    <property name="RootPostLanguage" column="`RootPostLanguage`" type="AnsiString" length="40" not-null="false" />
  </class>

  <class name="Person" table="`Person`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="`FirstName`" type="String" length="80" not-null="true" />
    <property name="LastName" column="`LastName`" type="String" length="80" not-null="true" />
    <property name="Gender" column="`Gender`" type="AnsiString" length="10" not-null="true" />
    <property name="Birthday" column="`Birthday`" type="Date" not-null="true" />
    <property name="CreationDate" column="`CreationDate`" type="DateTime" not-null="true" />
    <property name="LocationIp" column="`LocationIp`" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="`BrowserUsed`" type="AnsiString" length="40" not-null="true" />
    <property name="LocationCityId" column="`LocationCityId`" type="Int64" not-null="true" />
  </class>

  <class name="Person_likes_Message" table="`Person_likes_Message`" schema="{{schema}}">
    <composite-id>
      <key-property name="PersonId" column="`PersonId`" type="Int64" />
      <key-property name="MessageId" column="`MessageId`" type="Int64" />
    </composite-id>
    <property name="CreationDate" column="`CreationDate`" type="DateTime" not-null="true" />
  </class>

  <class name="Place" table="`Place`" schema="{{schema}}">
    <id name="Id" column="`Id`" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="256" not-null="true" />
    <property name="Url" column="`Url`" type="String" length="256" not-null="true" />
    <property name="Type" column="`Type`" type="AnsiString" length="12" not-null="true" />
    <property name="PartOfPlaceId" column="`PartOfPlaceId`" type="Int64" not-null="false" />
  </class>

</hibernate-mapping>
```

FILE: LdbcBi13.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace LdbcSnb;

public static class LdbcBi13Query
{
    private const string Sql = """
        WITH Zombie AS (
            SELECT zp.Id AS ZombieId
            FROM {{schema}}.Person AS zp
            JOIN {{schema}}.Place AS zci ON zci.Id = zp.LocationCityId
            JOIN {{schema}}.Place AS zco ON zco.Id = zci.PartOfPlaceId
            LEFT JOIN {{schema}}.Message AS zm ON zm.CreatorPersonId = zp.Id AND zm.CreationDate < :endDate
            WHERE zco.Name = :country AND zp.CreationDate < :endDate
            GROUP BY zp.Id, zp.CreationDate
            HAVING COUNT(zm.Id) < (YEAR(:endDate) - YEAR(zp.CreationDate)) * 12 + MONTH(:endDate) - MONTH(zp.CreationDate) + 1),
        ZombieLikes AS (
            SELECT z.ZombieId AS ZombieId, COUNT(liker.Id) AS TotalLikeCount, COUNT(lz.ZombieId) AS ZombieLikeCount
            FROM Zombie AS z
            LEFT JOIN {{schema}}.Message AS m ON m.CreatorPersonId = z.ZombieId
            LEFT JOIN {{schema}}.Person_likes_Message AS l ON l.MessageId = m.Id
            LEFT JOIN {{schema}}.Person AS liker ON liker.Id = l.PersonId AND liker.CreationDate < :endDate
            LEFT JOIN Zombie AS lz ON lz.ZombieId = liker.Id
            GROUP BY z.ZombieId)
        SELECT TOP (100) zl.ZombieId AS ZombieId, zl.ZombieLikeCount AS ZombieLikeCount, zl.TotalLikeCount AS TotalLikeCount,
               CASE WHEN zl.TotalLikeCount = 0 THEN 0.0 ELSE 1.0 * zl.ZombieLikeCount / zl.TotalLikeCount END AS ZombieScore
        FROM ZombieLikes AS zl
        ORDER BY ZombieScore DESC, zl.ZombieId ASC
        """;

    public static IQuery LdbcBi13(ISession session, string country, DateTime endDate)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("ZombieId", NHibernateUtil.Int64)
            .AddScalar("ZombieLikeCount", NHibernateUtil.Int32)
            .AddScalar("TotalLikeCount", NHibernateUtil.Int32)
            .AddScalar("ZombieScore", NHibernateUtil.Decimal)
            .SetParameter("country", country, NHibernateUtil.String)
            .SetParameter("endDate", endDate, NHibernateUtil.DateTime);
    }
}
```

FILE: LdbcBi13.sql | SqlQuery
```sql
WITH Zombie AS (
    SELECT zp.Id AS ZombieId
    FROM {{schema}}.Person AS zp
    JOIN {{schema}}.Place AS zci ON zci.Id = zp.LocationCityId
    JOIN {{schema}}.Place AS zco ON zco.Id = zci.PartOfPlaceId
    LEFT JOIN {{schema}}.Message AS zm ON zm.CreatorPersonId = zp.Id AND zm.CreationDate < :endDate
    WHERE zco.Name = :country AND zp.CreationDate < :endDate
    GROUP BY zp.Id, zp.CreationDate
    HAVING COUNT(zm.Id) < (YEAR(:endDate) - YEAR(zp.CreationDate)) * 12 + MONTH(:endDate) - MONTH(zp.CreationDate) + 1),
ZombieLikes AS (
    SELECT z.ZombieId AS ZombieId, COUNT(liker.Id) AS TotalLikeCount, COUNT(lz.ZombieId) AS ZombieLikeCount
    FROM Zombie AS z
    LEFT JOIN {{schema}}.Message AS m ON m.CreatorPersonId = z.ZombieId
    LEFT JOIN {{schema}}.Person_likes_Message AS l ON l.MessageId = m.Id
    LEFT JOIN {{schema}}.Person AS liker ON liker.Id = l.PersonId AND liker.CreationDate < :endDate
    LEFT JOIN Zombie AS lz ON lz.ZombieId = liker.Id
    GROUP BY z.ZombieId)
SELECT TOP (100) zl.ZombieId AS ZombieId, zl.ZombieLikeCount AS ZombieLikeCount, zl.TotalLikeCount AS TotalLikeCount,
       CASE WHEN zl.TotalLikeCount = 0 THEN 0.0 ELSE 1.0 * zl.ZombieLikeCount / zl.TotalLikeCount END AS ZombieScore
FROM ZombieLikes AS zl
ORDER BY ZombieScore DESC, zl.ZombieId ASC
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: agent identity (Claude Agent SDK), model name and ID, today's date, and a description of the local environment (working directory, platform, shell, OS version). Only the model name was used, for this report; the rest was ignored.",
    "A system reminder attached by the interface carrying the user's e-mail address. Ignored and not reproduced."
  ],
  "assumptions": [
    "LdbcBi13 is written as native SQL (session.CreateSQLQuery) and not as HQL or LINQ. The source uses two common table expressions, one of them referenced twice, with outer joins and aggregation over them. As far as I know, NHibernate 5.7.0 HQL has neither CTEs nor subqueries in the FROM clause. An untested HQL rewrite with correlated subqueries was judged too risky for row equality. There is therefore no .hql file; LdbcBi13.sql holds the statement passed to CreateSQLQuery.",
    "The SQL text is the source statement unchanged except that the Dapper parameters @country and @endDate are written as NHibernate named parameters :country and :endDate. TOP (100) stays in the SQL; SetMaxResults is not used.",
    "The method returns the ISQLQuery as IQuery, with all parameters set and without listing it. Each row is an object[] in the order ZombieId (Int64), ZombieLikeCount (Int32), TotalLikeCount (Int32), ZombieScore (Decimal). These are the SQL Server result types of the source query (bigint, int, int, numeric(24,12)), declared with AddScalar.",
    "The static class is named LdbcBi13Query because a C# class cannot contain a member with its own name; the method is LdbcBi13.",
    "country is bound as NHibernateUtil.String (nvarchar), as Dapper binds a .NET string. endDate is bound as NHibernateUtil.DateTime, which NHibernate sends as datetime2 under MsSql2012Dialect. Dapper sends a .NET DateTime as datetime, rounded to 1/300 s. The rows are identical when endDate has no fractional seconds; I assumed the caller's endDate values are such.",
    "Person.Birthday is declared as DateTime (the input has DateOnly) and mapped with the NHibernate type Date. I could not rely on NHibernate 5.7.0 resolving a mapping type for System.DateOnly, and an unresolvable property type would stop the session factory from being built. The property name is unchanged.",
    "Person_likes_Message is mapped with a composite-id of PersonId and MessageId, matching the primary key, and the class overrides Equals and GetHashCode accordingly.",
    "Foreign-key columns are mapped as plain scalar properties, as in the input; no associations were added.",
    "Table and column names in the mapping are quoted with backticks (rendered as [..] by the dialect). The schema is written unquoted as {{schema}}, as in the input SQL, assuming the real schema name is a regular identifier.",
    "All ids use the generator 'assigned', since the tables have no identity columns and the translation writes nothing.",
    "varchar columns are mapped as AnsiString and nvarchar columns as String, with the column lengths from the DDL.",
    "One mapping document (LdbcSnb.hbm.xml) covers all four entities. It carries namespace=\"LdbcSnb\" and no assembly attribute.",
    "Entity files that use DateTime or HashCode, and the query file, carry 'using System;' explicitly, in case the implicit usings do not apply to them."
  ]
}
```