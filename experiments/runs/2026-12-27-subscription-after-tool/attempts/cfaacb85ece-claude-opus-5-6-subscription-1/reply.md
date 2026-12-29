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

FILE: Message_hasTag_Tag.cs | CSharpEntity
```csharp
using System;

namespace LdbcSnb;

[Serializable]
public class Message_hasTag_Tag
{
    public virtual long MessageId { get; set; }

    public virtual long TagId { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not Message_hasTag_Tag other)
        {
            return false;
        }

        return Equals(MessageId, other.MessageId)
            && Equals(TagId, other.TagId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(MessageId, TagId);
    }

}
```

FILE: Message_hasTag_Tag.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
    <class name="Message_hasTag_Tag" table="Message_hasTag_Tag" schema="{{schema}}">
        <composite-id>
            <key-property name="MessageId" column="MessageId" type="Int64" />
            <key-property name="TagId" column="TagId" type="Int64" />
        </composite-id>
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

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
using System;

namespace LdbcSnb;

[Serializable]
public class Person_knows_Person
{
    public virtual long Person1Id { get; set; }

    public virtual long Person2Id { get; set; }

    public virtual DateTime CreationDate { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not Person_knows_Person other)
        {
            return false;
        }

        return Equals(Person1Id, other.Person1Id)
            && Equals(Person2Id, other.Person2Id);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Person1Id, Person2Id);
    }

}
```

FILE: Person_knows_Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
    <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
        <composite-id>
            <key-property name="Person1Id" column="Person1Id" type="Int64" />
            <key-property name="Person2Id" column="Person2Id" type="Int64" />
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

FILE: Tag.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class Tag
{
    public virtual long Id { get; set; }

    public virtual string Name { get; set; } = "";

    public virtual string Url { get; set; } = "";

    public virtual long TypeTagClassId { get; set; }

}
```

FILE: Tag.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
    <class name="Tag" table="Tag" schema="{{schema}}">
        <id name="Id" column="Id" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="Name" not-null="true" type="String" length="256" />
        <property name="Url" not-null="true" type="String" length="256" />
        <property name="TypeTagClassId" not-null="true" type="Int64" />
    </class>
</hibernate-mapping>
```

FILE: TagClass.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class TagClass
{
    public virtual long Id { get; set; }

    public virtual string Name { get; set; } = "";

    public virtual string Url { get; set; } = "";

    public virtual long? SubclassOfTagClassId { get; set; }

}
```

FILE: TagClass.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
    <class name="TagClass" table="TagClass" schema="{{schema}}">
        <id name="Id" column="Id" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="Name" not-null="true" type="String" length="256" />
        <property name="Url" not-null="true" type="String" length="256" />
        <property name="SubclassOfTagClassId" not-null="false" type="Int64" />
    </class>
</hibernate-mapping>
```

FILE: LdbcBi10Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace LdbcSnb;

public static class LdbcBi10Query
{
public static IQuery LdbcBi10(ISession session, string country, long personId, string tagClass)
{
    return session.CreateQuery(
        """
        select e.Id as ExpertCandidatePersonId, t.Name as TagName, count(distinct m.Id) as MessageCount
        from Person e
            inner join Place ci with ci.Id = e.LocationCityId
            inner join Place co with co.Id = ci.PartOfPlaceId
            inner join Message m with m.CreatorPersonId = e.Id
            inner join Message_hasTag_Tag mt with mt.MessageId = m.Id
            inner join Tag t with t.Id = mt.TagId
        where co.Name = :country and e.Id <> :personId and (e.Id in (select k3.Person2Id from Person_knows_Person k1 inner join Person_knows_Person k2 with k2.Person1Id = k1.Person2Id inner join Person_knows_Person k3 with k3.Person1Id = k2.Person2Id where k1.Person1Id = :personId) or e.Id in (select k4.Person2Id from Person_knows_Person k1 inner join Person_knows_Person k2 with k2.Person1Id = k1.Person2Id inner join Person_knows_Person k3 with k3.Person1Id = k2.Person2Id inner join Person_knows_Person k4 with k4.Person1Id = k3.Person2Id where k1.Person1Id = :personId)) and not (e.Id in (select k1.Person2Id from Person_knows_Person k1 where k1.Person1Id = :personId)) and not (e.Id in (select k2.Person2Id from Person_knows_Person k1 inner join Person_knows_Person k2 with k2.Person1Id = k1.Person2Id where k1.Person1Id = :personId)) and exists (select ct.TagId from Message_hasTag_Tag ct inner join Tag ctt with ctt.Id = ct.TagId inner join TagClass tc with tc.Id = ctt.TypeTagClassId where ct.MessageId = m.Id and tc.Name = :tagClass)
        group by e.Id, t.Name
        order by MessageCount desc, t.Name asc, e.Id asc
        """)
        .SetParameter("country", country)
        .SetParameter("personId", personId)
        .SetParameter("tagClass", tagClass)
        .SetMaxResults(100);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select e.Id as ExpertCandidatePersonId, t.Name as TagName, count(distinct m.Id) as MessageCount
from Person e
    inner join Place ci with ci.Id = e.LocationCityId
    inner join Place co with co.Id = ci.PartOfPlaceId
    inner join Message m with m.CreatorPersonId = e.Id
    inner join Message_hasTag_Tag mt with mt.MessageId = m.Id
    inner join Tag t with t.Id = mt.TagId
where co.Name = :country and e.Id <> :personId and (e.Id in (select k3.Person2Id from Person_knows_Person k1 inner join Person_knows_Person k2 with k2.Person1Id = k1.Person2Id inner join Person_knows_Person k3 with k3.Person1Id = k2.Person2Id where k1.Person1Id = :personId) or e.Id in (select k4.Person2Id from Person_knows_Person k1 inner join Person_knows_Person k2 with k2.Person1Id = k1.Person2Id inner join Person_knows_Person k3 with k3.Person1Id = k2.Person2Id inner join Person_knows_Person k4 with k4.Person1Id = k3.Person2Id where k1.Person1Id = :personId)) and not (e.Id in (select k1.Person2Id from Person_knows_Person k1 where k1.Person1Id = :personId)) and not (e.Id in (select k2.Person2Id from Person_knows_Person k1 inner join Person_knows_Person k2 with k2.Person1Id = k1.Person2Id where k1.Person1Id = :personId)) and exists (select ct.TagId from Message_hasTag_Tag ct inner join Tag ctt with ctt.Id = ct.TagId inner join TagClass tc with tc.Id = ctt.TypeTagClassId where ct.MessageId = m.Id and tc.Name = :tagClass)
group by e.Id, t.Name
order by MessageCount desc, t.Name asc, e.Id asc
```

FILE: LdbcBi10LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace LdbcSnb;

public static class LdbcBi10LinqQuery
{
public static IQueryable LdbcBi10(ISession session, string country, long personId, string tagClass)
{
    return session.Query<Person>()
        .Join(session.Query<Place>(), e => e.LocationCityId, ci => ci.Id, (e, ci) => new { e, ci })
        .Join(session.Query<Place>(), row => row.ci.PartOfPlaceId, co => co.Id, (row, co) => new { row.e, row.ci, co })
        .Join(session.Query<Message>(), row => row.e.Id, m => m.CreatorPersonId, (row, m) => new { row.e, row.ci, row.co, m })
        .Join(session.Query<Message_hasTag_Tag>(), row => row.m.Id, mt => mt.MessageId, (row, mt) => new { row.e, row.ci, row.co, row.m, mt })
        .Join(session.Query<Tag>(), row => row.mt.TagId, t => t.Id, (row, t) => new { row.e, row.ci, row.co, row.m, row.mt, t })
        .Where(row => row.co.Name == country && row.e.Id != personId && (session.Query<Person_knows_Person>().Join(session.Query<Person_knows_Person>(), k1 => k1.Person2Id, k2 => k2.Person1Id, (k1, k2) => new { k1, k2 }).Join(session.Query<Person_knows_Person>(), t => t.k2.Person2Id, k3 => k3.Person1Id, (t, k3) => new { t.k1, t.k2, k3 }).Where(t => t.k1.Person1Id == personId).Select(t => t.k3.Person2Id).Contains(row.e.Id) || session.Query<Person_knows_Person>().Join(session.Query<Person_knows_Person>(), k1 => k1.Person2Id, k2 => k2.Person1Id, (k1, k2) => new { k1, k2 }).Join(session.Query<Person_knows_Person>(), t => t.k2.Person2Id, k3 => k3.Person1Id, (t, k3) => new { t.k1, t.k2, k3 }).Join(session.Query<Person_knows_Person>(), t => t.k3.Person2Id, k4 => k4.Person1Id, (t, k4) => new { t.k1, t.k2, t.k3, k4 }).Where(t => t.k1.Person1Id == personId).Select(t => t.k4.Person2Id).Contains(row.e.Id)) && !(session.Query<Person_knows_Person>().Where(k1 => k1.Person1Id == personId).Select(k1 => k1.Person2Id).Contains(row.e.Id)) && !(session.Query<Person_knows_Person>().Join(session.Query<Person_knows_Person>(), k1 => k1.Person2Id, k2 => k2.Person1Id, (k1, k2) => new { k1, k2 }).Where(t => t.k1.Person1Id == personId).Select(t => t.k2.Person2Id).Contains(row.e.Id)) && session.Query<Message_hasTag_Tag>().Join(session.Query<Tag>(), ct => ct.TagId, ctt => ctt.Id, (ct, ctt) => new { ct, ctt }).Join(session.Query<TagClass>(), t => t.ctt.TypeTagClassId, tc => tc.Id, (t, tc) => new { t.ct, t.ctt, tc }).Where(t => t.ct.MessageId == row.m.Id && t.tc.Name == tagClass).Any())
        .GroupBy(row => new { row.e.Id, row.t.Name })
        .Select(g => new { ExpertCandidatePersonId = g.Key.Id, TagName = g.Key.Name, MessageCount = g.Select(row => row.m.Id).Distinct().Count() })
        .OrderByDescending(p => p.MessageCount)
        .ThenBy(p => p.TagName)
        .ThenBy(p => p.ExpertCandidatePersonId)
        .Take(100);
}
}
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
    "Supplied (Message_hasTag_Tag): Table name 'Message_hasTag_Tag' supplied by the database catalog.",
    "Supplied (Message_hasTag_Tag): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Message_hasTag_Tag.MessageId): Database type BigInt supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
    "Supplied (Message_hasTag_Tag.MessageId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
    "Supplied (Message_hasTag_Tag.TagId): Database type BigInt supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
    "Supplied (Message_hasTag_Tag.TagId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
    "Supplied (Message_hasTag_Tag): Primary key (MessageId, TagId) supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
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
    "Supplied (Person_knows_Person): Table name 'Person_knows_Person' supplied by the database catalog.",
    "Supplied (Person_knows_Person): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person_knows_Person.Person1Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person1Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person2Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person2Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person): Primary key (Person1Id, Person2Id) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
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
    "Supplied (Tag): Table name 'Tag' supplied by the database catalog.",
    "Supplied (Tag): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Tag.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Name): Length 256 supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Url): Database type VarChar supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Url): Length 256 supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Url): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.TypeTagClassId): Database type BigInt supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.TypeTagClassId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag): Primary key (Id) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (TagClass): Table name 'TagClass' supplied by the database catalog.",
    "Supplied (TagClass): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (TagClass.Id): Database type BigInt supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Name): Database type VarChar supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Name): Length 256 supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Url): Database type VarChar supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Url): Length 256 supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Url): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.SubclassOfTagClassId): Database type BigInt supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.SubclassOfTagClassId): Nullability (NULL) supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass): Primary key (Id) supplied by the database catalog from '{{schema}}.TagClass'.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_CreatorPerson towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_LocationCountry towards 'Place', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_ParentMessage towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_RootPost towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message_hasTag_Tag): The catalog states the foreign key FK_Message_hasTag_Tag_Message towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message_hasTag_Tag): The catalog states the foreign key FK_Message_hasTag_Tag_Tag towards 'Tag', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person): The catalog states the foreign key FK_Person_LocationCity towards 'Place', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_knows_Person): The catalog states the foreign key FK_Person_knows_Person_Person1 towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_knows_Person): The catalog states the foreign key FK_Person_knows_Person_Person2 towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Place): The catalog states the foreign key FK_Place_PartOfPlace towards 'Place', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Tag): The catalog states the foreign key FK_Tag_TypeTagClass towards 'TagClass', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (TagClass): The catalog states the foreign key FK_TagClass_SubclassOfTagClass towards 'TagClass', but the entity has no navigation property of that type; the relation is not generated.",
    "Supplied (Message_hasTag_Tag): The whole primary key of '{{schema}}.Message_hasTag_Tag' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (Person_knows_Person): The whole primary key of '{{schema}}.Person_knows_Person' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015)."
  ]
}
```
