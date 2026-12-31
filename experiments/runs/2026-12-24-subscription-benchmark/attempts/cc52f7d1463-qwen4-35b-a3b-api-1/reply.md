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

    public virtual DateTime Birthday { get; set; }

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

FILE: Message.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" type="DateTime" />
    <property name="LocationIp" column="LocationIp" type="String" />
    <property name="BrowserUsed" column="BrowserUsed" type="String" />
    <property name="Content" column="Content" type="String" />
    <property name="ImageFile" column="ImageFile" type="String" />
    <property name="Length" column="Length" type="Int32" />
    <property name="CreatorPersonId" column="CreatorPersonId" type="Int64" />
    <property name="LocationCountryId" column="LocationCountryId" type="Int64" />
    <property name="ParentMessageId" column="ParentMessageId" type="Int64" />
    <property name="RootPostId" column="RootPostId" type="Int64" />
    <property name="ContainerForumId" column="ContainerForumId" type="Int64" />
    <property name="RootPostLanguage" column="RootPostLanguage" type="String" />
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
    <property name="FirstName" column="FirstName" type="String" />
    <property name="LastName" column="LastName" type="String" />
    <property name="Gender" column="Gender" type="String" />
    <property name="Birthday" column="Birthday" type="DateTime" />
    <property name="CreationDate" column="CreationDate" type="DateTime" />
    <property name="LocationIp" column="LocationIp" type="String" />
    <property name="BrowserUsed" column="BrowserUsed" type="String" />
    <property name="LocationCityId" column="LocationCityId" type="Int64" />
  </class>
</hibernate-mapping>
```

FILE: Person_knows_Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id>
      <key-property name="Person1Id" column="Person1Id" type="Int64" />
      <key-property name="Person2Id" column="Person2Id" type="Int64" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" />
  </class>
</hibernate-mapping>
```

FILE: LdbcIc9.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIc9Query
{
    public static IQuery LdbcIc9(ISession session, int personId, DateTime maxDate)
    {
        const string hql = @"select p.Id, p.FirstName, p.LastName, m.Id, coalesce(m.Content, m.ImageFile), m.CreationDate
from Message m, Person p
where p.Id = m.CreatorPersonId
  and m.CreationDate < :maxDate
  and p.Id <> :personId
  and (p.Id in (select k1.Person2Id from Person_knows_Person k1 where k1.Person1Id = :personId)
       or p.Id in (select k2.Person2Id from Person_knows_Person k1, Person_knows_Person k2 where k2.Person1Id = k1.Person2Id and k1.Person1Id = :personId))
order by m.CreationDate desc, m.Id asc";
        return session.CreateQuery(hql)
            .SetParameter("personId", personId)
            .SetParameter("maxDate", maxDate)
            .SetMaxResults(20);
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
       or p.Id in (select k2.Person2Id from Person_knows_Person k1, Person_knows_Person k2 where k2.Person1Id = k1.Person2Id and k1.Person1Id = :personId))
order by m.CreationDate desc, m.Id asc
```

REPORT:

```json
{
  "model": "Qwen3.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Person.Birthday is declared as DateTime instead of DateOnly: NHibernate 5.7 provides no built-in mapping for DateOnly and the caller registers no custom user type, so the column is mapped with the DateTime type. The query never selects Birthday, so the row comparison is unaffected.",
    "The entity classes carry no mapped associations, so the INNER JOIN and the subquery JOIN are expressed as implicit cross joins filtered in the WHERE clause (from Message m, Person p where p.Id = m.CreatorPersonId and ...). With the declared foreign keys this yields exactly the same rows as the source joins.",
    "HQL has no TOP clause, so the source TOP (20) is applied with IQuery.SetMaxResults(20) on the returned query; the ORDER BY is kept in the HQL so the first 20 rows are the same ones the source query orders first.",
    "Entities are referenced in HQL by their simple names (Message, Person, Person_knows_Person), matching the class names of the LdbcSnb-namespaced entities declared in the mappings.",
    "Person_knows_Person is mapped with a composite-id of Person1Id and Person2Id, mirroring the primary key of the table; its key properties are used in the HQL subqueries.",
    "{{schema}} is written as the schema attribute of every mapped table, as required.",
    "The query is written as HQL (role CSharpQuery plus HqlQuery); NHibernate's coalesce reproduces the source COALESCE(m.Content, m.ImageFile), and the projection lists the six selected expressions in the exact order the caller reads them, so each row comes back as an array of those six values."
  ]
}
```