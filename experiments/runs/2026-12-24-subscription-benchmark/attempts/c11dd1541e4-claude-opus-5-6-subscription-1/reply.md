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

FILE: Person.cs | CSharpEntity
```csharp
using System;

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

</hibernate-mapping>
```

FILE: LdbcIs7.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIs7Query
{
    private const string Hql = """
        select c.Id as CommentId,
               c.Content as CommentContent,
               c.CreationDate as CommentCreationDate,
               ra.Id as ReplyAuthorId,
               ra.FirstName as ReplyAuthorFirstName,
               ra.LastName as ReplyAuthorLastName,
               case when exists (select k.Person1Id from Person_knows_Person as k
                                 where k.Person1Id = m.CreatorPersonId and k.Person2Id = c.CreatorPersonId)
                    then 1 else 0 end as ReplyAuthorKnowsOriginalMessageAuthor
        from Message as m, Message as c, Person as ra
        where c.ParentMessageId = m.Id
          and ra.Id = c.CreatorPersonId
          and m.Id = :messageId
        order by c.CreationDate desc, ra.Id asc
        """;

    public static IQuery LdbcIs7(ISession session, long messageId)
    {
        return session.CreateQuery(Hql)
            .SetInt64("messageId", messageId);
    }
}
```

FILE: LdbcIs7.hql | HqlQuery
```sql
select c.Id as CommentId,
       c.Content as CommentContent,
       c.CreationDate as CommentCreationDate,
       ra.Id as ReplyAuthorId,
       ra.FirstName as ReplyAuthorFirstName,
       ra.LastName as ReplyAuthorLastName,
       case when exists (select k.Person1Id from Person_knows_Person as k
                         where k.Person1Id = m.CreatorPersonId and k.Person2Id = c.CreatorPersonId)
            then 1 else 0 end as ReplyAuthorKnowsOriginalMessageAuthor
from Message as m, Message as c, Person as ra
where c.ParentMessageId = m.Id
  and ra.Id = c.CreatorPersonId
  and m.Id = :messageId
order by c.CreationDate desc, ra.Id asc
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was not used in the translation.",
    "The interface supplied environment details (working directory, platform, shell, operating system version, notes on handling downloaded files) and the current date; they were not used in the translation.",
    "The interface supplied a system instruction about the model's writing speed and time estimates; it was not used in the translation."
  ],
  "assumptions": [
    "Person.Birthday is declared as DateTime instead of DateOnly and mapped with the NHibernate type Date, because I was not certain that NHibernate 5.7.0 maps DateOnly out of the box. The column stays DATE and the query does not read it.",
    "The parameter messageId is typed long, because it is compared with the BIGINT column Message.Id.",
    "The class that holds the query method is named LdbcIs7Query, because a C# member cannot have the same name as its enclosing class; the method keeps the name LdbcIs7.",
    "The inner joins of the source are written as a comma-separated from clause with the join conditions in the where clause, which is equivalent for inner joins. The foreign keys stay plain scalar properties as in the input, and no associations were added.",
    "Person_knows_Person is mapped with a composite-id over Person1Id and Person2Id, so the class overrides Equals and GetHashCode on these two properties.",
    "The primary keys are mapped with the generator 'assigned', because the tables have no identity columns.",
    "VARCHAR columns are mapped as AnsiString and NVARCHAR columns as String.",
    "ReplyAuthorKnowsOriginalMessageAuthor is returned as an Int32 with the value 1 or 0, as in the source query.",
    "The code was neither compiled nor run."
  ]
}
```