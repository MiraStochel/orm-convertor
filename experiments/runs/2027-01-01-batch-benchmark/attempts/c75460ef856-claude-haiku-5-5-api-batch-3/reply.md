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
    public static IQuery Sede64855(ISession session)
    {
        const string sql = """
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

        return session.CreateSQLQuery(sql)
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
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity namespace is Sede, taken from the input Posts.cs file.",
    "The Posts entity is mapped with scalar properties only; the foreign key AcceptedAnswerId is not mapped as a relationship because the input entity has no navigation properties.",
    "Id is mapped with the assigned generator because the table has no identity column.",
    "Property types are left to NHibernate's reflection-based inference from the CLR property types (int?, byte?, DateTime?, string?), so no type names are written.",
    "The mapping file is a single Posts.hbm.xml with the schema attribute set to {{schema}} and no assembly attribute.",
    "Sede64855 is translated as native SQL (CreateSQLQuery), with the input SQL kept verbatim apart from the schema placeholder, so that the rows are identical to the source query's rows; the HQL/LINQ forms were not used to avoid translation risk with the correlated not-exists subquery and the grouped CASE expression.",
    "Scalar types are declared with AddScalar: IncludesCode as string and Count as Int32, so each row comes back as object[] with fields in the order IncludesCode, Count.",
    "The C# class holding the method is named Sede64855Queries, because a member cannot have the same name as its enclosing type.",
    "The SQL text is embedded as a C# raw string literal in the query file and also provided as the separate SqlQuery file Sede64855.sql."
  ]
}
```