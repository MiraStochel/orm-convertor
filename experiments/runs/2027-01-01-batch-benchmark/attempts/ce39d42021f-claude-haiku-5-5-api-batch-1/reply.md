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
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" not-null="true" />
    <property name="LocationIp" type="AnsiString">
      <column name="LocationIp" length="40" not-null="true" />
    </property>
    <property name="BrowserUsed" type="AnsiString">
      <column name="BrowserUsed" length="40" not-null="true" />
    </property>
    <property name="Content">
      <column name="Content" length="2000" not-null="false" />
    </property>
    <property name="ImageFile" type="AnsiString">
      <column name="ImageFile" length="256" not-null="false" />
    </property>
    <property name="Length" column="Length" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" not-null="false" />
    <property name="RootPostId" column="RootPostId" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" not-null="true" />
    <property name="RootPostLanguage" type="AnsiString">
      <column name="RootPostLanguage" length="40" not-null="false" />
    </property>
  </class>
</hibernate-mapping>
```

FILE: Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="FirstName">
      <column name="FirstName" length="80" not-null="true" />
    </property>
    <property name="LastName">
      <column name="LastName" length="80" not-null="true" />
    </property>
    <property name="Gender" type="AnsiString">
      <column name="Gender" length="10" not-null="true" />
    </property>
    <property name="Birthday" column="Birthday" not-null="true" />
    <property name="CreationDate" column="CreationDate" not-null="true" />
    <property name="LocationIp" type="AnsiString">
      <column name="LocationIp" length="40" not-null="true" />
    </property>
    <property name="BrowserUsed" type="AnsiString">
      <column name="BrowserUsed" length="40" not-null="true" />
    </property>
    <property name="LocationCityId" column="LocationCityId" not-null="true" />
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
        select m.Id, case when m.Content is null then m.ImageFile else m.Content end, m.CreationDate, r.Id, a.Id, a.FirstName, a.LastName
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
select m.Id, case when m.Content is null then m.ImageFile else m.Content end, m.CreationDate, r.Id, a.Id, a.FirstName, a.LastName
from Message m, Message r, Person a
where r.Id = m.RootPostId and a.Id = r.CreatorPersonId and m.CreatorPersonId = :personId
order by m.CreationDate desc, m.Id desc
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace LdbcSnb of the input is kept in the entity and query files.",
    "Entity classes keep the input's initializers (= \"\") on non-nullable strings; nullable properties carry no initializer.",
    "Only scalar columns are mapped. ParentMessageId, RootPostId and CreatorPersonId are plain properties, not associations, because the input entities have no navigation properties.",
    "The static query class is named LdbcIs2Queries because a class cannot have a member with its own name (CS0542); the method is LdbcIs2 as required.",
    "The join is written as a theta-style join in HQL (from Message m, Message r, Person a with where conditions). It is an inner join and gives the same rows as the source JOINs.",
    "COALESCE(m.Content, m.ImageFile) is written as an equivalent searched CASE expression, which HQL supports directly.",
    "TOP (10) is reproduced by SetMaxResults(10) in the C# method. The ORDER BY uses m.Id as a tie-breaker, and Id is unique, so the top 10 rows are deterministic.",
    "personId is a long (an integer matching the BIGINT keys) and is bound with SetInt64.",
    "The HQL text is embedded as a raw string constant in the C# file and is identical to LdbcIs2.hql.",
    "Entity names in HQL (Message, Person) rely on the default auto-import = true, so the unqualified names are used.",
    "Id uses the 'assigned' generator because the caller performs no inserts and the tables have no identity columns.",
    "VARCHAR columns are mapped with type AnsiString and NVARCHAR columns with the default string type, so the parameter and column types agree with the SQL Server definitions.",
    "Birthday (DateOnly) has no explicit type attribute, so NHibernate resolves it by reflection. This assumes NHibernate 5.7 provides a DateOnly type mapping to SQL DATE, which I believe it does (added in 5.3) but did not verify.",
    "DATETIME2(3) columns are mapped with the default DateTime type; the queries only read these values, so the reduced precision of DATETIME does not affect the compared rows.",
    "The mapping documents carry no assembly attribute, as the rules require; class names are therefore fully qualified (LdbcSnb.Message, LdbcSnb.Person).",
    "The table and schema names are written as Message and Person in schema {{schema}} in every mapping, and no keyword quoting is applied, as hbm2ddl.keywords = none requires."
  ]
}
```