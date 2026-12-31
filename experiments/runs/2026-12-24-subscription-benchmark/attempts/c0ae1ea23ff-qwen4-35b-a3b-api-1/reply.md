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

FILE: LdbcSnb.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">

  <class name="Message" table="Message" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64" unsaved-value="0">
      <generator class="assigned"/>
    </id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true"/>
    <property name="LocationIp" column="LocationIp" type="String" not-null="true"/>
    <property name="BrowserUsed" column="BrowserUsed" type="String" not-null="true"/>
    <property name="Content" column="Content" type="String" not-null="false"/>
    <property name="ImageFile" column="ImageFile" type="String" not-null="false"/>
    <property name="Length" column="Length" type="Int32" not-null="true"/>
    <property name="CreatorPersonId" column="CreatorPersonId" type="Int64" not-null="true"/>
    <property name="LocationCountryId" column="LocationCountryId" type="Int64" not-null="true"/>
    <property name="ParentMessageId" column="ParentMessageId" type="Int64" not-null="false"/>
    <property name="RootPostId" column="RootPostId" type="Int64" not-null="true"/>
    <property name="ContainerForumId" column="ContainerForumId" type="Int64" not-null="true"/>
    <property name="RootPostLanguage" column="RootPostLanguage" type="String" not-null="false"/>
  </class>

  <class name="Message_hasTag_Tag" table="Message_hasTag_Tag" schema="{{schema}}">
    <composite-id>
      <key-property name="MessageId" column="MessageId" type="Int64"/>
      <key-property name="TagId" column="TagId" type="Int64"/>
    </composite-id>
  </class>

  <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id>
      <key-property name="Person1Id" column="Person1Id" type="Int64"/>
      <key-property name="Person2Id" column="Person2Id" type="Int64"/>
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true"/>
  </class>

  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64" unsaved-value="0">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" type="String" not-null="true"/>
    <property name="Url" column="Url" type="String" not-null="true"/>
    <property name="TypeTagClassId" column="TypeTagClassId" type="Int64" not-null="true"/>
  </class>

</hibernate-mapping>
```

FILE: LdbcIc6.cs | CSharpQuery

```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcIc6
{
    public static IQuery LdbcIc6(ISession session, int personId, string tagName)
    {
        return session.CreateSQLQuery(
@"SELECT TOP (10) ot.[Name] AS OtherTagName, COUNT(DISTINCT m.[Id]) AS PostCount
FROM {{schema}}.[Message] AS m
JOIN {{schema}}.[Message_hasTag_Tag] AS mt ON mt.[MessageId] = m.[Id]
JOIN {{schema}}.[Tag] AS t ON t.[Id] = mt.[TagId]
JOIN {{schema}}.[Message_hasTag_Tag] AS mo ON mo.[MessageId] = m.[Id]
JOIN {{schema}}.[Tag] AS ot ON ot.[Id] = mo.[TagId]
WHERE t.[Name] = :tagName
  AND ot.[Id] <> t.[Id]
  AND m.[ParentMessageId] IS NULL
  AND m.[CreatorPersonId] <> :personId
  AND (m.[CreatorPersonId] IN (SELECT k1.[Person2Id] FROM {{schema}}.[Person_knows_Person] AS k1 WHERE k1.[Person1Id] = :personId)
       OR m.[CreatorPersonId] IN (SELECT k2.[Person2Id] FROM {{schema}}.[Person_knows_Person] AS k1
                                JOIN {{schema}}.[Person_knows_Person] AS k2 ON k2.[Person1Id] = k1.[Person2Id]
                                WHERE k1.[Person1Id] = :personId))
GROUP BY ot.[Name]
ORDER BY PostCount DESC, ot.[Name] ASC")
            .SetParameter("personId", personId)
            .SetParameter("tagName", tagName);
    }
}
```

FILE: LdbcIc6.sql | SqlQuery

```sql
SELECT TOP (10) ot.[Name] AS OtherTagName, COUNT(DISTINCT m.[Id]) AS PostCount
FROM {{schema}}.[Message] AS m
JOIN {{schema}}.[Message_hasTag_Tag] AS mt ON mt.[MessageId] = m.[Id]
JOIN {{schema}}.[Tag] AS t ON t.[Id] = mt.[TagId]
JOIN {{schema}}.[Message_hasTag_Tag] AS mo ON mo.[MessageId] = m.[Id]
JOIN {{schema}}.[Tag] AS ot ON ot.[Id] = mo.[TagId]
WHERE t.[Name] = :tagName
  AND ot.[Id] <> t.[Id]
  AND m.[ParentMessageId] IS NULL
  AND m.[CreatorPersonId] <> :personId
  AND (m.[CreatorPersonId] IN (SELECT k1.[Person2Id] FROM {{schema}}.[Person_knows_Person] AS k1 WHERE k1.[Person1Id] = :personId)
       OR m.[CreatorPersonId] IN (SELECT k2.[Person2Id] FROM {{schema}}.[Person_knows_Person] AS k1
                                JOIN {{schema}}.[Person_knows_Person] AS k2 ON k2.[Person1Id] = k1.[Person2Id]
                                WHERE k1.[Person1Id] = :personId))
GROUP BY ot.[Name]
ORDER BY PostCount DESC, ot.[Name] ASC
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version string is not certain to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is translated as native SQL (session.CreateSQLQuery) because neither HQL nor the NHibernate LINQ provider can express the source 'TOP (10)' row limit with the given ORDER BY, and IQuery in NHibernate 5.7 has no max-results/limit method (only ICriteria/IQueryOver/QueryContainer do, which the required method shape forbids). The SQL statement is otherwise a verbatim copy of the source, so the returned rows are exactly the source rows, including the TOP (10) truncation and its ordering.",
    "The native SQL result is read by the caller as one array per row (NHibernate returns object[] for a multi-column SQL query with no result transformer), with the columns in the order OtherTagName, PostCount as required.",
    "The named parameters of the source (personId used three times, tagName once) are bound once each via IQuery.SetParameter; the ADO.NET command therefore carries one parameter per name, which SQL Server binds at every occurrence. The names are kept exactly as in the input.",
    "The schema placeholder {{schema}} is written literally in every table reference of the mapping documents and of the SQL text, as required.",
    "No associations are mapped: the foreign-key columns (CreatorPersonId, LocationCountryId, ParentMessageId, RootPostId, ContainerForumId, TypeTagClassId, MessageId, TagId, Person1Id, Person2Id) are plain Int64 properties, because the query joins the tables itself in SQL. Message and Tag therefore use an assigned identifier (the DDL has no identity column) and Message_hasTag_Tag and Person_knows_Person use a <composite-id> whose <key-property> elements reference their own properties.",
    "Class names, property names, the query name (LdbcIc6, used for both the static class and its method) and the parameter names are kept as in the input; the entity properties were made 'public virtual' as NHibernate requires and carry no attributes.",
    "All four mapped classes are placed in a single hbm.xml document with the namespace LdbcSnb and no assembly attribute; column names are given explicitly to match the existing tables."
  ]
}
```