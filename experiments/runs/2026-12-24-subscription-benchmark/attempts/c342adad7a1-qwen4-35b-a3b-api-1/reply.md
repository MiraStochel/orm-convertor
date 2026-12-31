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

FILE: Message_hasTag_Tag.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class Message_hasTag_Tag
{
    public virtual long MessageId { get; set; }

    public virtual long TagId { get; set; }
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

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class Person_knows_Person
{
    public virtual long Person1Id { get; set; }

    public virtual long Person2Id { get; set; }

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

FILE: LdbcSnb.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">

  <class name="Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="String" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="String" not-null="true" />
    <property name="Content" column="Content" type="String" />
    <property name="ImageFile" column="ImageFile" type="String" />
    <property name="Length" column="Length" type="Int32" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" type="Int64" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" type="Int64" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" type="Int64" />
    <property name="RootPostId" column="RootPostId" type="Int64" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" type="Int64" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" type="String" />
  </class>

  <class name="Message_hasTag_Tag" table="Message_hasTag_Tag" schema="{{schema}}">
    <composite-id>
      <key-property name="MessageId" column="MessageId" type="Int64" />
      <key-property name="TagId" column="TagId" type="Int64" />
    </composite-id>
  </class>

  <class name="Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="String" not-null="true" />
    <property name="LastName" column="LastName" type="String" not-null="true" />
    <property name="Gender" column="Gender" type="String" not-null="true" />
    <property name="Birthday" column="Birthday" type="DateTime" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="String" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="String" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" type="Int64" not-null="true" />
  </class>

  <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id>
      <key-property name="Person1Id" column="Person1Id" type="Int64" />
      <key-property name="Person2Id" column="Person2Id" type="Int64" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
  </class>

  <class name="Place" table="Place" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="Url" column="Url" type="String" not-null="true" />
    <property name="Type" column="Type" type="String" not-null="true" />
    <property name="PartOfPlaceId" column="PartOfPlaceId" type="Int64" />
  </class>

  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="Url" column="Url" type="String" not-null="true" />
    <property name="TypeTagClassId" column="TypeTagClassId" type="Int64" not-null="true" />
  </class>

  <class name="TagClass" table="TagClass" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="Url" column="Url" type="String" not-null="true" />
    <property name="SubclassOfTagClassId" column="SubclassOfTagClassId" type="Int64" />
  </class>

</hibernate-mapping>
```

FILE: LdbcBi10.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcBi10Query
{
    private const string Hql = @"select e.Id as ExpertCandidatePersonId, t.Name as TagName, count(distinct m.Id) as MessageCount
from Person e, Place ci, Place co, Message m, Message_hasTag_Tag mt, Tag t
where ci.Id = e.LocationCityId
and co.Id = ci.PartOfPlaceId
and m.CreatorPersonId = e.Id
and mt.MessageId = m.Id
and t.Id = mt.TagId
and co.Name = :country
and e.Id <> :personId
and (e.Id in (select p3.Person2Id
from Person_knows_Person p1, Person_knows_Person p2, Person_knows_Person p3
where p2.Person1Id = p1.Person2Id
and p3.Person1Id = p2.Person2Id
and p1.Person1Id = :personId)
or e.Id in (select p4.Person2Id
from Person_knows_Person p1, Person_knows_Person p2, Person_knows_Person p3, Person_knows_Person p4
where p2.Person1Id = p1.Person2Id
and p3.Person1Id = p2.Person2Id
and p4.Person1Id = p3.Person2Id
and p1.Person1Id = :personId))
and e.Id not in (select q1.Person2Id
from Person_knows_Person q1
where q1.Person1Id = :personId)
and e.Id not in (select q2.Person2Id
from Person_knows_Person q1, Person_knows_Person q2
where q2.Person1Id = q1.Person2Id
and q1.Person1Id = :personId)
and exists (select ct.TagId
from Message_hasTag_Tag ct, Tag ctt, TagClass tc
where ct.MessageId = m.Id
and ctt.Id = ct.TagId
and tc.Id = ctt.TypeTagClassId
and tc.Name = :tagClass)
group by e.Id, t.Name
order by count(distinct m.Id) desc, t.Name asc, e.Id asc";

    public static IQuery LdbcBi10(ISession session, int personId, string country, string tagClass)
    {
        return session.CreateQuery(Hql)
            .SetParameter("personId", personId)
            .SetParameter("country", country)
            .SetParameter("tagClass", tagClass)
            .SetMaxResults(100);
    }
}
```

FILE: LdbcBi10.hql | HqlQuery
```
select e.Id as ExpertCandidatePersonId, t.Name as TagName, count(distinct m.Id) as MessageCount
from Person e, Place ci, Place co, Message m, Message_hasTag_Tag mt, Tag t
where ci.Id = e.LocationCityId
and co.Id = ci.PartOfPlaceId
and m.CreatorPersonId = e.Id
and mt.MessageId = m.Id
and t.Id = mt.TagId
and co.Name = :country
and e.Id <> :personId
and (e.Id in (select p3.Person2Id
from Person_knows_Person p1, Person_knows_Person p2, Person_knows_Person p3
where p2.Person1Id = p1.Person2Id
and p3.Person1Id = p2.Person2Id
and p1.Person1Id = :personId)
or e.Id in (select p4.Person2Id
from Person_knows_Person p1, Person_knows_Person p2, Person_knows_Person p3, Person_knows_Person p4
where p2.Person1Id = p1.Person2Id
and p3.Person1Id = p2.Person2Id
and p4.Person1Id = p3.Person2Id
and p1.Person1Id = :personId))
and e.Id not in (select q1.Person2Id
from Person_knows_Person q1
where q1.Person1Id = :personId)
and e.Id not in (select q2.Person2Id
from Person_knows_Person q1, Person_knows_Person q2
where q2.Person1Id = q1.Person2Id
and q1.Person1Id = :personId)
and exists (select ct.TagId
from Message_hasTag_Tag ct, Tag ctt, TagClass tc
where ct.MessageId = m.Id
and ctt.Id = ct.TagId
and tc.Id = ctt.TypeTagClassId
and tc.Name = :tagClass)
group by e.Id, t.Name
order by count(distinct m.Id) desc, t.Name asc, e.Id asc
```

REPORT:

```json
{
  "model": "Qwen3.7",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity namespace is LdbcSnb, taken from the input files; the query file uses the same namespace.",
    "Person.Birthday is mapped as DateTime instead of the input's DateOnly: NHibernate 5.7 ships no built-in DateOnly type and the environment forbids registering a user type, so a DateOnly property could not be mapped without a custom type. LdbcBi10 never reads Birthday, so this does not affect the compared rows; the Birthday column is still mapped (to a DATE column, read as DateTime at midnight).",
    "Every table is mapped through the class schema attribute schema=\"{{schema}}\" so the placeholder is substituted before compilation; the HQL itself references mapped entities and therefore carries no literal schema name.",
    "Message_hasTag_Tag and Person_knows_Person have composite primary keys in the database, so they are mapped with <composite-id> over their two key columns; LdbcBi10 references their key parts (MessageId/TagId, Person1Id/Person2Id) in HQL join and subquery predicates.",
    "The input's inner joins are expressed in HQL as comma-separated entity aliases with equality predicates in the WHERE clause (an ad-hoc/cross join filtered by the join condition). Because every join predicate is an equality on a NOT NULL foreign key (or, for ci.PartOfPlaceId, a condition that is unknown when the value is NULL and so drops the row exactly as an INNER JOIN does), this returns the same rows as the T-SQL JOINs.",
    "TOP (100) is reproduced by calling SetMaxResults(100) on the returned IQuery (MsSql2012Dialect renders it as OFFSET/FETCH after the existing ORDER BY). The method still returns the query without enumerating it; the ORDER BY is deterministic (it ends on the unique e.Id), so the selected 100 rows match the source.",
    "The HQL projection returns each row as an object[] of ExpertCandidatePersonId (Int64), TagName (String), MessageCount (the HQL count value). NHibernate's HQL count materialises as Int64 whereas T-SQL COUNT returns int; the compared MessageCount values are numerically identical, on the assumption that rows are compared by value rather than by the CLR box type of the count column.",
    "Aliases inside HQL subqueries are renamed (p1..p4, q1, q2, ct/ctt/tc) relative to the source's reused k1..k4 names to keep every HQL alias unique across the whole query; the join conditions reference the renamed aliases consistently, preserving the original row semantics.",
    "The query method is named LdbcBi10 (the source query name) inside the public static class LdbcBi10Query; the class name is not fixed by the source and is chosen only to hold the single required static method."
  ]
}
```