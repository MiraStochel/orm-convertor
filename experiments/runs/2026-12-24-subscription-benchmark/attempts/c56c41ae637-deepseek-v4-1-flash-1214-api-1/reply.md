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

    public override bool Equals(object? obj)
    {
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

FILE: Mappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" length="40" not-null="true" />
    <property name="Content" column="Content" type="String" length="2000" />
    <property name="ImageFile" column="ImageFile" type="AnsiString" length="256" />
    <property name="Length" column="Length" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" />
    <property name="RootPostId" column="RootPostId" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" type="AnsiString" length="40" />
  </class>

  <class name="LdbcSnb.Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="String" length="80" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="80" not-null="true" />
    <property name="Gender" column="Gender" type="AnsiString" length="10" not-null="true" />
    <property name="Birthday" column="Birthday" not-null="true" />
    <property name="CreationDate" column="CreationDate" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" length="40" not-null="true" />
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
    <property name="Name" column="Name" type="String" length="256" not-null="true" />
    <property name="Url" column="Url" type="String" length="256" not-null="true" />
    <property name="Type" column="Type" type="AnsiString" length="12" not-null="true" />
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
    public static IQuery LdbcBi13(ISession session, string country, DateTime endDate)
    {
        const string sql = """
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

        var query = session.CreateSQLQuery(sql);
        query.SetParameter("country", country);
        query.SetParameter("endDate", endDate);
        return query;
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
  "model": "OpenAI ChatGPT (GPT-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is implemented with NHibernate native SQL via CreateSQLQuery, using NHibernate named parameters :country and :endDate.",
    "NHibernate 5.7 infers the DateOnly property Birthday without an explicit HBM type.",
    "The composite primary key of Person_likes_Message is mapped with composite-id and the entity implements equality by PersonId and MessageId.",
    "Scalar foreign-key properties are mapped directly; no association mappings are needed because the translated query uses native SQL and the input entities contain only scalar properties.",
    "The public static query class is named LdbcBi13Query so that it can contain the required LdbcBi13 method."
  ]
}
```