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
    private const string Hql = """
        select case when q.Body like '%<code>%' then 'yes' else 'no' end as IncludesCode,
               count(*) as Count
        from Posts q
        where q.PostTypeId = 1
          and q.ViewCount > 10
          and (q.Score < 0 or q.ClosedDate is not null)
          and q.AnswerCount > 0
          and q.CreationDate > (select max(p.CreationDate) - 30 from Posts p)
          and not exists (select a.Id
                          from Posts a
                          where a.ParentId = q.Id
                            and a.PostTypeId = 2
                            and (a.Score > 0 or a.Id = q.AcceptedAnswerId))
        group by case when q.Body like '%<code>%' then 'yes' else 'no' end
        """;

    public static IQuery Sede64855(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Sede64855.hql | HqlQuery
```sql
select case when q.Body like '%<code>%' then 'yes' else 'no' end as IncludesCode,
       count(*) as Count
from Posts q
where q.PostTypeId = 1
  and q.ViewCount > 10
  and (q.Score < 0 or q.ClosedDate is not null)
  and q.AnswerCount > 0
  and q.CreationDate > (select max(p.CreationDate) - 30 from Posts p)
  and not exists (select a.Id
                  from Posts a
                  where a.ParentId = q.Id
                    and a.PostTypeId = 2
                    and (a.Score > 0 or a.Id = q.AcceptedAnswerId))
group by case when q.Body like '%<code>%' then 'yes' else 'no' end
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address as automatic context; it was ignored and not used in the translation.",
    "The interface supplied a system prompt with environment details (working directory, operating system, shell, current date, model name) and general instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate and T-SQL alone.",
    "The subtraction of 30 days was moved inside the scalar subquery (max(p.CreationDate) - 30 instead of (select max(...)) - 30), because support for arithmetic on a subquery in the HQL grammar was uncertain. The value is the same, including NULL for an empty table.",
    "The unqualified columns in the NOT EXISTS subquery (parentid, posttypeid, score, id) belong to the inner posts table, following T-SQL name resolution.",
    "The NOT EXISTS subquery selects a.Id instead of the constant 1; this does not affect the result.",
    "In HQL count(*) comes back as Int64 (long), whereas the source query returns a T-SQL INT; the numeric value is the same.",
    "The primary key has no IDENTITY in the given DDL, so the id generator is 'assigned'.",
    "AcceptedAnswerId and ParentId are mapped as plain scalar properties, as in the input class, and not as associations.",
    "The class that holds the query method is named Sede64855Query, because a C# class cannot contain a method with its own name; the method keeps the name Sede64855.",
    "The mapping document carries namespace=\"Sede\" and no assembly attribute, as the caller's build supplies the assembly name."
  ]
}
```