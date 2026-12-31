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
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Sede.Posts" table="{{schema}}.Posts">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>

    <property name="PostTypeId" column="PostTypeId" type="Byte" />
    <property name="AcceptedAnswerId" column="AcceptedAnswerId" type="Int32" />
    <property name="ParentId" column="ParentId" type="Int32" />
    <property name="CreationDate" column="CreationDate" type="DateTime" />
    <property name="DeletionDate" column="DeletionDate" type="DateTime" />
    <property name="Score" column="Score" type="Int32" />
    <property name="ViewCount" column="ViewCount" type="Int32" />
    <property name="Body" column="Body" type="StringClob" />
    <property name="OwnerUserId" column="OwnerUserId" type="Int32" />
    <property name="OwnerDisplayName" column="OwnerDisplayName" type="String" length="40" />
    <property name="LastEditorUserId" column="LastEditorUserId" type="Int32" />
    <property name="LastEditorDisplayName" column="LastEditorDisplayName" type="String" length="40" />
    <property name="LastEditDate" column="LastEditDate" type="DateTime" />
    <property name="LastActivityDate" column="LastActivityDate" type="DateTime" />
    <property name="Title" column="Title" type="String" length="250" />
    <property name="Tags" column="Tags" type="String" length="4000" />
    <property name="AnswerCount" column="AnswerCount" type="Int32" />
    <property name="CommentCount" column="CommentCount" type="Int32" />
    <property name="FavoriteCount" column="FavoriteCount" type="Int32" />
    <property name="ClosedDate" column="ClosedDate" type="DateTime" />
    <property name="CommunityOwnedDate" column="CommunityOwnedDate" type="DateTime" />
    <property name="ContentLicense" column="ContentLicense" type="AnsiString" length="30" />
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
        return session.CreateSQLQuery(
            """
            SELECT CASE WHEN q.body LIKE '%<code>%' THEN 'yes'
                        ELSE 'no'
                   END AS IncludesCode
                 , COUNT(*) AS Count
              FROM {{schema}}.posts q
             WHERE q.posttypeid = 1
               AND q.viewcount > 10
               AND (q.score < 0 OR q.closeddate IS NOT NULL)
               AND q.answercount > 0
               AND q.creationdate > (SELECT MAX(creationdate)
                                       FROM {{schema}}.posts) - 30
               AND NOT EXISTS (SELECT 1
                                 FROM {{schema}}.posts
                                WHERE parentid = q.id
                                  AND posttypeid = 2
                                  AND (score > 0
                                       OR id = q.acceptedanswerid))
             GROUP BY CASE WHEN q.body LIKE '%<code>%' THEN 'yes'
                           ELSE 'no'
                      END
            """)
            .AddScalar("IncludesCode", NHibernateUtil.String)
            .AddScalar("Count", NHibernateUtil.Int32);
    }
}
```

FILE: Sede64855.sql | SqlQuery
```sql
SELECT CASE WHEN q.body LIKE '%<code>%' THEN 'yes'
            ELSE 'no'
       END AS IncludesCode
     , COUNT(*) AS Count
  FROM {{schema}}.posts q
 WHERE q.posttypeid = 1
   AND q.viewcount > 10
   AND (q.score < 0 OR q.closeddate IS NOT NULL)
   AND q.answercount > 0
   AND q.creationdate > (SELECT MAX(creationdate)
                           FROM {{schema}}.posts) - 30
   AND NOT EXISTS (SELECT 1
                     FROM {{schema}}.posts
                    WHERE parentid = q.id
                      AND posttypeid = 2
                      AND (score > 0
                           OR id = q.acceptedanswerid))
 GROUP BY CASE WHEN q.body LIKE '%<code>%' THEN 'yes'
               ELSE 'no'
          END
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The native T-SQL statement is used through CreateSQLQuery to preserve the source query's SQL Server semantics and result types exactly.",
    "The primary key generator is mapped as assigned because the existing Id column is not an identity column.",
    "The pre-existing table is schema-qualified as {{schema}}.Posts in the mapping; scalar properties use NHibernate types corresponding to the supplied column types.",
    "The two native SQL result columns are added as scalars in the requested order, IncludesCode and Count."
  ]
}
```