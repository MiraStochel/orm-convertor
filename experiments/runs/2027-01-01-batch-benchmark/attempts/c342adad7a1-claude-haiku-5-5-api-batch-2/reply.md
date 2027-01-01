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

  <class name="LdbcSnb.Message_hasTag_Tag" table="Message_hasTag_Tag" schema="{{schema}}">
    <composite-id>
      <key-property name="MessageId" column="MessageId" type="Int64" />
      <key-property name="TagId" column="TagId" type="Int64" />
    </composite-id>
  </class>

  <class name="LdbcSnb.Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="String" length="80" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="80" not-null="true" />
    <property name="Gender" column="Gender" type="AnsiString" length="10" not-null="true" />
    <property name="Birthday" column="Birthday" type="DateOnly" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" length="40" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" type="Int64" not-null="true" />
  </class>

  <class name="LdbcSnb.Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id>
      <key-property name="Person1Id" column="Person1Id" type="Int64" />
      <key-property name="Person2Id" column="Person2Id" type="Int64" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
  </class>

  <class name="LdbcSnb.Place" table="Place" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="256" not-null="true" />
    <property name="Url" column="Url" type="String" length="256" not-null="true" />
    <property name="Type" column="Type" type="AnsiString" length="12" not-null="true" />
    <property name="PartOfPlaceId" column="PartOfPlaceId" type="Int64" />
  </class>

  <class name="LdbcSnb.Tag" table="Tag" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="256" not-null="true" />
    <property name="Url" column="Url" type="String" length="256" not-null="true" />
    <property name="TypeTagClassId" column="TypeTagClassId" type="Int64" not-null="true" />
  </class>

  <class name="LdbcSnb.TagClass" table="TagClass" schema="{{schema}}">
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

public static class LdbcBi10Queries
{
    public static IQuery LdbcBi10(ISession session, long personId, string country, string tagClass)
    {
        const string hql = """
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
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The LdbcBi10 SQL is translated to HQL (not native SQL), so no SqlQuery file is written. The HQL uses theta-style joins (from-list with where conditions) and subqueries that mirror the SQL joins and EXISTS one-to-one.",
    "TOP (100) is realized with SetMaxResults(100) in the query method; the MsSql2012Dialect renders it as OFFSET 0 ROWS FETCH NEXT 100 ROWS ONLY after the ORDER BY, which is the same row set.",
    "ORDER BY uses the aggregate expression count(distinct m.Id) instead of the alias MessageCount, because HQL alias references in ORDER BY are not relied on.",
    "The select clause has no aliases; rows are read by position (ExpertCandidatePersonId, TagName, MessageCount) as object[] with Int64, string, Int64.",
    "personId is declared as long (the entity keys are BIGINT); a caller passing an int converts implicitly. Parameters are set with SetParameter, whose type is guessed from the value (long to Int64, string to String).",
    "Foreign-key columns (CreatorPersonId, LocationCountryId, ParentMessageId, RootPostId, ContainerForumId, LocationCityId, PartOfPlaceId, TypeTagClassId, SubclassOfTagClassId) are mapped as plain scalar properties, not as many-to-one associations; no cascades, no lazy loading of related entities.",
    "Composite keys of Message_hasTag_Tag and Person_knows_Person are mapped with composite-id on the entity class itself; the HQL refers to key properties such as ct.TagId and k1.Person1Id directly.",
    "The entity and HQL names are the unqualified class names (auto-import is on by default), e.g. Person, Place, Message, Tag, TagClass, Message_hasTag_Tag, Person_knows_Person.",
    "Birthday is mapped with type DateOnly, assuming NHibernate 5.7.0 provides a DateOnly type under that name. It is not used by the query.",
    "DateTime properties use the DateTime type; the column is DATETIME2(3), so no sql-type is written. Reads are unaffected; the query does not compare these columns.",
    "The mapping is one file, LdbcSnb.hbm.xml, with a class element per entity; class names are written without an assembly, as the root element carries no assembly attribute.",
    "The string comparisons (co.Name = :country, tc.Name = :tagClass) and the row-level semantics are left to the database with the same column collation (Latin1_General_100_BIN2) as the SQL source, so the results are the same.",
    "The entity files and the query file use the namespace LdbcSnb, the namespace of the input; the query class is named LdbcBi10Queries because the method is named LdbcBi10.",
    "The HQL text is repeated as a raw string literal inside the C# method and as the separate LdbcBi10.hql file; both are identical.",
    "No table is created, altered or dropped; {{schema}} is written in every table attribute and in the mapping schema attributes."
  ]
}
```