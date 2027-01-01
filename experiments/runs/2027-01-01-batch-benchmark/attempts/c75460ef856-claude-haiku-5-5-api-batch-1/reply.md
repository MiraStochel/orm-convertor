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
  <class name="Sede.Posts" table="Posts" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="PostTypeId" column="PostTypeId" />
    <property name="AcceptedAnswerId" column="AcceptedAnswerId" />
    <property name="ParentId" column="ParentId" />
    <property name="CreationDate" column="CreationDate" />
    <property name="DeletionDate" column="DeletionDate" />
    <property name="Score" column="Score" />
    <property name="ViewCount" column="ViewCount" />
    <property name="Body" column="Body" />
    <property name="OwnerUserId" column="OwnerUserId" />
    <property name="OwnerDisplayName" column="OwnerDisplayName" />
    <property name="LastEditorUserId" column="LastEditorUserId" />
    <property name="LastEditorDisplayName" column="LastEditorDisplayName" />
    <property name="LastEditDate" column="LastEditDate" />
    <property name="LastActivityDate" column="LastActivityDate" />
    <property name="Title" column="Title" />
    <property name="Tags" column="Tags" />
    <property name="AnswerCount" column="AnswerCount" />
    <property name="CommentCount" column="CommentCount" />
    <property name="FavoriteCount" column="FavoriteCount" />
    <property name="ClosedDate" column="ClosedDate" />
    <property name="CommunityOwnedDate" column="CommunityOwnedDate" />
    <property name="ContentLicense" column="ContentLicense" />
  </class>
</hibernate-mapping>
```

FILE: Sede64855.cs | CSharpQuery
```csharp
using NHibernate;

namespace Sede;

public static class Sede64855Queries
{
    private const string Sql = @"SELECT  case when q.body like '%<code>%' then 'yes'
            else 'no' end as IncludesCode
     , count(*) as Count
  from {{schema}}.posts q
 where q.posttypeid = 1
   and q.viewcount > 10
   and ( q.score < 0
         or q.closeddate is not null )
   and q.answercount > 0
   and q.creationdate > ( SELECT max(creationdate)
                           from {{schema}}.posts ) - 30
   and not exists ( SELECT 1
                      from {{schema}}.posts
                     where parentid = q.id
                       and posttypeid = 2
                       and ( score > 0
                            or id = q.acceptedanswerid )
                            )
 group by case when q.body like '%<code>%' then 'yes'
               else 'no' end";

    public static IQuery Sede64855(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("IncludesCode", NHibernateUtil.String)
            .AddScalar("Count", NHibernateUtil.Int32);
    }
}
```

FILE: Sede64855.sql | SqlQuery
```sql
SELECT  case when q.body like '%<code>%' then 'yes'
            else 'no' end as IncludesCode
     , count(*) as Count
  from {{schema}}.posts q
 where q.posttypeid = 1
   and q.viewcount > 10
   and ( q.score < 0
         or q.closeddate is not null )
   and q.answercount > 0
   and q.creationdate > ( SELECT max(creationdate)
                           from {{schema}}.posts ) - 30
   and not exists ( SELECT 1
                      from {{schema}}.posts
                     where parentid = q.id
                       and posttypeid = 2
                       and ( score > 0
                            or id = q.acceptedanswerid )
                            )
 group by case when q.body like '%<code>%' then 'yes'
               else 'no' end
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not certain)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Sede64855 is translated as native SQL through session.CreateSQLQuery, with the SQL text kept unchanged except for the {{schema}} placeholder. HQL cannot express the datetime minus 30 arithmetic of the source (SQL Server adds or subtracts days on datetime) without custom functions, so native SQL keeps the exact semantics. Because of that, no HqlQuery or CSharpLinqQuery file is produced for this query.",
    "The SQL text is embedded as a private constant in the query file and also written as the SqlQuery file Sede64855.sql; both carry {{schema}} unchanged, so the placeholder is replaced in both.",
    "The C# class holding the query method is named Sede64855Queries, because a member cannot share the name of its enclosing class; the public static method is named Sede64855 as the query is.",
    "The projection is fixed with AddScalar: IncludesCode as NHibernateUtil.String and Count as NHibernateUtil.Int32, so each row comes back as object[] with the two values in the required order.",
    "The entity Posts keeps the namespace Sede and its property names and types; the mapped properties are public virtual, with nullable reference and value types as in the input. No attributes are used in the entity file.",
    "The entity has no associations: AcceptedAnswerId and ParentId stay scalar int properties, as in the input, and the self-referencing foreign key is not mapped.",
    "The mapping document is Posts.hbm.xml with one class element for Sede.Posts. It maps table Posts in schema {{schema}} and the id Id with the assigned generator. Property types are left to NHibernate's reflection on the property types, which resolves byte?, int?, DateTime? and string? to the matching column types.",
    "The root element of the mapping document carries no assembly attribute, and the class name is written as Sede.Posts without an assembly qualifier; the caller's build supplies the assembly.",
    "The query does not need a transaction, paging, or any other setting; the method takes only ISession session, as the caller requires."
  ]
}
```