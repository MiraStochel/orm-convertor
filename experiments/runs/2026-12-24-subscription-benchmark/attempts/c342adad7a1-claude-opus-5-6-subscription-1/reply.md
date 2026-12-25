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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is Message_hasTag_Tag other
            && MessageId == other.MessageId
            && TagId == other.TagId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(MessageId, TagId);
    }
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is Person_knows_Person other
            && Person1Id == other.Person1Id
            && Person2Id == other.Person2Id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Person1Id, Person2Id);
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
    <property name="FirstName" column="FirstName" type="String" length="80" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="80" not-null="true" />
    <property name="Gender" column="Gender" type="AnsiString" length="10" not-null="true" />
    <property name="Birthday" column="Birthday" type="Date" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" length="40" not-null="true" />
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
    <property name="Name" column="Name" type="String" length="256" not-null="true" />
    <property name="Url" column="Url" type="String" length="256" not-null="true" />
    <property name="Type" column="Type" type="AnsiString" length="12" not-null="true" />
    <property name="PartOfPlaceId" column="PartOfPlaceId" type="Int64" />
  </class>

  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="256" not-null="true" />
    <property name="Url" column="Url" type="String" length="256" not-null="true" />
    <property name="TypeTagClassId" column="TypeTagClassId" type="Int64" not-null="true" />
  </class>

  <class name="TagClass" table="TagClass" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="256" not-null="true" />
    <property name="Url" column="Url" type="String" length="256" not-null="true" />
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
    private const string Hql = """
        select e.Id as ExpertCandidatePersonId, t.Name as TagName, count(distinct m.Id) as MessageCount
        from Person e, Place ci, Place co, Message m, Message_hasTag_Tag mt, Tag t
        where ci.Id = e.LocationCityId
          and co.Id = ci.PartOfPlaceId
          and m.CreatorPersonId = e.Id
          and mt.MessageId = m.Id
          and t.Id = mt.TagId
          and co.Name = :country
          and e.Id <> :personId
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
                      where ctt.Id = ct.TagId
                        and tc.Id = ctt.TypeTagClassId
                        and ct.MessageId = m.Id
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
```sql
select e.Id as ExpertCandidatePersonId, t.Name as TagName, count(distinct m.Id) as MessageCount
from Person e, Place ci, Place co, Message m, Message_hasTag_Tag mt, Tag t
where ci.Id = e.LocationCityId
  and co.Id = ci.PartOfPlaceId
  and m.CreatorPersonId = e.Id
  and mt.MessageId = m.Id
  and t.Id = mt.TagId
  and co.Name = :country
  and e.Id <> :personId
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
              where ctt.Id = ct.TagId
                and tc.Id = ctt.TypeTagClassId
                and ct.MessageId = m.Id
                and tc.Name = :tagClass)
group by e.Id, t.Name
order by count(distinct m.Id) desc, t.Name asc, e.Id asc
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface: agent identity (Claude Agent SDK), a note on time estimates, model name and knowledge cutoff; only the model name was used, for this report",
    "Environment details supplied by the interface: working directory, operating system, shell, current date; ignored",
    "The user's email address, attached automatically by the interface; ignored"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate alone.",
    "TOP (100) is expressed with SetMaxResults(100) in the query method, so the .hql file does not contain the limit.",
    "The inner joins are written as comma-separated entities with the join conditions in the where clause, because the entities map foreign keys as plain values and not as associations; for inner joins this is equivalent.",
    "Foreign key columns stay scalar properties under the names of the input; no many-to-one associations were added.",
    "Person.Birthday is a DateTime mapped with the NHibernate type Date instead of the DateOnly of the input, because I was not certain of built-in DateOnly support in this version; the property name and the column are unchanged, and the query does not read it.",
    "personId is declared as long, since the columns it is compared with are BIGINT; an int argument converts implicitly.",
    "MessageCount comes back as a 64-bit integer, because count in HQL returns Int64, while COUNT in T-SQL returns INT; the values are the same.",
    "The order by clause repeats count(distinct m.Id) instead of using the alias MessageCount; the order is the same.",
    "Message_hasTag_Tag and Person_knows_Person use a composite-id over their two key columns and therefore override Equals and GetHashCode.",
    "Identifiers use the assigned generator, because the tables have no identity columns.",
    "VARCHAR columns are mapped as AnsiString and NVARCHAR columns as String.",
    "The class holding the query method is named LdbcBi10Query, because a C# class cannot contain a method with its own name."
  ]
}
```