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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Sede">

  <class name="Posts" table="Posts" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="PostTypeId" column="PostTypeId" type="byte" />
    <property name="AcceptedAnswerId" column="AcceptedAnswerId" type="int" />
    <property name="ParentId" column="ParentId" type="int" />
    <property name="CreationDate" column="CreationDate" type="DateTime" />
    <property name="DeletionDate" column="DeletionDate" type="DateTime" />
    <property name="Score" column="Score" type="int" />
    <property name="ViewCount" column="ViewCount" type="int" />
    <property name="Body" column="Body" type="string" />
    <property name="OwnerUserId" column="OwnerUserId" type="int" />
    <property name="OwnerDisplayName" column="OwnerDisplayName" type="string" />
    <property name="LastEditorUserId" column="LastEditorUserId" type="int" />
    <property name="LastEditorDisplayName" column="LastEditorDisplayName" type="string" />
    <property name="LastEditDate" column="LastEditDate" type="DateTime" />
    <property name="LastActivityDate" column="LastActivityDate" type="DateTime" />
    <property name="Title" column="Title" type="string" />
    <property name="Tags" column="Tags" type="string" />
    <property name="AnswerCount" column="AnswerCount" type="int" />
    <property name="CommentCount" column="CommentCount" type="int" />
    <property name="FavoriteCount" column="FavoriteCount" type="int" />
    <property name="ClosedDate" column="ClosedDate" type="DateTime" />
    <property name="CommunityOwnedDate" column="CommunityOwnedDate" type="DateTime" />
    <property name="ContentLicense" column="ContentLicense" type="string" />
  </class>

  <class name="PostTags" table="PostTags" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="PostId" column="PostId" type="int" />
      <key-property name="TagId" column="TagId" type="int" />
    </composite-id>
  </class>

  <class name="Tags" table="Tags" schema="{{schema}}">
    <id name="Id" column="Id" type="int">
      <generator class="assigned" />
    </id>
    <property name="TagName" column="TagName" type="string" />
    <property name="Count" column="Count" type="int" />
    <property name="ExcerptPostId" column="ExcerptPostId" type="int" />
    <property name="WikiPostId" column="WikiPostId" type="int" />
  </class>

</hibernate-mapping>
```

FILE: Sede1083024.cs | CSharpQuery
```csharp
using NHibernate;

namespace Sede;

public static class Sede1083024Query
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
```hql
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
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Sede is kept for the entity classes, the mapping document (namespace attribute) and the query files.",
    "Posts.Tags is a string column, so no many-to-many collection named Tags is mapped. The join through PostTags is written explicitly in HQL as theta-style joins with equality on the key columns.",
    "PostTags is mapped as an entity with a composite id (composite-id mapped=\"true\") over its two key columns. It has no Equals/GetHashCode override, because the HQL query only selects scalar columns and never hydrates PostTags instances, so entity identity is not involved.",
    "Foreign keys are not mapped as associations, since the query needs only scalar columns and the ids.",
    "The identifiers Posts.Id, Tags.Id use the assigned generator, because the schema has no identity columns and the translation inserts nothing.",
    "Type mapping: TINYINT maps to byte, INT to int, DATETIME to DateTime, and all NVARCHAR/VARCHAR columns to string. Lengths are not declared, as no schema is generated.",
    "The query class is named Sede1083024Query, because a static class and its method cannot share the name Sede1083024 in one namespace (CS0542). The method is Sede1083024(ISession session), as the caller requires.",
    "The HQL is written as a raw string literal in the C# file and duplicated verbatim in Sede1083024.hql.",
    "The source IN subquery is translated to an HQL 'p.Id in (select ...)' subquery with its own aliases, which matches the SQL scoping of the inner Posts, PostTags and Tags.",
    "Duplicate rows cannot arise: PostTags has the primary key (PostId, TagId), so the implicit joins return each (post, tag) pair at most once, as the source SQL does.",
    "LIKE case-insensitivity comes from the database collation SQL_Latin1_General_CP1_CI_AS, which the HQL like operator also uses. No explicit case handling is added.",
    "ORDER BY Posts.Id, Tags.TagName is kept, though the caller does not compare row order.",
    "The source SQL file is not translated to a native SQL query, so no SqlQuery file is written.",
    "The class mapping uses short names (Posts, PostTags, Tags) for HQL, relying on the default auto-import of NHibernate. No name in the mapping conflicts with another entity.",
    "The entity and query files rely on the implicit usings System, System.Collections.Generic and System.Linq. Only the query file has a using directive (NHibernate)."
  ]
}
```