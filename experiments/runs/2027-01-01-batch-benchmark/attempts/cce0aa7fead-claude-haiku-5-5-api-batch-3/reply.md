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

FILE: PostTags.cs | CSharpEntity
```csharp
namespace Sede;

public class PostTags
{
    public virtual int PostId { get; set; }

    public virtual int TagId { get; set; }
}
```

FILE: Tags.cs | CSharpEntity
```csharp
namespace Sede;

public class Tags
{
    public virtual int Id { get; set; }

    public virtual string? TagName { get; set; }

    public virtual int? Count { get; set; }

    public virtual int? ExcerptPostId { get; set; }

    public virtual int? WikiPostId { get; set; }
}
```

FILE: Sede.hbm.xml | XML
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

  <class name="Sede.PostTags" table="PostTags" schema="{{schema}}">
    <composite-id>
      <key-property name="PostId" column="PostId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
  </class>

  <class name="Sede.Tags" table="Tags" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="TagName" column="TagName" />
    <property name="Count" column="Count" />
    <property name="ExcerptPostId" column="ExcerptPostId" />
    <property name="WikiPostId" column="WikiPostId" />
  </class>
</hibernate-mapping>
```

FILE: Sede1083024.cs | CSharpQuery
```csharp
using NHibernate;

namespace Sede;

public static class Sede1083024Queries
{
    private const string Hql = """
        select p.Id, t.TagName
        from Posts p, PostTags pt, Tags t
        where p.Id = pt.PostId
          and pt.TagId = t.Id
          and p.Id in (
            select p2.Id
            from Posts p2, PostTags pt2, Tags t2
            where p2.Id = pt2.PostId
              and pt2.TagId = t2.Id
              and (t2.TagName like '%devops%' or t2.TagName like '%cloud%')
          )
        order by p.Id, t.TagName
        """;

    public static IQuery Sede1083024(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Sede1083024.hql | HqlQuery
```text
select p.Id, t.TagName
from Posts p, PostTags pt, Tags t
where p.Id = pt.PostId
  and pt.TagId = t.Id
  and p.Id in (
    select p2.Id
    from Posts p2, PostTags pt2, Tags t2
    where p2.Id = pt2.PostId
      and pt2.TagId = t2.Id
      and (t2.TagName like '%devops%' or t2.TagName like '%cloud%')
  )
order by p.Id, t.TagName
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query is native T-SQL; it was translated to HQL (Sede1083024.hql, embedded in Sede1083024.cs), so no SqlQuery file was produced. The HQL is an explicit theta join with the same filter as the source: posts whose tags match '%devops%' or '%cloud%' (inner query), and for each such post every (post, tag) pair of the outer join.",
    "The source's outer and inner queries both use LIKE, which SQL Server evaluates under the database collation SQL_Latin1_General_CP1_CI_AS, so the match semantics are the same as in the source.",
    "The rows are not deduplicated: Posts.Id and the composite key (PostId, TagId) of PostTags are primary keys, so the source's join already yields one row per (post, tag) pair, and the HQL yields the same rows.",
    "The namespace Sede of the input is kept for entities, the query class and the query file. The query class is named Sede1083024Queries because a C# member may not have the name of its enclosing type, and the method must be named Sede1083024.",
    "All columns of the three tables are mapped as plain scalar properties with the input's property names, including the foreign-key columns (AcceptedAnswerId, ParentId, ExcerptPostId, WikiPostId, ...) and Tags.Count. No many-to-one or collection associations were added, because the input's entities have only scalar properties.",
    "Posts, Tags and PostTags use the identifiers Id (assigned generator) and the composite key (PostId, TagId) respectively; no identity generation is configured because the tables have no identity and the caller creates no rows.",
    "The mapping file has no assembly attribute on hibernate-mapping; the class names are fully qualified (Sede.Posts, Sede.PostTags, Sede.Tags) and are resolved by NHibernate from the loaded assemblies. Types are not stated explicitly; NHibernate infers them from the .NET property types (byte?, int?, DateTime?, string?).",
    "Column names in the mapping equal the property names. The names Count, Tags and the others are not reserved words of T-SQL and, with hbm2ddl.keywords = none, are not quoted by NHibernate; they occur only as qualified column references in the generated SQL.",
    "The schema is written as {{schema}} in the schema attribute of each class element, as the task requires."
  ]
}
```