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

    public virtual DateTime Birthday { get; set; }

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

  <class name="Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" length="40" not-null="true" />
    <property name="Content" column="Content" type="String" length="2000" />
    <property name="ImageFile" column="ImageFile" type="AnsiString" length="256" />
    <property name="Length" column="Length" type="Int32" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" type="Int64" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" type="Int64" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" type="Int64" />
    <property name="RootPostId" column="RootPostId" type="Int64" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" type="Int64" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" type="AnsiString" length="40" />
  </class>

  <class name="Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="String" length="80" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="80" not-null="true" />
    <property name="Gender" column="Gender" type="AnsiString" length="10" not-null="true" />
    <property name="Birthday" column="Birthday" type="Date" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" length="40" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" type="Int64" not-null="true" />
  </class>

  <class name="Person_likes_Message" table="Person_likes_Message" schema="{{schema}}">
    <composite-id>
      <key-property name="PersonId" column="PersonId" type="Int64" />
      <key-property name="MessageId" column="MessageId" type="Int64" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
  </class>

  <class name="Place" table="Place" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="256" not-null="true" />
    <property name="Url" column="Url" type="String" length="256" not-null="true" />
    <property name="Type" column="Type" type="AnsiString" length="12" not-null="true" />
    <property name="PartOfPlaceId" column="PartOfPlaceId" type="Int64" />
  </class>

</hibernate-mapping>
```

FILE: LdbcBi13.cs | CSharpQuery
```csharp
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's account e-mail address; it was ignored and is not repeated here.",
    "The interface supplied environment details (working directory, platform, shell, OS version, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "LdbcBi13 is written as native SQL (session.CreateSQLQuery), because HQL has no common table expressions and the query uses the Zombie set twice, once as an outer-joined derived table. The T-SQL is unchanged except that the parameters are written :country and :endDate. ISQLQuery is an IQuery, so the method keeps the required return type.",
    "Each row comes back as an object array in the order ZombieId (long), ZombieLikeCount (int), TotalLikeCount (int), ZombieScore (decimal), with the types fixed by AddScalar.",
    "The query class is named LdbcBi13Query, because a C# class cannot contain a method that has the class's own name; the method is named LdbcBi13.",
    "Person.Birthday is DateTime mapped with the NHibernate type Date instead of DateOnly, because I was not certain that NHibernate 5.7.0 maps DateOnly without a custom user type. The column is not used by the query.",
    "endDate is bound with NHibernate's DateTime type, which I expect to be sent as datetime2 under this dialect, whereas Dapper would normally send datetime. The results could differ only for an endDate with a fraction of a second that datetime cannot represent exactly; the caller is assumed to pass no such value.",
    "Foreign keys are mapped as plain scalar properties, as in the input classes, and no associations were added.",
    "Identifiers use the assigned generator, because the key columns are not identity columns.",
    "Person_likes_Message has a composite identifier of PersonId and MessageId, so Equals and GetHashCode were added to the class, as NHibernate expects for such identifiers.",
    "The translation was neither compiled nor run."
  ]
}
```