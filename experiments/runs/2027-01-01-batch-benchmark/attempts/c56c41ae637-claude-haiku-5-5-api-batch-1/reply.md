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
    public virtual long PersonId { get; set; }

    public virtual long MessageId { get; set; }

    public virtual DateTime CreationDate { get; set; }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" not-null="true" />
    <property name="LocationIp" column="LocationIp" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" not-null="true" />
    <property name="Content" column="Content" />
    <property name="ImageFile" column="ImageFile" />
    <property name="Length" column="Length" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" />
    <property name="RootPostId" column="RootPostId" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" />
  </class>

  <class name="LdbcSnb.Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" not-null="true" />
    <property name="LastName" column="LastName" not-null="true" />
    <property name="Gender" column="Gender" not-null="true" />
    <property name="Birthday" column="Birthday" not-null="true" />
    <property name="CreationDate" column="CreationDate" not-null="true" />
    <property name="LocationIp" column="LocationIp" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" not-null="true" />
  </class>

  <class name="LdbcSnb.Person_likes_Message" table="Person_likes_Message" schema="{{schema}}">
    <composite-id>
      <key-property name="PersonId" column="PersonId" />
      <key-property name="MessageId" column="MessageId" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" not-null="true" />
  </class>

  <class name="LdbcSnb.Place" table="Place" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Url" column="Url" not-null="true" />
    <property name="Type" column="`Type`" not-null="true" />
    <property name="PartOfPlaceId" column="PartOfPlaceId" />
  </class>
</hibernate-mapping>
```

FILE: LdbcBi13.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcBi13Query
{
    private const string Sql = @"WITH Zombie AS (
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
ORDER BY ZombieScore DESC, zl.ZombieId ASC";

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
  "model": "Claude (Anthropic), model version not certain",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcBi13 is translated as native SQL (session.CreateSQLQuery), because HQL has no WITH/CTE support and the LINQ provider cannot express the recursive-free CTE reuse cleanly. Hence a SqlQuery file LdbcBi13.sql is added, and the C# method embeds the same SQL text as a constant.",
    "The SQL parameters are written as :country and :endDate instead of @country and @endDate, because NHibernate binds named parameters of native SQL through the colon syntax; the SQL semantics are otherwise unchanged.",
    "The scalar types are declared with AddScalar (Int64 for ZombieId, Int32 for the two COUNT columns, Decimal for ZombieScore) so that each row comes back as object[] in the order ZombieId, ZombieLikeCount, TotalLikeCount, ZombieScore.",
    "Parameters are bound with explicit types: country as String (NVARCHAR), endDate as DateTime.",
    "The C# query class is named LdbcBi13Query, because a member named LdbcBi13 cannot sit inside a class of the same name; the method is LdbcBi13 as the method name in the brief.",
    "The namespace is LdbcSnb, as in the input, not the Shop example of the brief.",
    "Entity properties keep their initializers (= \"\") on public virtual properties; the entities have no attributes and no associations, since the input only has scalar properties.",
    "The mapping uses the assigned generator for all primary keys, since the input has no identity generation; Person_likes_Message uses a composite-id made of two key-property elements on the entity itself, and entities do not override Equals/GetHashCode.",
    "Birthday is mapped by NHibernate's default type inference for DateOnly, which assumes NHibernate 5.7.0 ships a DateOnly type mapping.",
    "The column Type of Place is quoted with backticks in the mapping as a precaution; it is not a reserved word in SQL Server, so quoting is not required.",
    "The mapping root carries no assembly attribute, and class names are fully qualified (LdbcSnb.Message and so on).",
    "The schema is written as {{schema}} in the mapping schema attributes and in the SQL text, as the brief requires.",
    "The mapping is a single document LdbcSnb.hbm.xml covering all four entity classes.",
    "The time zone, collation and session settings of the caller are assumed as stated; the query relies on the DATETIME2 and DATETIME comparisons with implicit conversion, which SQL Server handles.",
    "The ZombieScore decimal precision is whatever SQL Server derives for the CASE expression; no explicit precision is set on the scalar."
  ]
}
```