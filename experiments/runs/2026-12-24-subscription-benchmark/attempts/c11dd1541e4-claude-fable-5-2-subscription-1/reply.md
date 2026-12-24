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

        if (obj is not Person_knows_Person other)
        {
            return false;
        }

        return Person1Id == other.Person1Id && Person2Id == other.Person2Id;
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
    <property name="Content" column="Content" type="String" length="2000" not-null="false" />
    <property name="ImageFile" column="ImageFile" type="AnsiString" length="256" not-null="false" />
    <property name="Length" column="Length" type="Int32" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" type="Int64" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" type="Int64" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" type="Int64" not-null="false" />
    <property name="RootPostId" column="RootPostId" type="Int64" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" type="Int64" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" type="AnsiString" length="40" not-null="false" />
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
    public static IQuery LdbcIs7(ISession session, long messageId)
    {
        const string hql =
            "select c.Id as CommentId, c.Content as CommentContent, c.CreationDate as CommentCreationDate, " +
            "ra.Id as ReplyAuthorId, ra.FirstName as ReplyAuthorFirstName, ra.LastName as ReplyAuthorLastName, " +
            "case when exists (select k.Person1Id from Person_knows_Person k " +
            "where k.Person1Id = m.CreatorPersonId and k.Person2Id = c.CreatorPersonId) " +
            "then 1 else 0 end as ReplyAuthorKnowsOriginalMessageAuthor " +
            "from Message m, Message c, Person ra " +
            "where c.ParentMessageId = m.Id and ra.Id = c.CreatorPersonId and m.Id = :messageId " +
            "order by c.CreationDate desc, ra.Id asc";

        return session.CreateQuery(hql).SetInt64("messageId", messageId);
    }
}
```

FILE: LdbcIs7.hql | HqlQuery
```hql
select c.Id as CommentId, c.Content as CommentContent, c.CreationDate as CommentCreationDate,
       ra.Id as ReplyAuthorId, ra.FirstName as ReplyAuthorFirstName, ra.LastName as ReplyAuthorLastName,
       case when exists (select k.Person1Id from Person_knows_Person k
                         where k.Person1Id = m.CreatorPersonId and k.Person2Id = c.CreatorPersonId)
            then 1 else 0 end as ReplyAuthorKnowsOriginalMessageAuthor
from Message m, Message c, Person ra
where c.ParentMessageId = m.Id and ra.Id = c.CreatorPersonId and m.Id = :messageId
order by c.CreationDate desc, ra.Id asc
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface with the e-mail address of the user's account; ignored and not used in the translation.",
    "An environment block supplied by the interface (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "NHibernate 5.7.0 has no built-in mapping for System.DateOnly and the caller registers no user type, so Person.Birthday is declared as DateTime and mapped with the NHibernate type Date (SQL DATE); the property name is unchanged and the query does not use it.",
    "The entities keep the scalar foreign-key properties of the input and map no associations; the two inner joins of the source are written as HQL theta joins (from Message m, Message c, Person ra with the join conditions in the where clause), which returns the same rows as the inner joins.",
    "Person_knows_Person is mapped with an embedded composite-id over Person1Id and Person2Id; Equals and GetHashCode are overridden on these two properties, as NHibernate expects for composite identifiers.",
    "The query method is LdbcIs7 in the static class LdbcIs7Query, because a C# member cannot carry the name of its enclosing type.",
    "The parameter messageId is declared as long because Message.Id is BIGINT; an int argument converts implicitly.",
    "ReplyAuthorKnowsOriginalMessageAuthor is returned as Int32 with the value 1 or 0, as the T-SQL CASE of the source returns it.",
    "The HQL select clause carries the field names as aliases; the rows are still returned as object arrays in the required order.",
    "The ORDER BY of the source is kept, although the order of the rows is not compared.",
    "VARCHAR columns are mapped as AnsiString and NVARCHAR columns as String; DATETIME2(3) columns are mapped as the NHibernate type DateTime (datetime2 under the MsSql2012 dialect).",
    "Table, column and schema names are written unquoted, as in the source SQL; none of them is a reserved word in T-SQL, and {{schema}} is assumed to be replaced with a regular identifier.",
    "All identifiers use the assigned generator; the translation writes no data and creates no schema objects."
  ]
}
```