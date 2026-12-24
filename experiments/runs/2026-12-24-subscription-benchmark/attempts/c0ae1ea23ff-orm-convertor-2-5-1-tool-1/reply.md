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

FILE: LdbcIc6Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace LdbcSnb;

public static class LdbcIc6Query
{
public static IQuery LdbcIc6(ISession session, string tagName, long personId)
{
    return session.CreateQuery(
        """
        select ot.Name as OtherTagName, count(distinct m.Id) as PostCount
        from Message m
            inner join Message_hasTag_Tag mt with mt.MessageId = m.Id
            inner join Tag t with t.Id = mt.TagId
            inner join Message_hasTag_Tag mo with mo.MessageId = m.Id
            inner join Tag ot with ot.Id = mo.TagId
        where t.Name = :tagName and ot.Id <> t.Id and m.ParentMessageId is null and m.CreatorPersonId <> :personId and (m.CreatorPersonId in (select k1.Person2Id from Person_knows_Person k1 where k1.Person1Id = :personId) or m.CreatorPersonId in (select k2.Person2Id from Person_knows_Person k1 inner join Person_knows_Person k2 with k2.Person1Id = k1.Person2Id where k1.Person1Id = :personId))
        group by ot.Name
        order by PostCount desc, ot.Name asc
        """)
        .SetParameter("tagName", tagName)
        .SetParameter("personId", personId)
        .SetMaxResults(10);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select ot.Name as OtherTagName, count(distinct m.Id) as PostCount
from Message m
    inner join Message_hasTag_Tag mt with mt.MessageId = m.Id
    inner join Tag t with t.Id = mt.TagId
    inner join Message_hasTag_Tag mo with mo.MessageId = m.Id
    inner join Tag ot with ot.Id = mo.TagId
where t.Name = :tagName and ot.Id <> t.Id and m.ParentMessageId is null and m.CreatorPersonId <> :personId and (m.CreatorPersonId in (select k1.Person2Id from Person_knows_Person k1 where k1.Person1Id = :personId) or m.CreatorPersonId in (select k2.Person2Id from Person_knows_Person k1 inner join Person_knows_Person k2 with k2.Person1Id = k1.Person2Id where k1.Person1Id = :personId))
group by ot.Name
order by PostCount desc, ot.Name asc
```

FILE: LdbcIc6LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace LdbcSnb;

public static class LdbcIc6LinqQuery
{
public static IQueryable LdbcIc6(ISession session, string tagName, long personId)
{
    return session.Query<Message>()
        .Join(session.Query<Message_hasTag_Tag>(), m => m.Id, mt => mt.MessageId, (m, mt) => new { m, mt })
        .Join(session.Query<Tag>(), row => row.mt.TagId, t => t.Id, (row, t) => new { row.m, row.mt, t })
        .Join(session.Query<Message_hasTag_Tag>(), row => row.m.Id, mo => mo.MessageId, (row, mo) => new { row.m, row.mt, row.t, mo })
        .Join(session.Query<Tag>(), row => row.mo.TagId, ot => ot.Id, (row, ot) => new { row.m, row.mt, row.t, row.mo, ot })
        .Where(row => row.t.Name == tagName && row.ot.Id != row.t.Id && row.m.ParentMessageId == null && row.m.CreatorPersonId != personId && (session.Query<Person_knows_Person>().Where(k1 => k1.Person1Id == personId).Select(k1 => k1.Person2Id).Contains(row.m.CreatorPersonId) || session.Query<Person_knows_Person>().Join(session.Query<Person_knows_Person>(), k1 => k1.Person2Id, k2 => k2.Person1Id, (k1, k2) => new { k1, k2 }).Where(t => t.k1.Person1Id == personId).Select(t => t.k2.Person2Id).Contains(row.m.CreatorPersonId)))
        .GroupBy(row => row.ot.Name)
        .Select(g => new { OtherTagName = g.Key, PostCount = g.Select(row => row.m.Id).Distinct().Count() })
        .OrderByDescending(p => p.PostCount)
        .ThenBy(p => p.OtherTagName)
        .Take(10);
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
    "Incompleteness (Message): The catalog states the foreign key FK_Message_ParentMessage towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_RootPost towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message_hasTag_Tag): The catalog states the foreign key FK_Message_hasTag_Tag_Message towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message_hasTag_Tag): The catalog states the foreign key FK_Message_hasTag_Tag_Tag towards 'Tag', but the entity has no navigation property of that type; the relation is not generated.",
    "Supplied (Message_hasTag_Tag): The whole primary key of '{{schema}}.Message_hasTag_Tag' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015)."
  ]
}
```
