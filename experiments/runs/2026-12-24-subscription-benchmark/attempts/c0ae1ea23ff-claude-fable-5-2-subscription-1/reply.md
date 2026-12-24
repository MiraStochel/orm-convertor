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
    private const string Hql = @"select ot.Name as OtherTagName, cast(count(distinct m.Id) as int) as PostCount
from Message m, Message_hasTag_Tag mt, Tag t, Message_hasTag_Tag mo, Tag ot
where mt.MessageId = m.Id
  and t.Id = mt.TagId
  and mo.MessageId = m.Id
  and ot.Id = mo.TagId
  and t.Name = :tagName
  and ot.Id <> t.Id
  and m.ParentMessageId is null
  and m.CreatorPersonId <> :personId
  and (m.CreatorPersonId in (select k.Person2Id from Person_knows_Person k where k.Person1Id = :personId)
       or m.CreatorPersonId in (select k2.Person2Id from Person_knows_Person k1, Person_knows_Person k2
                                where k2.Person1Id = k1.Person2Id and k1.Person1Id = :personId))
group by ot.Name
order by count(distinct m.Id) desc, ot.Name asc";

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
```hql
select ot.Name as OtherTagName, cast(count(distinct m.Id) as int) as PostCount
from Message m, Message_hasTag_Tag mt, Tag t, Message_hasTag_Tag mo, Tag ot
where mt.MessageId = m.Id
  and t.Id = mt.TagId
  and mo.MessageId = m.Id
  and ot.Id = mo.TagId
  and t.Name = :tagName
  and ot.Id <> t.Id
  and m.ParentMessageId is null
  and m.CreatorPersonId <> :personId
  and (m.CreatorPersonId in (select k.Person2Id from Person_knows_Person k where k.Person1Id = :personId)
       or m.CreatorPersonId in (select k2.Person2Id from Person_knows_Person k1, Person_knows_Person k2
                                where k2.Person1Id = k1.Person2Id and k1.Person1Id = :personId))
group by ot.Name
order by count(distinct m.Id) desc, ot.Name asc
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface's system prompt (agent identity, a description of the local environment such as working directory, platform, shell, OS version and current date) - ignored for the translation, apart from the model name given in this report.",
    "An automatically attached account context holding the user's e-mail address - ignored and not used."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 and is untested.",
    "TOP (10) is applied with SetMaxResults(10) on the returned IQuery; the HQL text itself (and so LdbcIc6.hql) carries no limit clause. The ordering PostCount DESC, Name ASC is total because Name is the grouping key, so the same 10 rows are selected as in the source.",
    "PostCount is written as cast(count(distinct m.Id) as int): NHibernate's SQL Server dialects render count as count_big (Int64), while T-SQL COUNT in the source returns INT. The cast makes the value an Int32 as in the source.",
    "personId is declared as long because all the id columns are BIGINT; an int argument converts implicitly. tagName is bound as a Unicode string (NVARCHAR), matching the NVARCHAR column Tag.Name.",
    "The inner joins of the source are written as HQL theta joins (comma-separated from list with the join conditions in the where clause), because the input entities carry scalar foreign-key properties and no associations; this is equivalent for inner joins.",
    "The static class is named LdbcIc6Query and its method LdbcIc6, because a C# member cannot have the name of its enclosing type.",
    "Message_hasTag_Tag and Person_knows_Person are mapped with an embedded composite-id (key-property elements without an identifier class) matching their composite primary keys; Equals and GetHashCode overrides were added to these two classes as NHibernate expects for composite identifiers.",
    "The VARCHAR columns of Message are mapped as AnsiString, the NVARCHAR columns as String, DATETIME2(3) as DateTime; identifiers use the assigned generator since the code creates no rows and the tables have no identity columns.",
    "Table and column names are left unquoted, as in the source SQL (none is a T-SQL reserved word); every class mapping carries schema=\"{{schema}}\".",
    "The table aliases inside the two subqueries were renamed (k; k1, k2) to avoid reusing an alias in sibling subqueries; select aliases OtherTagName and PostCount are kept in the HQL select clause, in the required order.",
    "'using System;' is written in the entity files that use DateTime or HashCode even though System is an implicit using of the caller; the duplicate is harmless."
  ]
}
```