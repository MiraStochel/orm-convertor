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

    public virtual DateOnly Birthday { get; set; }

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
        return obj is Person_likes_Message other
            && PersonId == other.PersonId
            && MessageId == other.MessageId;
    }

    public override int GetHashCode() => HashCode.Combine(PersonId, MessageId);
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
  <class name="Message" table="Message" schema="{{schema}}">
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

  <class name="Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" not-null="true" />
    <property name="LastName" column="LastName" not-null="true" />
    <property name="Gender" column="Gender" not-null="true" />
    <property name="Birthday" column="Birthday" type="NHibernate.Type.DateOnlyType, NHibernate" not-null="true" />
    <property name="CreationDate" column="CreationDate" not-null="true" />
    <property name="LocationIp" column="LocationIp" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" not-null="true" />
  </class>

  <class name="Person_likes_Message" table="Person_likes_Message" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PersonId" column="PersonId" />
      <key-property name="MessageId" column="MessageId" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" not-null="true" />
  </class>

  <class name="Place" table="Place" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Url" column="Url" not-null="true" />
    <property name="Type" column="Type" not-null="true" />
    <property name="PartOfPlaceId" column="PartOfPlaceId" />
  </class>
</hibernate-mapping>
```

FILE: LdbcBi13.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcBi13Queries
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
            .SetString("country", country)
            .SetDateTime("endDate", endDate);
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
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcBi13 is written as native SQL (CreateSQLQuery): it uses CTEs, a self-join on the CTE and a HAVING clause with arithmetic, which HQL and the LINQ provider do not express directly.",
    "Native SQL named parameters are written :country and :endDate, because NHibernate binds its own :name syntax and would not bind @name. The SQL text in LdbcBi13.sql and in the const Sql of LdbcBi13.cs is the same statement; the two must be kept in step.",
    "The C# query class is named LdbcBi13Queries, because a class cannot share the name of its method member LdbcBi13.",
    "The method returns IQuery with the parameters set; the caller calls List() and reads each row as object[] in the order ZombieId, ZombieLikeCount, TotalLikeCount, ZombieScore.",
    "endDate is bound with SetDateTime and country with SetString; the repeated :endDate occurrences are bound to the same value.",
    "Person_likes_Message uses a composite id with mapped=\"true\" on the entity itself, so the entity overrides Equals and GetHashCode over PersonId and MessageId.",
    "Foreign-key columns are mapped as scalar properties (CreatorPersonId, LocationCountryId, ParentMessageId, RootPostId, ContainerForumId, LocationCityId, PartOfPlaceId, MessageId, PersonId); no many-to-one or collection associations are mapped, because the input entities carry only scalar properties.",
    "Birthday (DateOnly) is mapped with the type NHibernate.Type.DateOnlyType from NHibernate 5.3 and later, given by its assembly-qualified name.",
    "All ids are assigned by the application (generator class assigned), since the input has no generation strategy.",
    "The mapping is one file, LdbcSnb.hbm.xml, with namespace=\"LdbcSnb\" and no assembly attribute; schema {{schema}} is written on each class.",
    "Entity files carry an explicit using System; for DateTime, DateOnly and HashCode, so they compile without relying on implicit usings.",
    "String properties are mapped with NHibernate's default string type (NVARCHAR), although the VARCHAR columns are non-Unicode; the query does not compare them, so this has no effect on the rows returned.",
    "Nullable reference types are used for the input's nullable properties (Content, ImageFile, RootPostLanguage); the non-nullable string properties keep their input defaults of empty string."
  ]
}
```