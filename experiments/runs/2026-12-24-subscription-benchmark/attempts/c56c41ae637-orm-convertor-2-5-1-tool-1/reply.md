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

FILE: Message.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
    <class name="Message" table="Message" schema="{{schema}}">
        <id name="Id" column="Id" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="CreationDate" not-null="true" type="DateTime" precision="3" />
        <property name="LocationIp" not-null="true" type="AnsiString" length="40" />
        <property name="BrowserUsed" not-null="true" type="AnsiString" length="40" />
        <property name="Content" not-null="false" type="String" length="2000" />
        <property name="ImageFile" not-null="false" type="AnsiString" length="256" />
        <property name="Length" not-null="true" type="Int32" />
        <property name="CreatorPersonId" not-null="true" type="Int64" />
        <property name="LocationCountryId" not-null="true" type="Int64" />
        <property name="ParentMessageId" not-null="false" type="Int64" />
        <property name="RootPostId" not-null="true" type="Int64" />
        <property name="ContainerForumId" not-null="true" type="Int64" />
        <property name="RootPostLanguage" not-null="false" type="AnsiString" length="40" />
    </class>
</hibernate-mapping>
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

FILE: Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
    <class name="Person" table="Person" schema="{{schema}}">
        <id name="Id" column="Id" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="FirstName" not-null="true" type="String" length="80" />
        <property name="LastName" not-null="true" type="String" length="80" />
        <property name="Gender" not-null="true" type="AnsiString" length="10" />
        <property name="Birthday" not-null="true" type="DateOnlyAsDate" />
        <property name="CreationDate" not-null="true" type="DateTime" precision="3" />
        <property name="LocationIp" not-null="true" type="AnsiString" length="40" />
        <property name="BrowserUsed" not-null="true" type="AnsiString" length="40" />
        <property name="LocationCityId" not-null="true" type="Int64" />
    </class>
</hibernate-mapping>
```

FILE: Person_likes_Message.cs | CSharpEntity
```csharp
using System;

namespace LdbcSnb;

[Serializable]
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

        if (obj is not Person_likes_Message other)
        {
            return false;
        }

        return Equals(PersonId, other.PersonId)
            && Equals(MessageId, other.MessageId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PersonId, MessageId);
    }

}
```

FILE: Person_likes_Message.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
    <class name="Person_likes_Message" table="Person_likes_Message" schema="{{schema}}">
        <composite-id>
            <key-property name="PersonId" column="PersonId" type="Int64" />
            <key-property name="MessageId" column="MessageId" type="Int64" />
        </composite-id>
        <property name="CreationDate" not-null="true" type="DateTime" precision="3" />
    </class>
</hibernate-mapping>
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

FILE: Place.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
    <class name="Place" table="Place" schema="{{schema}}">
        <id name="Id" column="Id" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="Name" not-null="true" type="String" length="256" />
        <property name="Url" not-null="true" type="String" length="256" />
        <property name="Type" not-null="true" type="AnsiString" length="12" />
        <property name="PartOfPlaceId" not-null="false" type="Int64" />
    </class>
</hibernate-mapping>
```

FILE: LdbcBi13Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace LdbcSnb;

public static class LdbcBi13Query
{
public static IQuery LdbcBi13(ISession session, DateTime endDate, string country)
{
    return session.CreateSQLQuery(
        """
        WITH Zombie AS (
            SELECT zp.Id AS ZombieId
            FROM {{schema}}.Person AS zp
            INNER JOIN {{schema}}.Place zci ON zci.Id = zp.LocationCityId
            INNER JOIN {{schema}}.Place zco ON zco.Id = zci.PartOfPlaceId
            LEFT JOIN {{schema}}.Message zm ON zm.CreatorPersonId = zp.Id AND zm.CreationDate < :endDate
            WHERE zco.Name = :country AND zp.CreationDate < :endDate
            GROUP BY zp.Id, zp.CreationDate
            HAVING COUNT(zm.Id) < (YEAR(:endDate) - YEAR(zp.CreationDate)) * 12 + MONTH(:endDate) - MONTH(zp.CreationDate) + 1
        ),
        ZombieLikes AS (
            SELECT z.ZombieId AS ZombieId, COUNT(liker.Id) AS TotalLikeCount, COUNT(lz.ZombieId) AS ZombieLikeCount
            FROM Zombie AS z
            LEFT JOIN {{schema}}.Message m ON m.CreatorPersonId = z.ZombieId
            LEFT JOIN {{schema}}.Person_likes_Message l ON l.MessageId = m.Id
            LEFT JOIN {{schema}}.Person liker ON liker.Id = l.PersonId AND liker.CreationDate < :endDate
            LEFT JOIN Zombie lz ON lz.ZombieId = liker.Id
            GROUP BY z.ZombieId
        )
        SELECT TOP (100) zl.ZombieId AS ZombieId, zl.ZombieLikeCount AS ZombieLikeCount, zl.TotalLikeCount AS TotalLikeCount, CASE WHEN zl.TotalLikeCount = 0 THEN 0.0 ELSE 1.0 * zl.ZombieLikeCount / zl.TotalLikeCount END AS ZombieScore
        FROM ZombieLikes AS zl
        ORDER BY ZombieScore DESC, zl.ZombieId ASC
        """)
        .AddScalar("ZombieId", NHibernateUtil.Int64)
        .AddScalar("ZombieLikeCount", NHibernateUtil.Int64)
        .AddScalar("TotalLikeCount", NHibernateUtil.Int64)
        .AddScalar("ZombieScore", NHibernateUtil.Decimal)
        .SetParameter("endDate", endDate)
        .SetParameter("country", country);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
WITH Zombie AS (
    SELECT zp.Id AS ZombieId
    FROM {{schema}}.Person AS zp
    INNER JOIN {{schema}}.Place zci ON zci.Id = zp.LocationCityId
    INNER JOIN {{schema}}.Place zco ON zco.Id = zci.PartOfPlaceId
    LEFT JOIN {{schema}}.Message zm ON zm.CreatorPersonId = zp.Id AND zm.CreationDate < @endDate
    WHERE zco.Name = @country AND zp.CreationDate < @endDate
    GROUP BY zp.Id, zp.CreationDate
    HAVING COUNT(zm.Id) < (YEAR(@endDate) - YEAR(zp.CreationDate)) * 12 + MONTH(@endDate) - MONTH(zp.CreationDate) + 1
),
ZombieLikes AS (
    SELECT z.ZombieId AS ZombieId, COUNT(liker.Id) AS TotalLikeCount, COUNT(lz.ZombieId) AS ZombieLikeCount
    FROM Zombie AS z
    LEFT JOIN {{schema}}.Message m ON m.CreatorPersonId = z.ZombieId
    LEFT JOIN {{schema}}.Person_likes_Message l ON l.MessageId = m.Id
    LEFT JOIN {{schema}}.Person liker ON liker.Id = l.PersonId AND liker.CreationDate < @endDate
    LEFT JOIN Zombie lz ON lz.ZombieId = liker.Id
    GROUP BY z.ZombieId
)
SELECT TOP (100) zl.ZombieId AS ZombieId, zl.ZombieLikeCount AS ZombieLikeCount, zl.TotalLikeCount AS TotalLikeCount, CASE WHEN zl.TotalLikeCount = 0 THEN 0.0 ELSE 1.0 * zl.ZombieLikeCount / zl.TotalLikeCount END AS ZombieScore
FROM ZombieLikes AS zl
ORDER BY ZombieScore DESC, zl.ZombieId ASC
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
    "Supplied (Message): Table name 'Message' supplied by the database catalog.",
    "Supplied (Message): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Message.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Length 40 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Length 40 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Length 2000 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Length 256 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Length): Database type Integer supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Length): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreatorPersonId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreatorPersonId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationCountryId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationCountryId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ParentMessageId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ParentMessageId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ContainerForumId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ContainerForumId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Length 40 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message): Primary key (Id) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Person): Table name 'Person' supplied by the database catalog.",
    "Supplied (Person): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Length 80 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Length 80 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Length 10 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Birthday): Database type Date supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Birthday): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Length 40 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Length 40 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationCityId): Database type BigInt supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationCityId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person): Primary key (Id) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person_likes_Message): Table name 'Person_likes_Message' supplied by the database catalog.",
    "Supplied (Person_likes_Message): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person_likes_Message.PersonId): Database type BigInt supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.PersonId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.MessageId): Database type BigInt supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.MessageId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message): Primary key (PersonId, MessageId) supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Place): Table name 'Place' supplied by the database catalog.",
    "Supplied (Place): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Place.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Name): Length 256 supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Url): Database type VarChar supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Url): Length 256 supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Url): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Type): Database type VarChar supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Type): Length 12 supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Type): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.PartOfPlaceId): Database type BigInt supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.PartOfPlaceId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place): Primary key (Id) supplied by the database catalog from '{{schema}}.Place'.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_CreatorPerson towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_LocationCountry towards 'Place', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_ParentMessage towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_RootPost towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person): The catalog states the foreign key FK_Person_LocationCity towards 'Place', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_likes_Message): The catalog states the foreign key FK_Person_likes_Message_Message towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_likes_Message): The catalog states the foreign key FK_Person_likes_Message_Person towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Place): The catalog states the foreign key FK_Place_PartOfPlace towards 'Place', but the entity has no navigation property of that type; the relation is not generated.",
    "Supplied (Person_likes_Message): The whole primary key of '{{schema}}.Person_likes_Message' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Fallback (query LdbcBi13, unit LdbcBi13.sql, artifact CSharpQuery): The query reads the intermediate results 'Zombie', 'ZombieLikes' as sources of rows - common table expressions or derived tables - which the query language of NHibernate cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect."
  ]
}
```
