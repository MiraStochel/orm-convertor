FILE: LdbcSnb.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
  <class name="Message" table="Message" schema="{{schema}}">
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

  <class name="Message_hasTag_Tag" table="Message_hasTag_Tag" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="MessageId" column="MessageId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
  </class>

  <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="Person1Id" column="Person1Id" />
      <key-property name="Person2Id" column="Person2Id" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" not-null="true" />
  </class>

  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="256" not-null="true" />
    <property name="Url" column="Url" length="256" not-null="true" />
    <property name="TypeTagClassId" column="TypeTagClassId" not-null="true" />
  </class>
</hibernate-mapping>
```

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

FILE: LdbcIc6.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIc6Queries
{
    private const string Hql = """
        select ot.Name, count(distinct m.Id)
        from Message m, Message_hasTag_Tag mt, Tag t, Message_hasTag_Tag mo, Tag ot
        where mt.MessageId = m.Id
          and t.Id = mt.TagId
          and mo.MessageId = m.Id
          and ot.Id = mo.TagId
          and t.Name = :tagName
          and ot.Id <> t.Id
          and m.ParentMessageId is null
          and m.CreatorPersonId <> :personId
          and (m.CreatorPersonId in (select k1.Person2Id from Person_knows_Person k1 where k1.Person1Id = :personId)
               or m.CreatorPersonId in (select k2.Person2Id from Person_knows_Person k1, Person_knows_Person k2
                                        where k2.Person1Id = k1.Person2Id and k1.Person1Id = :personId))
        group by ot.Name
        order by count(distinct m.Id) desc, ot.Name asc
        """;

    public static IQuery LdbcIc6(ISession session, long personId, string tagName)
    {
        return session.CreateQuery(Hql)
            .SetParameter("personId", personId)
            .SetParameter("tagName", tagName)
            .SetMaxResults(10);
    }
}
```

FILE: LdbcIc6.hql | HqlQuery
```
select ot.Name, count(distinct m.Id)
from Message m, Message_hasTag_Tag mt, Tag t, Message_hasTag_Tag mo, Tag ot
where mt.MessageId = m.Id
  and t.Id = mt.TagId
  and mo.MessageId = m.Id
  and ot.Id = mo.TagId
  and t.Name = :tagName
  and ot.Id <> t.Id
  and m.ParentMessageId is null
  and m.CreatorPersonId <> :personId
  and (m.CreatorPersonId in (select k1.Person2Id from Person_knows_Person k1 where k1.Person1Id = :personId)
       or m.CreatorPersonId in (select k2.Person2Id from Person_knows_Person k1, Person_knows_Person k2
                                where k2.Person1Id = k1.Person2Id and k1.Person1Id = :personId))
group by ot.Name
order by count(distinct m.Id) desc, ot.Name asc
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is written in HQL (CSharpQuery plus HqlQuery files); the HQL text is embedded as a constant in the C# file and also given as LdbcIc6.hql.",
    "The method LdbcIc6 lives in the static class LdbcIc6Queries, because a member cannot have the name of its enclosing type.",
    "personId is typed as long because the column CreatorPersonId and the related keys are BIGINT; tagName is a string.",
    "HQL has no TOP, so SetMaxResults(10) is called inside the method in addition to the parameters; without it the row count would differ from the source's TOP (10).",
    "The ORDER BY uses the aggregate expression count(distinct m.Id) instead of the select alias PostCount, to avoid depending on alias resolution in HQL.",
    "COUNT in NHibernate yields a 64-bit integer (long) while the source COUNT yields int; the values are the same, only the .NET type differs.",
    "The ordering is total because the GROUP BY key ot.Name is unique per group, so TOP 10 selects the same rows as the source.",
    "Message self-references (ParentMessageId, RootPostId) are mapped as plain scalar properties, not as many-to-one associations, because the query uses only the ids.",
    "Person has no table in the input and is therefore not mapped; the Person_knows_Person table is mapped with a composite id.",
    "The composite identifiers of Message_hasTag_Tag and Person_knows_Person are declared with composite-id mapped=\"true\", so the entity class itself carries the key properties.",
    "Date columns DATETIME2(3) are mapped as the default .NET DateTime type (no explicit type attribute), which reads them correctly; the query does not filter on dates.",
    "All entity and mapping names are kept as in the input; the mapping file uses short class names with auto-import (default) and the namespace LdbcSnb; no assembly attribute is written.",
    "Nullable reference types are applied as in the input; the non-nullable string properties keep their empty-string initializers.",
    "The HQL uses implicit theta-style joins and entity names, so it needs no association mappings.",
    "Precision and collation behaviour are those of the same SQL Server database, since the HQL is translated to T-SQL against the same tables and the same Latin1_General_100_BIN2 columns."
  ]
}
```