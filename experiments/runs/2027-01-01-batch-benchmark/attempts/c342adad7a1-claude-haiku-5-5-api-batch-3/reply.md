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

    public virtual DateOnly Birthday { get; set; }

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

  <class name="Message" schema="{{schema}}" table="Message">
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

  <class name="Message_hasTag_Tag" schema="{{schema}}" table="Message_hasTag_Tag">
    <composite-id>
      <key-property name="MessageId" column="MessageId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
  </class>

  <class name="Person" schema="{{schema}}" table="Person">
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

  <class name="Person_knows_Person" schema="{{schema}}" table="Person_knows_Person">
    <composite-id>
      <key-property name="Person1Id" column="Person1Id" />
      <key-property name="Person2Id" column="Person2Id" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" not-null="true" />
  </class>

  <class name="Place" schema="{{schema}}" table="Place">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Url" column="Url" not-null="true" />
    <property name="Type" column="Type" not-null="true" />
    <property name="PartOfPlaceId" column="PartOfPlaceId" />
  </class>

  <class name="Tag" schema="{{schema}}" table="Tag">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Url" column="Url" not-null="true" />
    <property name="TypeTagClassId" column="TypeTagClassId" not-null="true" />
  </class>

  <class name="TagClass" schema="{{schema}}" table="TagClass">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Url" column="Url" not-null="true" />
    <property name="SubclassOfTagClassId" column="SubclassOfTagClassId" />
  </class>

</hibernate-mapping>
```

FILE: LdbcBi10.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcBi10Queries
{
    private const string Hql = """
select e.Id, t.Name, count(distinct m.Id)
from Person e, Place ci, Place co, Message m, Message_hasTag_Tag mt, Tag t
where co.Name = :country
  and e.Id <> :personId
  and ci.Id = e.LocationCityId
  and co.Id = ci.PartOfPlaceId
  and m.CreatorPersonId = e.Id
  and mt.MessageId = m.Id
  and t.Id = mt.TagId
  and (e.Id in (select k3.Person2Id
                from Person_knows_Person k1, Person_knows_Person k2, Person_knows_Person k3
                where k2.Person1Id = k1.Person2Id
                  and k3.Person1Id = k2.Person2Id
                  and k1.Person1Id = :personId)
       or e.Id in (select k4.Person2Id
                   from Person_knows_Person k1, Person_knows_Person k2, Person_knows_Person k3, Person_knows_Person k4
                   where k2.Person1Id = k1.Person2Id
                     and k3.Person1Id = k2.Person2Id
                     and k4.Person1Id = k3.Person2Id
                     and k1.Person1Id = :personId))
  and e.Id not in (select k1.Person2Id
                   from Person_knows_Person k1
                   where k1.Person1Id = :personId)
  and e.Id not in (select k2.Person2Id
                   from Person_knows_Person k1, Person_knows_Person k2
                   where k2.Person1Id = k1.Person2Id
                     and k1.Person1Id = :personId)
  and exists (select ct.TagId
              from Message_hasTag_Tag ct, Tag ctt, TagClass tc
              where ct.MessageId = m.Id
                and ctt.Id = ct.TagId
                and tc.Id = ctt.TypeTagClassId
                and tc.Name = :tagClass)
group by e.Id, t.Name
order by count(distinct m.Id) desc, t.Name asc, e.Id asc
""";

    public static IQuery LdbcBi10(ISession session, long personId, string country, string tagClass)
    {
        return session.CreateQuery(Hql)
            .SetInt64("personId", personId)
            .SetString("country", country)
            .SetString("tagClass", tagClass)
            .SetMaxResults(100);
    }
}
```

FILE: LdbcBi10.hql | HqlQuery
```hql
select e.Id, t.Name, count(distinct m.Id)
from Person e, Place ci, Place co, Message m, Message_hasTag_Tag mt, Tag t
where co.Name = :country
  and e.Id <> :personId
  and ci.Id = e.LocationCityId
  and co.Id = ci.PartOfPlaceId
  and m.CreatorPersonId = e.Id
  and mt.MessageId = m.Id
  and t.Id = mt.TagId
  and (e.Id in (select k3.Person2Id
                from Person_knows_Person k1, Person_knows_Person k2, Person_knows_Person k3
                where k2.Person1Id = k1.Person2Id
                  and k3.Person1Id = k2.Person2Id
                  and k1.Person1Id = :personId)
       or e.Id in (select k4.Person2Id
                   from Person_knows_Person k1, Person_knows_Person k2, Person_knows_Person k3, Person_knows_Person k4
                   where k2.Person1Id = k1.Person2Id
                     and k3.Person1Id = k2.Person2Id
                     and k4.Person1Id = k3.Person2Id
                     and k1.Person1Id = :personId))
  and e.Id not in (select k1.Person2Id
                   from Person_knows_Person k1
                   where k1.Person1Id = :personId)
  and e.Id not in (select k2.Person2Id
                   from Person_knows_Person k1, Person_knows_Person k2
                   where k2.Person1Id = k1.Person2Id
                     and k1.Person1Id = :personId)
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
  "model": "Claude (Anthropic), exact model version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcBi10 is translated to HQL, not to native SQL or LINQ. The C# class is named LdbcBi10Queries because a member cannot carry the name of its enclosing class; the method is LdbcBi10.",
    "The HQL text is held as a raw string constant in LdbcBi10.cs and also written to LdbcBi10.hql, so both carry the same text.",
    "personId is declared as long and bound with SetInt64; an int passed by the caller converts implicitly. country and tagClass are bound with SetString.",
    "TOP (100) is translated as SetMaxResults(100) on the query. The ORDER BY clause covers every grouping column and the count, so the first 100 rows are determined.",
    "ORDER BY MessageCount is written as the aggregate expression count(distinct m.Id), because HQL does not resolve select aliases in ORDER BY.",
    "The joins are theta-style joins in the from clause with their conditions in the where clause, since the entities carry only scalar properties and no many-to-one associations are mapped. The semantics are the same as the inner joins of the source.",
    "The IN, NOT IN and EXISTS subqueries are translated one to one; the Person2Id and Person1Id columns are NOT NULL, so NOT IN has no NULL pitfall.",
    "The entity Birthday is DateOnly. The mapping leaves its type to reflection, which assumes that NHibernate 5.7.0 registers a DateOnly type by default.",
    "Message_hasTag_Tag and Person_knows_Person have composite ids written as composite-id with key-property elements and no class attribute, so the entity class itself serves as the component identifier. No Equals or GetHashCode overrides are added, because the entity files carry no extra members.",
    "Every mapped class carries schema=\"{{schema}}\" and table names equal to the class names. The mapping root has no assembly attribute, as the rules require.",
    "The entity ids use the assigned generator, since the database supplies no identity or sequence.",
    "Only the columns listed in the input are mapped. No column is quoted, because no column or table name in the input is a reserved word in SQL Server and hbm2ddl.keywords is none.",
    "The entity classes keep the namespace LdbcSnb of the input. All query files use the same namespace.",
    "No native SQL file is emitted, because no query uses session.CreateSQLQuery."
  ]
}
```