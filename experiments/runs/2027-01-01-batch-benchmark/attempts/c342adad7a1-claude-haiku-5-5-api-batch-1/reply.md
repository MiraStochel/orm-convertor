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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="LdbcSnb.Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" not-null="true" />
    <property name="LocationIp" column="LocationIp" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" length="40" not-null="true" />
    <property name="Content" column="Content" length="2000" />
    <property name="ImageFile" column="ImageFile" length="256" />
    <property name="Length" column="Length" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" />
    <property name="RootPostId" column="RootPostId" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" length="40" />
  </class>

  <class name="LdbcSnb.Message_hasTag_Tag" table="Message_hasTag_Tag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="MessageId" column="MessageId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
  </class>

  <class name="LdbcSnb.Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" length="80" not-null="true" />
    <property name="LastName" column="LastName" length="80" not-null="true" />
    <property name="Gender" column="Gender" length="10" not-null="true" />
    <property name="Birthday" column="Birthday" not-null="true" />
    <property name="CreationDate" column="CreationDate" not-null="true" />
    <property name="LocationIp" column="LocationIp" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" length="40" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" not-null="true" />
  </class>

  <class name="LdbcSnb.Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="Person1Id" column="Person1Id" />
      <key-property name="Person2Id" column="Person2Id" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" not-null="true" />
  </class>

  <class name="LdbcSnb.Place" table="Place" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="256" not-null="true" />
    <property name="Url" column="Url" length="256" not-null="true" />
    <property name="Type" column="Type" length="12" not-null="true" />
    <property name="PartOfPlaceId" column="PartOfPlaceId" />
  </class>

  <class name="LdbcSnb.Tag" table="Tag" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="256" not-null="true" />
    <property name="Url" column="Url" length="256" not-null="true" />
    <property name="TypeTagClassId" column="TypeTagClassId" not-null="true" />
  </class>

  <class name="LdbcSnb.TagClass" table="TagClass" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="256" not-null="true" />
    <property name="Url" column="Url" length="256" not-null="true" />
    <property name="SubclassOfTagClassId" column="SubclassOfTagClassId" />
  </class>

</hibernate-mapping>
```

FILE: LdbcBi10.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcBi10Query
{
    public static IQuery LdbcBi10(ISession session, long personId, string country, string tagClass)
    {
        const string hql = """
            select e.Id, t.Name, count(distinct m.Id)
            from Person e, Place ci, Place co, Message m, Message_hasTag_Tag mt, Tag t
            where ci.Id = e.LocationCityId
              and co.Id = ci.PartOfPlaceId
              and m.CreatorPersonId = e.Id
              and mt.MessageId = m.Id
              and t.Id = mt.TagId
              and co.Name = :country
              and e.Id <> :personId
              and (e.Id in (select a3.Person2Id
                              from Person_knows_Person a1, Person_knows_Person a2, Person_knows_Person a3
                             where a2.Person1Id = a1.Person2Id
                               and a3.Person1Id = a2.Person2Id
                               and a1.Person1Id = :personId)
                   or e.Id in (select b4.Person2Id
                                 from Person_knows_Person b1, Person_knows_Person b2, Person_knows_Person b3, Person_knows_Person b4
                                where b2.Person1Id = b1.Person2Id
                                  and b3.Person1Id = b2.Person2Id
                                  and b4.Person1Id = b3.Person2Id
                                  and b1.Person1Id = :personId))
              and e.Id not in (select c1.Person2Id
                                 from Person_knows_Person c1
                                where c1.Person1Id = :personId)
              and e.Id not in (select d2.Person2Id
                                 from Person_knows_Person d1, Person_knows_Person d2
                                where d2.Person1Id = d1.Person2Id
                                  and d1.Person1Id = :personId)
              and exists (select ct.TagId
                            from Message_hasTag_Tag ct, Tag ctt, TagClass tc
                           where ctt.Id = ct.TagId
                             and tc.Id = ctt.TypeTagClassId
                             and ct.MessageId = m.Id
                             and tc.Name = :tagClass)
            group by e.Id, t.Name
            order by count(distinct m.Id) desc, t.Name asc, e.Id asc
            """;

        return session.CreateQuery(hql)
            .SetParameter("personId", personId)
            .SetParameter("country", country)
            .SetParameter("tagClass", tagClass)
            .SetMaxResults(100);
    }
}
```

FILE: LdbcBi10.hql | HqlQuery
```hql
select e.Id, t.Name, count(distinct m.Id)
from Person e, Place ci, Place co, Message m, Message_hasTag_Tag mt, Tag t
where ci.Id = e.LocationCityId
  and co.Id = ci.PartOfPlaceId
  and m.CreatorPersonId = e.Id
  and mt.MessageId = m.Id
  and t.Id = mt.TagId
  and co.Name = :country
  and e.Id <> :personId
  and (e.Id in (select a3.Person2Id
                  from Person_knows_Person a1, Person_knows_Person a2, Person_knows_Person a3
                 where a2.Person1Id = a1.Person2Id
                   and a3.Person1Id = a2.Person2Id
                   and a1.Person1Id = :personId)
       or e.Id in (select b4.Person2Id
                     from Person_knows_Person b1, Person_knows_Person b2, Person_knows_Person b3, Person_knows_Person b4
                    where b2.Person1Id = b1.Person2Id
                      and b3.Person1Id = b2.Person2Id
                      and b4.Person1Id = b3.Person2Id
                      and b1.Person1Id = :personId))
  and e.Id not in (select c1.Person2Id
                     from Person_knows_Person c1
                    where c1.Person1Id = :personId)
  and e.Id not in (select d2.Person2Id
                     from Person_knows_Person d1, Person_knows_Person d2
                    where d2.Person1Id = d1.Person2Id
                      and d1.Person1Id = :personId)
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
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcBi10.sql was translated to HQL (LdbcBi10.hql, with the same text inlined in the method), so no SqlQuery file was written. The query is a projection: each row is an object[] of ExpertCandidatePersonId (long), TagName (string), MessageCount (long).",
    "The SQL TOP (100) is applied with SetMaxResults(100) in the method, because HQL has no TOP. The ORDER BY uses the aggregate expression count(distinct m.Id) instead of the select alias MessageCount, since HQL order-by on select aliases is not relied upon. Ordering is total because GROUP BY e.Id, t.Name makes (MessageCount, t.Name, e.Id) unique per row.",
    "Joins are written as theta-style joins in HQL over entities mapped with plain id and foreign-key columns (no many-to-one associations), matching the entity classes, which expose the foreign keys as scalar properties.",
    "The method parameter personId is typed long (accepts an int argument); country and tagClass are string. Parameter names are kept as in the source.",
    "The query class is named LdbcBi10Query, because a member cannot carry the name of its enclosing class; the public static method is LdbcBi10, and the file names follow the method name (LdbcBi10.cs, LdbcBi10.hql).",
    "Subquery aliases were renamed so that no alias is reused between sibling subqueries or clashes with an outer alias; the semantics are unchanged.",
    "The composite keys of Message_hasTag_Tag and Person_knows_Person are mapped with composite-id mapped=\"true\", so the entity classes carry the key properties themselves. No Equals/GetHashCode overrides were added, since the queries return scalars and never load or compare these entities.",
    "All ids use the assigned generator, since the data supplies the keys and the translation inserts nothing.",
    "Entity names in HQL are the short class names, relying on the default auto-import=true of the mapping; the mapped entity names are the full names LdbcSnb.X.",
    "The DateOnly property Person.Birthday is mapped without an explicit type, relying on NHibernate 5.7 to map System.DateOnly to a DATE column by default; this was assumed, not verified.",
    "String lengths in the mapping follow the column sizes; nullable columns are mapped without not-null, non-null columns with not-null=\"true\". No sql-type or collation was set; the database collations apply.",
    "The root element has no assembly attribute, and one mapping file (LdbcSnb.hbm.xml) covers all entity classes. Table and schema are given as Message/Person/... in schema {{schema}}; no column or table name needed quoting, since none is a T-SQL reserved word and hbm2ddl.keywords=none.",
    "Entity classes keep the input's namespace LdbcSnb, file-scoped, with public virtual mapped properties and no attributes; the initializers of the input were kept."
  ]
}
```