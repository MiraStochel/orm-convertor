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

FILE: Message.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="String" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="String" length="40" not-null="true" />
    <property name="Content" column="Content" type="String" length="2000" />
    <property name="ImageFile" column="ImageFile" type="String" length="256" />
    <property name="Length" column="Length" type="Int32" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" type="Int64" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" type="Int64" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" type="Int64" />
    <property name="RootPostId" column="RootPostId" type="Int64" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" type="Int64" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" type="String" length="40" />
  </class>
</hibernate-mapping>
```

FILE: Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="String" length="80" not-null="true" />
    <property name="LastName" column="LastName" type="String" length="80" not-null="true" />
    <property name="Gender" column="Gender" type="String" length="10" not-null="true" />
    <property name="Birthday" column="Birthday" type="NHibernate.Type.DateOnlyType, NHibernate" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="String" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="String" length="40" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" type="Int64" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: LdbcIs2.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIs2Queries
{
    private const string Hql = """
        select m.Id, coalesce(m.Content, m.ImageFile), m.CreationDate, r.Id,
               a.Id, a.FirstName, a.LastName
        from Message m, Message r, Person a
        where r.Id = m.RootPostId and a.Id = r.CreatorPersonId and m.CreatorPersonId = :personId
        order by m.CreationDate desc, m.Id desc
        """;

    public static IQuery LdbcIs2(ISession session, long personId)
    {
        return session.CreateQuery(Hql)
            .SetInt64("personId", personId)
            .SetMaxResults(10);
    }
}
```

FILE: LdbcIs2.hql | HqlQuery
```hql
select m.Id, coalesce(m.Content, m.ImageFile), m.CreationDate, r.Id,
       a.Id, a.FirstName, a.LastName
from Message m, Message r, Person a
where r.Id = m.RootPostId and a.Id = r.CreatorPersonId and m.CreatorPersonId = :personId
order by m.CreationDate desc, m.Id desc
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace LdbcSnb kept from the input; entity classes use virtual properties and no attributes, as required.",
    "Id columns are mapped with the assigned generator, since the tables have no identity or sequence.",
    "Foreign key columns (CreatorPersonId, ParentMessageId, RootPostId, LocationCountryId, LocationCityId, ContainerForumId) are mapped as plain scalar properties, as the input has no navigation properties; no many-to-one associations or cascades are defined.",
    "Birthday (DATE) is mapped with the type NHibernate.Type.DateOnlyType, assumed to exist in NHibernate 5.7.0.",
    "Basic type names used are Int64, Int32, String and DateTime; string lengths are given as length attributes only, without sql-type.",
    "personId is typed long because CreatorPersonId is BIGINT; the caller passes a 64-bit integer.",
    "The C# class holding the query is named LdbcIs2Queries, because a C# member cannot have the same name as its enclosing class; the method is named LdbcIs2 as the source query.",
    "The TOP (10) of the source is realized by SetMaxResults(10) on the IQuery returned by the method; the method still returns session.CreateQuery(...) with the parameter set.",
    "The HQL joins use theta-style joins in the from clause with where conditions, instead of ad hoc join ... on clauses, to stay within well-supported HQL.",
    "Entity names in HQL are the unqualified class names, relying on the default auto-import of the mapping documents.",
    "The HQL text is embedded in the C# query file as a raw string literal and also given in the separate .hql file with the same content.",
    "The query uses HQL only, so no SqlQuery file is produced; no LINQ form is produced.",
    "No schema is created or altered; the {{schema}} placeholder is written as the schema of every table in the mapping documents."
  ]
}
```