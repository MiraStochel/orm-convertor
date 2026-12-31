FILE: Posts.cs | CSharpEntity
```csharp
namespace Sede;

public class Posts
{
    public virtual int Id { get; set; }

    public virtual byte? PostTypeId { get; set; }

    public virtual int? AcceptedAnswerId { get; set; }

    public virtual int? ParentId { get; set; }

    public virtual DateTime? CreationDate { get; set; }

    public virtual DateTime? DeletionDate { get; set; }

    public virtual int? Score { get; set; }

    public virtual int? ViewCount { get; set; }

    public virtual string? Body { get; set; }

    public virtual int? OwnerUserId { get; set; }

    public virtual string? OwnerDisplayName { get; set; }

    public virtual int? LastEditorUserId { get; set; }

    public virtual string? LastEditorDisplayName { get; set; }

    public virtual DateTime? LastEditDate { get; set; }

    public virtual DateTime? LastActivityDate { get; set; }

    public virtual string? Title { get; set; }

    public virtual string? Tags { get; set; }

    public virtual int? AnswerCount { get; set; }

    public virtual int? CommentCount { get; set; }

    public virtual int? FavoriteCount { get; set; }

    public virtual DateTime? ClosedDate { get; set; }

    public virtual DateTime? CommunityOwnedDate { get; set; }

    public virtual string? ContentLicense { get; set; }

}
```

FILE: Posts.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Sede">
    <class name="Posts" table="Posts" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="PostTypeId" not-null="false" type="Byte" />
        <property name="AcceptedAnswerId" not-null="false" type="Int32" />
        <property name="ParentId" not-null="false" type="Int32" />
        <property name="CreationDate" type="DateTime">
            <column name="CreationDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="DeletionDate" type="DateTime">
            <column name="DeletionDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="Score" not-null="false" type="Int32" />
        <property name="ViewCount" not-null="false" type="Int32" />
        <property name="Body" not-null="false" type="String" />
        <property name="OwnerUserId" not-null="false" type="Int32" />
        <property name="OwnerDisplayName" not-null="false" type="String" length="40" />
        <property name="LastEditorUserId" not-null="false" type="Int32" />
        <property name="LastEditorDisplayName" not-null="false" type="String" length="40" />
        <property name="LastEditDate" type="DateTime">
            <column name="LastEditDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="LastActivityDate" type="DateTime">
            <column name="LastActivityDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="Title" not-null="false" type="String" length="250" />
        <property name="Tags" not-null="false" type="String" length="4000" />
        <property name="AnswerCount" not-null="false" type="Int32" />
        <property name="CommentCount" not-null="false" type="Int32" />
        <property name="FavoriteCount" not-null="false" type="Int32" />
        <property name="ClosedDate" type="DateTime">
            <column name="ClosedDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="CommunityOwnedDate" type="DateTime">
            <column name="CommunityOwnedDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="ContentLicense" not-null="false" type="AnsiString" length="30" />
    </class>
</hibernate-mapping>
```

FILE: Sede64855.cs | CSharpQuery
```csharp
using NHibernate;

namespace Sede;

public static class Sede64855Query
{
    public static IQuery Sede64855(ISession session)
    {
        return session.CreateSQLQuery("""
SELECT CASE WHEN q.Body LIKE '%<code>%' THEN 'yes' ELSE 'no' END AS IncludesCode,
       COUNT(*) AS Count
FROM [{{schema}}].[Posts] q
WHERE q.PostTypeId = 1
  AND q.ViewCount > 10
  AND (q.Score < 0 OR q.ClosedDate IS NOT NULL)
  AND q.AnswerCount > 0
  AND q.CreationDate > (SELECT MAX(p.CreationDate) FROM [{{schema}}].[Posts] p) - 30
  AND NOT EXISTS (
      SELECT 1
      FROM [{{schema}}].[Posts] a
      WHERE a.ParentId = q.Id
        AND a.PostTypeId = 2
        AND (a.Score > 0 OR a.Id = q.AcceptedAnswerId)
  )
GROUP BY CASE WHEN q.Body LIKE '%<code>%' THEN 'yes' ELSE 'no' END
""");
    }
}
```

FILE: Sede64855.sql | SqlQuery
```sql
SELECT CASE WHEN q.Body LIKE '%<code>%' THEN 'yes' ELSE 'no' END AS IncludesCode,
       COUNT(*) AS Count
FROM [{{schema}}].[Posts] q
WHERE q.PostTypeId = 1
  AND q.ViewCount > 10
  AND (q.Score < 0 OR q.ClosedDate IS NOT NULL)
  AND q.AnswerCount > 0
  AND q.CreationDate > (SELECT MAX(p.CreationDate) FROM [{{schema}}].[Posts] p) - 30
  AND NOT EXISTS (
      SELECT 1
      FROM [{{schema}}].[Posts] a
      WHERE a.ParentId = q.Id
        AND a.PostTypeId = 2
        AND (a.Score > 0 OR a.Id = q.AcceptedAnswerId)
  )
GROUP BY CASE WHEN q.Body LIKE '%<code>%' THEN 'yes' ELSE 'no' END
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Kept the supplied Posts entity and mapping unchanged; no mapping change was needed for the completed query.",
    "The wrapper class is named Sede64855Query so that the required static method can retain the query name Sede64855.",
    "Fallback (Sede64855): The query is written as native SQL through session.CreateSQLQuery, preserving SQL Server's datetime-minus-integer semantics, LIKE behavior, correlated NOT EXISTS, and grouping/aggregation exactly.",
    "The native SQL projects IncludesCode and Count in that order, so each result row is returned as a two-element scalar array in the expected field order.",
    "The SQL statement is present both in the C# query method and in the SqlQuery file, and every table reference uses the {{schema}} placeholder."
  ]
}
```