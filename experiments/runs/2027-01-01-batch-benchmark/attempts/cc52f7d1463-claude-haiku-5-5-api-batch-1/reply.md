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

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class Person_knows_Person
{
    public virtual long Person1Id { get; set; }

    public virtual long Person2Id { get; set; }

    public virtual DateTime CreationDate { get; set; }

    public override bool Equals(object? obj) =>
        obj is Person_knows_Person other
        && Person1Id == other.Person1Id
        && Person2Id == other.Person2Id;

    public override int GetHashCode() => HashCode.Combine(Person1Id, Person2Id);
}
```

FILE: Mapping.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="LdbcSnb.Message" schema="{{schema}}" table="Message">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" length="40" not-null="true" />
    <property name="Content" column="Content" length="2000" />
    <property name="ImageFile" column="ImageFile" type="AnsiString" length="256" />
    <property name="Length" column="Length" type="Int32" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" type="Int64" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" type="Int64" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" type="Int64" />
    <property name="RootPostId" column="RootPostId" type="Int64" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" type="Int64" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" type="AnsiString" length="40" />
  </class>

  <class name="LdbcSnb.Person" schema="{{schema}}" table="Person">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" length="80" not-null="true" />
    <property name="LastName" column="LastName" length="80" not-null="true" />
    <property name="Gender" column="Gender" type="AnsiString" length="10" not-null="true" />
    <property name="Birthday" column="Birthday" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" length="40" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" length="40" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" type="Int64" not-null="true" />
  </class>

  <class name="LdbcSnb.Person_knows_Person" schema="{{schema}}" table="Person_knows_Person">
    <composite-id mapped="true">
      <key-property name="Person1Id" column="Person1Id" type="Int64" />
      <key-property name="Person2Id" column="Person2Id" type="Int64" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: LdbcIc9.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIc9Queries
{
    public static IQuery LdbcIc9(ISession session, long personId, DateTime maxDate)
    {
        const string hql = """
            select p.Id, p.FirstName, p.LastName, m.Id, coalesce(m.Content, m.ImageFile), m.CreationDate
            from Message m, Person p
            where p.Id = m.CreatorPersonId
              and m.CreationDate < :maxDate
              and p.Id <> :personId
              and (p.Id in (select k1.Person2Id from Person_knows_Person k1 where k1.Person1Id = :personId)
                   or p.Id in (select k4.Person2Id from Person_knows_Person k3, Person_knows_Person k4
                               where k3.Person1Id = :personId and k4.Person1Id = k3.Person2Id))
            order by m.CreationDate desc, m.Id asc
            """;

        IQuery query = session.CreateQuery(hql);
        query.SetParameter("personId", personId);
        query.SetParameter("maxDate", maxDate, NHibernateUtil.DateTime2);
        query.SetMaxResults(20);
        return query;
    }
}
```

FILE: LdbcIc9.hql | HqlQuery
```hql
select p.Id, p.FirstName, p.LastName, m.Id, coalesce(m.Content, m.ImageFile), m.CreationDate
from Message m, Person p
where p.Id = m.CreatorPersonId
  and m.CreationDate < :maxDate
  and p.Id <> :personId
  and (p.Id in (select k1.Person2Id from Person_knows_Person k1 where k1.Person1Id = :personId)
       or p.Id in (select k4.Person2Id from Person_knows_Person k3, Person_knows_Person k4
                   where k3.Person1Id = :personId and k4.Person1Id = k3.Person2Id))
order by m.CreationDate desc, m.Id asc
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity namespace is LdbcSnb, as in the input.",
    "Person_knows_Person has a composite key, mapped as a mapped composite-id (mapped=\"true\") on the entity itself; the entity overrides Equals and GetHashCode over both key properties. This is the only entity with overrides.",
    "Message and Person have no navigation associations; foreign-key columns are mapped as plain properties, so the joins are theta joins in HQL (from Message m, Person p where p.Id = m.CreatorPersonId).",
    "The C# class holding the query is named LdbcIc9Queries because a method cannot carry the name of its enclosing class; the method is LdbcIc9 as required.",
    "The parameter personId is typed long, since Person.Id is BIGINT; the caller passes an integer value, which converts implicitly.",
    "maxDate is bound with NHibernateUtil.DateTime2 so that the comparison with the DATETIME2(3) column keeps full precision. This assumes NHibernate 5.7 exposes NHibernateUtil.DateTime2 and its IType overload of SetParameter.",
    "TOP (20) is translated as SetMaxResults(20) in the query method; MsSql2012Dialect renders it as OFFSET/FETCH, which is valid because the HQL has an order by clause. The method thus does more than return CreateQuery with parameters set.",
    "The HQL text is written once as a raw string literal in the C# file and once as the HqlQuery file; the two are identical.",
    "The query is HQL and returns projected rows as object arrays in the field order given; the LINQ form is not used because its result is a projection and no entity type matches it.",
    "VARCHAR columns are mapped with the AnsiString type; NVARCHAR columns use the default string type; DATETIME2 columns use the DateTime type, which reads exactly from datetime2(3).",
    "Birthday (DateOnly) is mapped without an explicit type, relying on NHibernate 5.3+ support for DateOnly (mapped to a date column).",
    "Integer and long properties, and the nullable long ParentMessageId, are mapped without explicit types where the heuristic type is correct; not-null attributes are informative only.",
    "The HQL subqueries rename the source aliases of the second subquery (k1, k2 become k3, k4) to avoid reuse of an alias name; the semantics are unchanged.",
    "The schema {{schema}} is written on every class element; the HQL refers to entities by name and contains no table names.",
    "No native SQL query is used, so no SqlQuery file is included; the input LdbcIc9.sql is replaced by the HQL translation."
  ]
}
```