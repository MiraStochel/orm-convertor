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

    public override bool Equals(object? obj)
    {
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

FILE: Message.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
  <class name="Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id" type="long">
      <generator class="assigned" />
    </id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" not-null="true" />
    <property name="Content" column="Content" type="string" />
    <property name="ImageFile" column="ImageFile" type="AnsiString" />
    <property name="Length" column="Length" type="int" not-null="true" />
    <property name="CreatorPersonId" column="CreatorPersonId" type="long" not-null="true" />
    <property name="LocationCountryId" column="LocationCountryId" type="long" not-null="true" />
    <property name="ParentMessageId" column="ParentMessageId" type="long" />
    <property name="RootPostId" column="RootPostId" type="long" not-null="true" />
    <property name="ContainerForumId" column="ContainerForumId" type="long" not-null="true" />
    <property name="RootPostLanguage" column="RootPostLanguage" type="AnsiString" />
  </class>
</hibernate-mapping>
```

FILE: Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
  <class name="Person" table="Person" schema="{{schema}}">
    <id name="Id" column="Id" type="long">
      <generator class="assigned" />
    </id>
    <property name="FirstName" column="FirstName" type="string" not-null="true" />
    <property name="LastName" column="LastName" type="string" not-null="true" />
    <property name="Gender" column="Gender" type="AnsiString" not-null="true" />
    <property name="Birthday" column="Birthday" type="DateOnly" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
    <property name="LocationIp" column="LocationIp" type="AnsiString" not-null="true" />
    <property name="BrowserUsed" column="BrowserUsed" type="AnsiString" not-null="true" />
    <property name="LocationCityId" column="LocationCityId" type="long" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: Person_knows_Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
  <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="Person1Id" column="Person1Id" type="long" />
      <key-property name="Person2Id" column="Person2Id" type="long" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: LdbcIs7.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIs7Queries
{
    public static IQuery LdbcIs7(ISession session, long messageId)
    {
        const string sql = @"SELECT c.Id AS CommentId, c.Content AS CommentContent, c.CreationDate AS CommentCreationDate,
       ra.Id AS ReplyAuthorId, ra.FirstName AS ReplyAuthorFirstName, ra.LastName AS ReplyAuthorLastName,
       CASE WHEN EXISTS (SELECT k.Person1Id FROM {{schema}}.Person_knows_Person AS k
                         WHERE k.Person1Id = m.CreatorPersonId AND k.Person2Id = c.CreatorPersonId)
            THEN 1 ELSE 0 END AS ReplyAuthorKnowsOriginalMessageAuthor
FROM {{schema}}.Message AS m
JOIN {{schema}}.Message AS c ON c.ParentMessageId = m.Id
JOIN {{schema}}.Person AS ra ON ra.Id = c.CreatorPersonId
WHERE m.Id = :messageId
ORDER BY c.CreationDate DESC, ra.Id ASC";

        return session.CreateSQLQuery(sql)
            .SetParameter("messageId", messageId);
    }
}
```

FILE: LdbcIs7.sql | SqlQuery
```sql
SELECT c.Id AS CommentId, c.Content AS CommentContent, c.CreationDate AS CommentCreationDate,
       ra.Id AS ReplyAuthorId, ra.FirstName AS ReplyAuthorFirstName, ra.LastName AS ReplyAuthorLastName,
       CASE WHEN EXISTS (SELECT k.Person1Id FROM {{schema}}.Person_knows_Person AS k
                         WHERE k.Person1Id = m.CreatorPersonId AND k.Person2Id = c.CreatorPersonId)
            THEN 1 ELSE 0 END AS ReplyAuthorKnowsOriginalMessageAuthor
FROM {{schema}}.Message AS m
JOIN {{schema}}.Message AS c ON c.ParentMessageId = m.Id
JOIN {{schema}}.Person AS ra ON ra.Id = c.CreatorPersonId
WHERE m.Id = :messageId
ORDER BY c.CreationDate DESC, ra.Id ASC
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "LdbcIs7 is translated as native SQL (session.CreateSQLQuery) rather than HQL or LINQ, because the correlated EXISTS inside CASE WHEN in the select list and the ad-hoc joins without associations are not reliably expressible in HQL or the LINQ provider; the SQL text is the source text with only the parameter spelled in NHibernate's form.",
    "The SQL parameter is written :messageId instead of @messageId, because NHibernate binds only colon-prefixed parameters in native SQL.",
    "messageId is typed as long, matching the bigint Id of Message; the spec only says integer.",
    "The native query is not given AddScalar or AddEntity; the rows come back as object[] with the driver's types (bigint as Int64, nvarchar/varchar as string, datetime2 as DateTime, the CASE result as int), in the order of the select list.",
    "The query class is named LdbcIs7Queries because a member may not have the same name as its enclosing class (CS0542); the method keeps the name LdbcIs7.",
    "The entities keep the foreign-key columns (CreatorPersonId, ParentMessageId, RootPostId, ContainerForumId, LocationCountryId, LocationCityId) as plain scalar properties, as in the input; no many-to-one or other associations are mapped.",
    "Person.Birthday (DateOnly) is mapped with type name DateOnly, which assumes NHibernate 5.7.0 registers a DateOnly type (added in NHibernate 5.3) mapped to a DATE column.",
    "CreationDate (DATETIME2(3)) is mapped with type DateTime (DbType.DateTime); this affects only parameter types for writes or comparisons, not the rows read by LdbcIs7.",
    "VARCHAR columns are mapped with type AnsiString and NVARCHAR columns with type string, so that the driver's parameter and read types match the column types.",
    "Person_knows_Person has a composite key of Person1Id and Person2Id, mapped as composite-id with mapped=\"true\" so that the entity itself carries the identifier; its Equals and GetHashCode are overridden over the two key properties.",
    "The ids of Message and Person are assigned (generator class assigned), since the input sets them and the database has no identity column.",
    "The mapping documents carry no assembly attribute, as the specification requires; they use the namespace attribute LdbcSnb with short class names.",
    "Column and table names (Length, Content, Message, Person and so on) are not reserved words in T-SQL, so they are not quoted.",
    "The schema placeholder {{schema}} is written unbracketed in the SQL text, as in the input, and as the schema attribute of each class."
  ]
}
```