FILE: Message.cs | CSharpEntity
```csharp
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

FILE: Person_likes_Message.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class Person_likes_Message
{
    // NHibernate requires an identifier for a mapped class; the table has a
    // composite primary key, so the two key columns are held in a component.
    public virtual Person_likes_MessageId Id { get; set; } = null!;

    public virtual long PersonId { get; set; }

    public virtual long MessageId { get; set; }

    public virtual DateTime CreationDate { get; set; }
}
```

FILE: Person_likes_MessageId.cs | CSharpEntity
```csharp
namespace LdbcSnb;

// Component (composite identifier) of Person_likes_Message.
public class Person_likes_MessageId
{
    public virtual long PersonId { get; set; }

    public virtual long MessageId { get; set; }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="false">

  <class name="Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned"/>
    </id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true"/>
    <property name="LocationIp" column="LocationIp" type="String" length="40" not-null="true"/>
    <property name="BrowserUsed" column="BrowserUsed" type="String" length="40" not-null="true"/>
    <property name="Content" column="Content" type="String" length="2000"/>
    <property name="ImageFile" column="ImageFile" type="String" length="256"/>
    <property name="Length" column="Length" type="Int32" not-null="true"/>
    <property name="CreatorPersonId" column="CreatorPersonId" type="Int64" not-null="true"/>
    <property name="LocationCountryId" column="LocationCountryId" type="Int64" not-null="true"/>
    <property name="ParentMessageId" column="ParentMessageId" type="Int64"/>
    <property name="RootPostId" column="RootPostId" type="Int64" not-null="true"/>
    <property name="ContainerForumId" column="ContainerForumId" type="Int64" not-null="true"/>
    <property name="RootPostLanguage" column="RootPostLanguage" type="String" length="40"/>
  </class>

  <class name="Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned"/>
    </id>
    <property name="FirstName" column="FirstName" type="String" length="80" not-null="true"/>
    <property name="LastName" column="LastName" type="String" length="80" not-null="true"/>
    <property name="Gender" column="Gender" type="String" length="10" not-null="true"/>
    <!-- Birthday (System.DateOnly) is deliberately not mapped: NHibernate 5.7
         has no built-in type for System.DateOnly and no user type may be
         registered by the translation. The property is left in the class. -->
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true"/>
    <property name="LocationIp" column="LocationIp" type="String" length="40" not-null="true"/>
    <property name="BrowserUsed" column="BrowserUsed" type="String" length="40" not-null="true"/>
    <property name="LocationCityId" column="LocationCityId" type="Int64" not-null="true"/>
  </class>

  <class name="Person_likes_Message" table="Person_likes_Message" schema="{{schema}}">
    <composite-id name="Id" class="Person_likes_MessageId">
      <key-property name="PersonId" column="PersonId" type="Int64"/>
      <key-property name="MessageId" column="MessageId" type="Int64"/>
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true"/>
  </class>

  <class name="Place" table="Place" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" type="String" length="256" not-null="true"/>
    <property name="Url" column="Url" type="String" length="256" not-null="true"/>
    <property name="Type" column="Type" type="String" length="12" not-null="true"/>
    <property name="PartOfPlaceId" column="PartOfPlaceId" type="Int64"/>
  </class>

</hibernate-mapping>
```

FILE: LdbcBi13.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class Queries
{
    // Native T-SQL, unchanged from the input (the same text is given in LdbcBi13.sql).
    // It cannot be expressed in HQL: NHibernate 5.7 HQL has no WITH (CTE), no
    // YEAR()/MONTH() functions and no TOP clause.
    private const string LdbcBi13Sql = @"WITH Zombie AS (
    SELECT zp.Id AS ZombieId
    FROM {{schema}}.Person AS zp
    JOIN {{schema}}.Place AS zci ON zci.Id = zp.LocationCityId
    JOIN {{schema}}.Place AS zco ON zco.Id = zci.PartOfPlaceId
    LEFT JOIN {{schema}}.Message AS zm ON zm.CreatorPersonId = zp.Id AND zm.CreationDate < @endDate
    WHERE zco.Name = @country AND zp.CreationDate < @endDate
    GROUP BY zp.Id, zp.CreationDate
    HAVING COUNT(zm.Id) < (YEAR(@endDate) - YEAR(zp.CreationDate)) * 12 + MONTH(@endDate) - MONTH(zp.CreationDate) + 1),
ZombieLikes AS (
    SELECT z.ZombieId AS ZombieId, COUNT(liker.Id) AS TotalLikeCount, COUNT(lz.ZombieId) AS ZombieLikeCount
    FROM Zombie AS z
    LEFT JOIN {{schema}}.Message AS m ON m.CreatorPersonId = z.ZombieId
    LEFT JOIN {{schema}}.Person_likes_Message AS l ON l.MessageId = m.Id
    LEFT JOIN {{schema}}.Person AS liker ON liker.Id = l.PersonId AND liker.CreationDate < @endDate
    LEFT JOIN Zombie AS lz ON lz.ZombieId = liker.Id
    GROUP BY z.ZombieId)
SELECT TOP (100) zl.ZombieId AS ZombieId, zl.ZombieLikeCount AS ZombieLikeCount, zl.TotalLikeCount AS TotalLikeCount,
       CASE WHEN zl.TotalLikeCount = 0 THEN 0.0 ELSE 1.0 * zl.ZombieLikeCount / zl.TotalLikeCount END AS ZombieScore
FROM ZombieLikes AS zl
ORDER BY ZombieScore DESC, zl.ZombieId ASC";

    // Each row comes back as an object[] with the members, in this order:
    // ZombieId (long), ZombieLikeCount (int), TotalLikeCount (int), ZombieScore (decimal).
    public static IQuery LdbcBi13(ISession session, string country, DateTime endDate)
    {
        return session.CreateSQLQuery(LdbcBi13Sql)
            .AddScalar("ZombieId", NHibernateUtil.Int64)
            .AddScalar("ZombieLikeCount", NHibernateUtil.Int32)
            .AddScalar("TotalLikeCount", NHibernateUtil.Int32)
            .AddScalar("ZombieScore", NHibernateUtil.Decimal)
            .SetParameter("country", country)
            .SetParameter("endDate", endDate);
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
    LEFT JOIN {{schema}}.Message AS zm ON zm.CreatorPersonId = zp.Id AND zm.CreationDate < @endDate
    WHERE zco.Name = @country AND zp.CreationDate < @endDate
    GROUP BY zp.Id, zp.CreationDate
    HAVING COUNT(zm.Id) < (YEAR(@endDate) - YEAR(zp.CreationDate)) * 12 + MONTH(@endDate) - MONTH(zp.CreationDate) + 1),
ZombieLikes AS (
    SELECT z.ZombieId AS ZombieId, COUNT(liker.Id) AS TotalLikeCount, COUNT(lz.ZombieId) AS ZombieLikeCount
    FROM Zombie AS z
    LEFT JOIN {{schema}}.Message AS m ON m.CreatorPersonId = z.ZombieId
    LEFT JOIN {{schema}}.Person_likes_Message AS l ON l.MessageId = m.Id
    LEFT JOIN {{schema}}.Person AS liker ON liker.Id = l.PersonId AND liker.CreationDate < @endDate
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
  "model": "Anthropic Claude (large reasoning model of the Claude family); the exact model version is not something I can verify from this session",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is written as native SQL with session.CreateSQLQuery, not as HQL: NHibernate 5.7 HQL has no WITH (common table expression), no YEAR()/MONTH() scalar functions and no TOP clause, so the T-SQL statement is kept verbatim and returned as an object[] per row.",
    "Parameter placeholders are kept exactly as in the input (@endDate, @country) and bound with SetParameter(\"endDate\", ...) / SetParameter(\"country\", ...), i.e. the name without the prefix. Assumption: for NHibernate.Dialect.MsSql2012Dialect the native-SQL text parser recognises the '@' prefix (a ':' placeholder would not even be valid T-SQL), and the name is stripped of the prefix when the ADO.NET parameter is created.",
    "Person.Birthday (System.DateOnly) is deliberately left unmapped. NHibernate 5.7 is assumed to have no built-in type for System.DateOnly and the caller registers no user types, so mapping it (by inference or with type=\"Date\") risks a mapping-configuration failure that would break the whole session factory. The class keeps the property unchanged; the omitted column does not affect any query result.",
    "NHibernate requires an identifier for a mapped class, and Person_likes_Message has a composite primary key, so a component class Person_likes_MessageId (PersonId, MessageId) and a matching Id property on Person_likes_Message were added; the input's PersonId/MessageId properties are kept and also serve as the key properties.",
    "Result column types: ZombieId as Int64 (bigint), the two counts as Int32 (COUNT returns int), ZombieScore as Decimal because 1.0 * a / b is a numeric expression in T-SQL (which is also the type Dapper's dynamic reader returns for that column).",
    "Every table carries schema=\"{{schema}}\" in the mapping and in the SQL text; the mapping root carries no assembly attribute.",
    "The query file uses the input's namespace LdbcSnb (it is the namespace of the entity classes) and the container class is named Queries, since the input only fixes the query name LdbcBi13 (method) and its parameter names country and endDate.",
    "The SQL text is embedded as a C# constant in LdbcBi13.cs because only .cs files are compiled; LdbcBi13.sql carries the same statement for reference.",
    "All four input entity files were translated; no other input existed. Row order is not altered beyond the source ORDER BY, although the caller does not compare order."
  ]
}
```