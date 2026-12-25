FILE: Message.cs | CSharpEntity
```csharp
using System;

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
using System;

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

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
using System;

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

  <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id>
      <key-property name="Person1Id" column="Person1Id" type="Int64" />
      <key-property name="Person2Id" column="Person2Id" type="Int64" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
  </class>

  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="256" not-null="true" />
    <property name="Url" column="Url" type="String" length="256" not-null="true" />
    <property name="TypeTagClassId" column="TypeTagClassId" type="Int64" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: LdbcIc6.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIc6Query
{
    private const string Hql = """
        select ot.Name as OtherTagName, count(distinct m.Id) as PostCount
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
                                        where k2.Person1Id = k1.Person2Id
                                          and k1.Person1Id = :personId))
        group by ot.Name
        order by count(distinct m.Id) desc, ot.Name asc
        """;

    public static IQuery LdbcIc6(ISession session, long personId, string tagName)
    {
        return session.CreateQuery(Hql)
            .SetInt64("personId", personId)
            .SetString("tagName", tagName)
            .SetMaxResults(10);
    }
}
```

FILE: LdbcIc6.hql | HqlQuery
```sql
select ot.Name as OtherTagName, count(distinct m.Id) as PostCount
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
                                where k2.Person1Id = k1.Person2Id
                                  and k1.Person1Id = :personId))
group by ot.Name
order by count(distinct m.Id) desc, ot.Name asc
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as account context; it was ignored.",
    "The interface supplied a system prompt with environment details (working directory, platform, shell, model name, current date) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "personId is declared as long, because the columns it is compared with are BIGINT; an int argument converts implicitly.",
    "TOP (10) is translated to SetMaxResults(10) on the IQuery, because the limit is not part of the HQL text; the .hql file alone therefore does not contain the limit.",
    "PostCount comes back as Int64, because HQL count() is typed as long, while COUNT in the source returns INT; the values are the same.",
    "The inner joins are written as a comma-separated from list with the join conditions in the where clause, because the entities are mapped without associations; for inner joins the result is the same.",
    "Foreign keys are mapped as plain scalar properties, as in the input classes, and no associations were added.",
    "Message_hasTag_Tag and Person_knows_Person are mapped with a composite-id over their two key columns, embedded in the entity class; Equals and GetHashCode were added to these classes because NHibernate expects them for composite identifiers.",
    "The identifiers of Message and Tag use the generator 'assigned', because the columns are not IDENTITY columns.",
    "VARCHAR columns are mapped as AnsiString and NVARCHAR columns as String.",
    "The translation was not compiled or run."
  ]
}
```