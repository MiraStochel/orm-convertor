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
    <property name="CreationDate" column="CreationDate" />
    <property name="LocationIp" column="LocationIp" length="40" />
    <property name="BrowserUsed" column="BrowserUsed" length="40" />
    <property name="Content" column="Content" length="2000" />
    <property name="ImageFile" column="ImageFile" length="256" />
    <property name="Length" column="Length" />
    <property name="CreatorPersonId" column="CreatorPersonId" />
    <property name="LocationCountryId" column="LocationCountryId" />
    <property name="ParentMessageId" column="ParentMessageId" />
    <property name="RootPostId" column="RootPostId" />
    <property name="ContainerForumId" column="ContainerForumId" />
    <property name="RootPostLanguage" column="RootPostLanguage" length="40" />
  </class>

  <class name="LdbcSnb.Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" length="80" />
    <property name="LastName" column="LastName" length="80" />
    <property name="Gender" column="Gender" length="10" />
    <property name="Birthday" column="Birthday" />
    <property name="CreationDate" column="CreationDate" />
    <property name="LocationIp" column="LocationIp" length="40" />
    <property name="BrowserUsed" column="BrowserUsed" length="40" />
    <property name="LocationCityId" column="LocationCityId" />
  </class>

  <class name="LdbcSnb.Person_likes_Message" table="Person_likes_Message" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PersonId" column="PersonId" />
      <key-property name="MessageId" column="MessageId" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" />
  </class>

  <class name="LdbcSnb.Place" table="Place" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="256" />
    <property name="Url" column="Url" length="256" />
    <property name="Type" column="Type" length="12" />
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
            .SetParameter("endDate", endDate, NHibernateUtil.DateTime2);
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
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcBi13 is translated as native SQL (session.CreateSQLQuery), because HQL and the LINQ provider cannot express the WITH clauses, the self-join on the Zombie CTE, or the TOP/ORDER BY on a computed alias. Its SQL is kept as one statement and stored in LdbcBi13.sql; the C# method holds the same text as a constant.",
    "The SQL parameters @country and @endDate are written as :country and :endDate, because NHibernate native SQL binds named parameters with the colon prefix. Nothing else in the statement is changed.",
    "The source's repeated @endDate occurrences are bound by one named parameter; NHibernate binds each occurrence.",
    "endDate is bound with NHibernateUtil.DateTime2 so the comparison against DATETIME2(3) columns is not affected by the rounding of SQL Server's datetime type. I assume NHibernate 5.7.0 exposes NHibernateUtil.DateTime2.",
    "country is bound with NHibernateUtil.String (NVARCHAR); the comparison with the BIN2 column collation is then decided by the column, as it would be with Dapper's string parameter.",
    "The scalar types are ZombieId as Int64 (BIGINT), ZombieLikeCount and TotalLikeCount as Int32 (COUNT), and ZombieScore as Decimal, so each row is returned as object[] in the order ZombieId, ZombieLikeCount, TotalLikeCount, ZombieScore.",
    "The method is named LdbcBi13 and sits in the class LdbcBi13Queries, because a C# member cannot carry the name of its enclosing type.",
    "Only the four tables are mapped, with their scalar columns. No many-to-one or collection associations are mapped, since the query reads no entities and the foreign key columns are kept as plain properties, as in the input.",
    "Every class uses the assigned generator for its id. Person_likes_Message uses a composite-id with mapped=\"true\" on the entity itself, so it has no separate id class; the entity carries no Equals/GetHashCode override, as the answer forbids extra members beyond the mapped properties.",
    "Nullable properties (string? and long?) are mapped without an explicit type, and NHibernate infers the underlying type. DateOnly Birthday is mapped without an explicit type, on the assumption that NHibernate 5.7.0 maps System.DateOnly natively to a SQL date column.",
    "The DateTime properties are mapped without a type attribute, so writes use NHibernate's default DateTime type rather than DATETIME2(3). Reads, which are what this query uses, are not affected. No user type is registered, so no other type is available.",
    "The root element has no assembly attribute, as the rules require. Class names are fully qualified with the namespace LdbcSnb.",
    "The schema placeholder {{schema}} is written in the table attributes of the mapping, in the SQL text and in the C# constant, as the rules require.",
    "The SQL is not a full copy of the input's T-SQL semantics beyond the parameter prefix change. The CASE expression, the HAVING clause and the TOP (100) ordering are left untouched."
  ]
}
```