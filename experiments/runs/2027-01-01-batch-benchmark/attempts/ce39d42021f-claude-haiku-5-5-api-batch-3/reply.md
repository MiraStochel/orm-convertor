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
    // Backing field of Birthday. NHibernate 5.7 has no mapping for DateOnly,
    // so the DATE column is mapped through this DateTime field (access="field").
    private DateTime _birthday;

    public virtual long Id { get; set; }

    public virtual string FirstName { get; set; } = "";

    public virtual string LastName { get; set; } = "";

    public virtual string Gender { get; set; } = "";

    public virtual DateOnly Birthday
    {
        get => DateOnly.FromDateTime(_birthday);
        set => _birthday = value.ToDateTime(TimeOnly.MinValue);
    }

    public virtual DateTime CreationDate { get; set; }

    public virtual string LocationIp { get; set; } = "";

    public virtual string BrowserUsed { get; set; } = "";

    public virtual long LocationCityId { get; set; }
}
```

FILE: Ldbc.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true">
  <class name="LdbcSnb.Message" table="Message" schema="{{schema}}">
    <id name="Id" type="Int64">
      <column name="Id" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="CreationDate" type="DateTime">
      <column name="CreationDate" sql-type="DATETIME2(3)" not-null="true" />
    </property>
    <property name="LocationIp" type="AnsiString">
      <column name="LocationIp" length="40" not-null="true" />
    </property>
    <property name="BrowserUsed" type="AnsiString">
      <column name="BrowserUsed" length="40" not-null="true" />
    </property>
    <property name="Content" type="String">
      <column name="Content" length="2000" not-null="false" />
    </property>
    <property name="ImageFile" type="AnsiString">
      <column name="ImageFile" length="256" not-null="false" />
    </property>
    <property name="Length" type="Int32">
      <column name="Length" not-null="true" />
    </property>
    <property name="CreatorPersonId" type="Int64">
      <column name="CreatorPersonId" not-null="true" />
    </property>
    <property name="LocationCountryId" type="Int64">
      <column name="LocationCountryId" not-null="true" />
    </property>
    <property name="ParentMessageId" type="Int64">
      <column name="ParentMessageId" not-null="false" />
    </property>
    <property name="RootPostId" type="Int64">
      <column name="RootPostId" not-null="true" />
    </property>
    <property name="ContainerForumId" type="Int64">
      <column name="ContainerForumId" not-null="true" />
    </property>
    <property name="RootPostLanguage" type="AnsiString">
      <column name="RootPostLanguage" length="40" not-null="false" />
    </property>
  </class>

  <class name="LdbcSnb.Person" table="Person" schema="{{schema}}">
    <id name="Id" type="Int64">
      <column name="Id" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="FirstName" type="String">
      <column name="FirstName" length="80" not-null="true" />
    </property>
    <property name="LastName" type="String">
      <column name="LastName" length="80" not-null="true" />
    </property>
    <property name="Gender" type="AnsiString">
      <column name="Gender" length="10" not-null="true" />
    </property>
    <property name="_birthday" access="field" type="DateTime">
      <column name="Birthday" sql-type="DATE" not-null="true" />
    </property>
    <property name="CreationDate" type="DateTime">
      <column name="CreationDate" sql-type="DATETIME2(3)" not-null="true" />
    </property>
    <property name="LocationIp" type="AnsiString">
      <column name="LocationIp" length="40" not-null="true" />
    </property>
    <property name="BrowserUsed" type="AnsiString">
      <column name="BrowserUsed" length="40" not-null="true" />
    </property>
    <property name="LocationCityId" type="Int64">
      <column name="LocationCityId" not-null="true" />
    </property>
  </class>
</hibernate-mapping>
```

FILE: LdbcIs2.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIs2Queries
{
    private const string hql = """
        select m.Id, case when m.Content is null then m.ImageFile else m.Content end, m.CreationDate, r.Id, a.Id, a.FirstName, a.LastName
        from LdbcSnb.Message m, LdbcSnb.Message r, LdbcSnb.Person a
        where r.Id = m.RootPostId and a.Id = r.CreatorPersonId and m.CreatorPersonId = :personId
        order by m.CreationDate desc, m.Id desc
        """;

    public static IQuery LdbcIs2(ISession session, long personId)
    {
        return session.CreateQuery(hql)
            .SetInt64("personId", personId)
            .SetMaxResults(10);
    }
}
```

FILE: LdbcIs2.hql | HqlQuery
```hql
select m.Id, case when m.Content is null then m.ImageFile else m.Content end, m.CreationDate, r.Id, a.Id, a.FirstName, a.LastName
from LdbcSnb.Message m, LdbcSnb.Message r, LdbcSnb.Person a
where r.Id = m.RootPostId and a.Id = r.CreatorPersonId and m.CreatorPersonId = :personId
order by m.CreationDate desc, m.Id desc
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace LdbcSnb of the input is kept for the entity classes, the query class and the mapping class names.",
    "Entities and the query were translated as given; the input has no navigation properties, so foreign-key columns (CreatorPersonId, ParentMessageId, RootPostId) are mapped as plain scalar properties, exactly as the input entities declare them. No many-to-one associations are added.",
    "NHibernate 5.7 has no mapping for DateOnly. Person.Birthday stays a public virtual DateOnly property (not mapped); the DATE column Birthday is mapped through the private DateTime field _birthday with access=\"field\", and the property converts between the two. This is the one place where a mapped member is not a public virtual property.",
    "VARCHAR columns are mapped with type AnsiString and NVARCHAR columns with type String, to keep the column types of the database; lengths are given on the columns. DATETIME2(3) and DATE are given as sql-type.",
    "Ids are mapped with the assigned generator, since the table defines no identity column.",
    "The mapping file carries no assembly attribute; the class names are fully qualified (LdbcSnb.Message, LdbcSnb.Person).",
    "The LdbcIs2 query is written in HQL. Entity names are the fully qualified class names (LdbcSnb.Message, LdbcSnb.Person). The inner joins are written as theta-style joins in the from clause with equality conditions in the where clause, because the entities have no associations to join on; the result rows are the same as the inner joins of the source.",
    "COALESCE(m.Content, m.ImageFile) is written as the equivalent CASE expression (case when m.Content is null then m.ImageFile else m.Content end), to avoid depending on the HQL coalesce function.",
    "TOP (10) is realised by SetMaxResults(10) on the returned query, with the same ORDER BY, so the dialect emits OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY.",
    "The parameter personId is an integer of BIGINT type (the column CreatorPersonId is BIGINT), so it is typed long and set with SetInt64.",
    "The static class holding the method is named LdbcIs2Queries, because a member cannot carry the same name as its enclosing class; the method is named LdbcIs2 as the query is.",
    "The HQL text is embedded in the C# file as a raw string constant and is also given, identical, as LdbcIs2.hql.",
    "The default lazy setting is kept (default-lazy=\"true\"), so the entity classes have a public parameterless constructor (the implicit one) and non-sealed public virtual mapped properties, as NHibernate proxies need.",
    "No SQL file is written, since the query is not written as native SQL."
  ]
}
```