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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Sede">
  <class name="Posts" table="Posts" schema="{{schema}}">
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
    private const string Sql = """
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
        """;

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
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Sede64855 is translated as a native SQL query (session.CreateSQLQuery) with the source SQL text unchanged apart from the {{schema}} placeholder. The source computes max(creationdate) - 30 on a DATETIME column and repeats a CASE expression in GROUP BY, which HQL does not express reliably; native SQL keeps the same semantics on the same database.",
    "The result columns are declared with AddScalar: IncludesCode as NHibernateUtil.String and Count as NHibernateUtil.Int32, so each row comes back as an object[] in the order IncludesCode, Count.",
    "The SQL text is embedded in the C# class as a raw string literal; the identical statement is also supplied as Sede64855.sql (role SqlQuery).",
    "The static class is named Sede64855Queries because C# does not allow a member to have the same name as its enclosing type; the public static method is named Sede64855 as the query requires.",
    "The namespace Sede is taken from the input Posts.cs.",
    "Posts.hbm.xml maps the entity Posts to table [{{schema}}].[Posts] with the schema attribute set to {{schema}}. The root element has no assembly attribute; it carries namespace=\"Sede\" only.",
    "Id is mapped with the assigned generator because the primary key has no identity in the table definition.",
    "Property types are not written in the mapping; NHibernate infers them from the entity properties. Nullable value types map to their underlying types and nullable reference types to string.",
    "The foreign key column AcceptedAnswerId is mapped as a plain scalar property, as the entity in the input declares it, not as a many-to-one association.",
    "The Posts entity and its mapping are not used by Sede64855, which is a projection query; they are provided so the translation maps the same table.",
    "The ContentLicense column is VARCHAR(30) and is mapped as a string; this does not affect the query results."
  ]
}
```